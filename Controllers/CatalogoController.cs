using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using DTOs.Catalogo;
using Repositories;
using API.Helpers; 

namespace API.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public sealed class CatalogoController : ControllerBase
{
    private readonly CatalogoRepo _repo;

    public CatalogoController(CatalogoRepo repo)
    {
        _repo = repo;
    }

    // --- Categorías ---

    [HttpGet("categorias/buscar")]
    public async Task<ActionResult> GetCategorias()
    {
        var result = await _repo.ListarCategoriasAsync();
        return Ok(result);
    }

    [HttpPost("categorias")]
    public async Task<ActionResult> CreateCategoria(CategoriaCreateDto dto)
    {
        var (ok, mensaje, codigo, id) = await _repo.CrearCategoriaAsync(dto);
        if (!ok) return StatusCode(codigo ?? 400, new { Mensaje = mensaje });
        return Created("", new { Id = id, Mensaje = mensaje });
    }

    [HttpPut("categorias/{id}")]
    public async Task<ActionResult> UpdateCategoria(int id, CategoriaUpdateDto dto)
    {
        var (ok, mensaje, codigo) = await _repo.ActualizarCategoriaAsync(id, dto);
        if (!ok) return StatusCode(codigo ?? 400, new { Mensaje = mensaje });
        return NoContent();
    }

    [HttpDelete("categorias/{id}")]
    public async Task<ActionResult> DeleteCategoria(int id)
    {
        // ✅ Las categorías no necesitan usuarioId en el SP actual
        var (ok, mensaje, codigo) = await _repo.DesactivarCategoriaAsync(id);
        if (!ok) return StatusCode(codigo ?? 400, new { Mensaje = mensaje });
        return NoContent();
    }

    // --- Tratamientos ---

    [HttpGet("tratamientos")]
    public async Task<ActionResult> GetTratamientos()
    {
        var result = await _repo.ListarTratamientosAsync();
        return Ok(result);
    }

    [HttpGet("tratamientos/buscar")]
    public async Task<ActionResult> Buscar([FromQuery] string termino)
    {
        var result = await _repo.BuscarTratamientosAsync(termino);
        return Ok(result);
    }

    [HttpPost("tratamientos")]
    public async Task<ActionResult> CreateTratamiento(TratamientoCreateDto dto)
    {
        //  Obtener usuario del token automáticamente
        var usuarioId = this.ObtenerUsuarioId();
        dto.UsuarioId = usuarioId;

        var (ok, mensaje, codigo, id) = await _repo.CrearTratamientoAsync(dto);
        if (!ok) return StatusCode(codigo ?? 400, new { Mensaje = mensaje });
        return Created("", new { Id = id, Mensaje = mensaje });
    }

    [HttpPut("tratamientos/{id}")]
    public async Task<ActionResult> UpdateTratamiento(int id, TratamientoUpdateDto dto)
    {
        //  Obtener usuario del token automáticamente
        var usuarioId = this.ObtenerUsuarioId();
        dto.UsuarioId = usuarioId;

        var (ok, mensaje, codigo) = await _repo.ActualizarTratamientoAsync(id, dto);
        if (!ok) return StatusCode(codigo ?? 400, new { Mensaje = mensaje });
        return NoContent();
    }

    [HttpDelete("tratamientos/{id}")]
    public async Task<ActionResult> DeleteTratamiento(int id)
    {
        //  Ya NO necesitas [FromQuery] int usuarioId
        var usuarioId = this.ObtenerUsuarioId();

        var (ok, mensaje, codigo) = await _repo.DesactivarTratamientoAsync(id, usuarioId);
        if (!ok) return StatusCode(codigo ?? 400, new { Mensaje = mensaje });
        return NoContent();
    }
}