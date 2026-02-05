using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using DTOs.Radiografia;
using Services;
using System.Security.Claims;

[ApiController]
[Route("api/radiografias")]
[Authorize]
public sealed class RadiografiaController : ControllerBase
{
    private readonly RadiografiaRepo _repo;
    private readonly IBlobStorageService _blobService;

    public RadiografiaController(RadiografiaRepo repo, IBlobStorageService blobService)
    {
        _repo = repo;
        _blobService = blobService;
    }

    // GET /api/radiografias/exploracion/{exploracionId}
    [HttpGet("exploracion/{exploracionId:int}")]
    [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(IEnumerable<RadiografiaDto>))]
    public async Task<ActionResult<IEnumerable<RadiografiaDto>>> GetByExploracion(int exploracionId)
    {
        var radiografias = await _repo.ListarPorExploracionAsync(exploracionId);
        
        // Generar URLs temporales para cada radiografía
        foreach (var radio in radiografias)
        {
            if (!string.IsNullOrWhiteSpace(radio.BlobName))
            {
                try
                {
                    radio.ArchivoUrl = await _blobService.ObtenerUrlTemporalAsync(radio.BlobName);
                }
                catch
                {
                    radio.ArchivoUrl = null; // Si el blob no existe, no romper
                }
            }
        }
        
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

        // Generar URL temporal si tiene blob
        if (!string.IsNullOrWhiteSpace(radiografia.BlobName))
        {
            try
            {
                radiografia.ArchivoUrl = await _blobService.ObtenerUrlTemporalAsync(radiografia.BlobName);
            }
            catch
            {
                radiografia.ArchivoUrl = null;
            }
        }

        return Ok(radiografia);
    }

    // POST /api/radiografias (con archivo)
    [HttpPost]
    [ProducesResponseType(StatusCodes.Status201Created, Type = typeof(RadiografiaDto))]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [Consumes("multipart/form-data")]
    public async Task<ActionResult> Post([FromForm] RadiografiaUploadDto dto)
    {
        if (!ModelState.IsValid)
        {
            return BadRequest(ModelState);
        }

        // Validar categoría
        if (dto.Categoria != "Maxilar" && dto.Categoria != "Mandibula")
        {
            return BadRequest(new { Mensaje = "Categoría inválida. Valores permitidos: 'Maxilar' o 'Mandibula'" });
        }

        // Extraer usuario del JWT
        var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
        if (!int.TryParse(userIdClaim, out var usuarioId))
        {
            return Unauthorized(new { Mensaje = "Token inválido o usuario no identificado." });
        }

        try
        {
            // Subir archivo a Azure Blob Storage
            var blobName = await _blobService.SubirRadiografiaAsync(
                dto.Archivo, 
                dto.ExploracionId, 
                dto.Categoria
            );

            // Guardar registro en BD
            var (ok, mensaje, idOrCodigo) = await _repo.CrearAsync(
                dto.ExploracionId,
                dto.Categoria,
                blobName,
                dto.Observaciones,
                dto.DientesIncluidos,
                usuarioId
            );

            if (ok && idOrCodigo.HasValue)
            {
                var nuevaRadiografia = await _repo.ObtenerAsync(idOrCodigo.Value);
                
                // Generar URL temporal
                if (nuevaRadiografia is not null && !string.IsNullOrWhiteSpace(nuevaRadiografia.BlobName))
                {
                    nuevaRadiografia.ArchivoUrl = await _blobService.ObtenerUrlTemporalAsync(nuevaRadiografia.BlobName);
                }
                
                return CreatedAtAction(nameof(Get), new { id = idOrCodigo.Value }, nuevaRadiografia);
            }

            // Si falla, eliminar el blob subido
            await _blobService.EliminarRadiografiaAsync(blobName);

            if (idOrCodigo.HasValue && idOrCodigo.Value >= 400)
            {
                return StatusCode(idOrCodigo.Value, new { Mensaje = mensaje });
            }

            return BadRequest(new { Mensaje = mensaje });
        }
        catch (ArgumentException ex)
        {
            return BadRequest(new { Mensaje = ex.Message });
        }
        catch (Exception ex)
        {
            return StatusCode(500, new { Mensaje = $"Error al procesar la radiografía: {ex.Message}" });
        }
    }

    // PUT /api/radiografias/{id} (solo metadatos)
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

        // Validar categoría si viene
        if (!string.IsNullOrWhiteSpace(dto.Categoria) && 
            dto.Categoria != "Maxilar" && dto.Categoria != "Mandibula")
        {
            return BadRequest(new { Mensaje = "Categoría inválida. Valores permitidos: 'Maxilar' o 'Mandibula'" });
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
    public async Task<ActionResult> Delete(int id)
    {
        // Obtener radiografía antes de eliminar (para eliminar blob)
        var radiografia = await _repo.ObtenerAsync(id);
        
        if (radiografia is null)
        {
            return NotFound(new { Mensaje = "Radiografía no encontrada." });
        }

        // Desactivar en BD
        var (ok, mensaje, codigo) = await _repo.DesactivarAsync(id);

        if (ok)
        {
            // Eliminar blob de Azure Storage
            if (!string.IsNullOrWhiteSpace(radiografia.BlobName))
            {
                try
                {
                    await _blobService.EliminarRadiografiaAsync(radiografia.BlobName);
                }
                catch
                {
                    // Log error pero no fallar - la BD ya está actualizada
                }
            }

            return NoContent();
        }

        if (codigo == StatusCodes.Status404NotFound)
        {
            return NotFound(new { Mensaje = mensaje });
        }

        return StatusCode(codigo ?? StatusCodes.Status400BadRequest, new { Mensaje = mensaje });
    }
}
