using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using DTOs.Presupuesto;
using Repositories;
using API.Helpers; //  IMPORTANTE: Importar los helpers

namespace API.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public sealed class PresupuestoController : ControllerBase
{
    private readonly PresupuestoRepo _repo;

    public PresupuestoController(PresupuestoRepo repo)
    {
        _repo = repo;
    }

    // --- Cabecera ---

    [HttpPost]
    public async Task<ActionResult> Create(PresupuestoCreateDto dto)
    {
        //  Obtener usuario del token
        var usuarioId = this.ObtenerUsuarioId();
        dto.UsuarioCreadorId = usuarioId;

        var (ok, mensaje, codigo, id) = await _repo.CrearPresupuestoAsync(dto);
        if (!ok) return StatusCode(codigo ?? 400, new { mensaje = mensaje });
        return CreatedAtAction(nameof(GetById), new { id }, new { Id = id, Mensaje = mensaje });
    }

    [HttpGet]
    public async Task<ActionResult> GetAll()
    {
        var result = await _repo.ListarPresupuestosAsync();
        return Ok(result);
    }

    [HttpGet("{id}")]
    public async Task<ActionResult> GetById(int id)
    {
        var plan = await _repo.ObtenerPresupuestoAsync(id);
        if (plan == null) return NotFound(new { mensaje = "No encontrado" });
        return Ok(plan);
    }

    [HttpPut("{id}")]
    public async Task<ActionResult> Update(int id, PresupuestoUpdateDto dto)
    {
        var (ok, mensaje, codigo) = await _repo.ActualizarPresupuestoAsync(id, dto);
        if (!ok) return StatusCode(codigo ?? 400, new { mensaje = mensaje });
        return NoContent();
    }

    [HttpDelete("{id}")]
    public async Task<ActionResult> Delete(int id)
    {
        //  Ya no necesita [FromQuery] int usuarioId
        var (ok, mensaje, codigo) = await _repo.DesactivarPresupuestoAsync(id, 0); // El SP no usa usuarioId en DELETE
        if (!ok) return StatusCode(codigo ?? 400, new { mensaje = mensaje });
        return NoContent();
    }

    // --- Detalles ---

    [HttpGet("{id}/items")]
    public async Task<ActionResult> GetItems(int id)
    {
        var result = await _repo.ListarItemsAsync(id);
        return Ok(result);
    }

    [HttpPost("items")]
    public async Task<ActionResult> AddItem(DetalleCreateDto dto)
    {
        //  Obtener usuario del token y asignarlo
        var usuarioId = this.ObtenerUsuarioId();
        dto.UsuarioId = usuarioId;

        // Si UsuarioAutorizoId viene null, usar el mismo usuario
        if (dto.UsuarioAutorizoId == null)
        {
            dto.UsuarioAutorizoId = usuarioId;
        }

        var (ok, mensaje, codigo, id) = await _repo.AgregarItemAsync(dto);
        if (!ok) return StatusCode(codigo ?? 400, new { mensaje = mensaje });
        return Created("", new { Id = id, Mensaje = mensaje });
    }

    [HttpPut("items/{id}")]
    public async Task<ActionResult> UpdateItem(int id, DetalleUpdateDto dto)
    {
        //  Obtener usuario del token y asignarlo
        var usuarioId = this.ObtenerUsuarioId();
        dto.UsuarioId = usuarioId;

        // Si UsuarioAutorizoId viene null, usar el mismo usuario
        if (dto.UsuarioAutorizoId == null)
        {
            dto.UsuarioAutorizoId = usuarioId;
        }

        var (ok, mensaje, codigo) = await _repo.ActualizarItemAsync(id, dto);
        if (!ok) return StatusCode(codigo ?? 400, new { mensaje = mensaje });
        return NoContent();
    }

    [HttpDelete("items/{id}")]
    public async Task<ActionResult> RemoveItem(int id)
    {
        var (ok, mensaje, codigo) = await _repo.EliminarItemAsync(id);
        if (!ok) return StatusCode(codigo ?? 400, new { mensaje = mensaje });
        return NoContent();
    }

    [HttpPatch("{id}/estado")]
    public async Task<ActionResult> CambiarEstado(int id, [FromBody] CambiarEstadoDto dto)
    {
        var presupuesto = await _repo.ObtenerPresupuestoAsync(id);
        if (presupuesto == null)
            return NotFound(new { mensaje = "Presupuesto no encontrado" });

        var updateDto = new PresupuestoUpdateDto
        {
            NombrePlan = presupuesto.NombrePlan,
            Observaciones = presupuesto.Observaciones,
            EstatusPlanId = dto.EstatusPlanId
        };

        var (ok, mensaje, codigo) = await _repo.ActualizarPresupuestoAsync(id, updateDto);
        if (!ok) return StatusCode(codigo ?? 400, new { mensaje = mensaje });

        return Ok(new { mensaje = "Estado actualizado correctamente" });
    }

}