using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using DTOs.Radiografia;

[ApiController]
[Route("api/radiografias")]
[Authorize]
public sealed class RadiografiaController : ControllerBase
{
    private readonly RadiografiaRepo _repo;

    public RadiografiaController(RadiografiaRepo repo)
    {
        _repo = repo;
    }

    // GET /api/radiografias/exploracion/{exploracionId}
    [HttpGet("exploracion/{exploracionId:int}")]
    [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(IEnumerable<RadiografiaDto>))]
    public async Task<ActionResult<IEnumerable<RadiografiaDto>>> GetByExploracion(int exploracionId)
    {
        var radiografias = await _repo.ListarPorExploracionAsync(exploracionId);
        return Ok(radiografias);
    }

    // GET /api/radiografias/{id}
    [HttpGet("{id:int}")]
    [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(RadiografiaDto))]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<RadiografiaDto>> Get(int id)
    {
        var radiografia = await _repo.ObtenerAsync(id);

        if (radiografia is null)
        {
            return NotFound($"Radiografía con ID {id} no encontrada.");
        }

        return Ok(radiografia);
    }

    // POST /api/radiografias
    [HttpPost]
    [ProducesResponseType(StatusCodes.Status201Created, Type = typeof(RadiografiaDto))]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult> Post(RadiografiaCreateDto dto)
    {
        if (!ModelState.IsValid)
        {
            return BadRequest(ModelState);
        }

        var (ok, mensaje, idOrCodigo) = await _repo.CrearAsync(dto);

        if (ok && idOrCodigo.HasValue)
        {
            var nuevaRadiografia = await _repo.ObtenerAsync(idOrCodigo.Value);
            return CreatedAtAction(nameof(Get), new { id = idOrCodigo.Value }, nuevaRadiografia);
        }

        if (idOrCodigo.HasValue && idOrCodigo.Value >= 400)
        {
            return StatusCode(idOrCodigo.Value, new { Mensaje = mensaje });
        }

        return BadRequest(new { Mensaje = mensaje });
    }

    // PUT /api/radiografias/{id}
    [HttpPut("{id:int}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<ActionResult> Put(int id, RadiografiaUpdateDto dto)
    {
        if (!ModelState.IsValid)
        {
            return BadRequest(ModelState);
        }

        var (ok, mensaje, codigo) = await _repo.ActualizarAsync(id, dto);

        if (ok)
        {
            return NoContent();
        }

        if (codigo == StatusCodes.Status404NotFound)
        {
            return NotFound(new { Mensaje = mensaje });
        }

        return StatusCode(codigo ?? StatusCodes.Status400BadRequest, new { Mensaje = mensaje });
    }

    // DELETE /api/radiografias/{id}
    [HttpDelete("{id:int}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<ActionResult> Delete(int id)
    {
        var (ok, mensaje, codigo) = await _repo.DesactivarAsync(id);

        if (ok)
        {
            return NoContent();
        }

        if (codigo == StatusCodes.Status404NotFound)
        {
            return NotFound(new { Mensaje = mensaje });
        }

        return StatusCode(codigo ?? StatusCodes.Status400BadRequest, new { Mensaje = mensaje });
    }
}