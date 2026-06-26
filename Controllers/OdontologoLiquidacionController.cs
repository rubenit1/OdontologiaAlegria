using DTOs.Liquidacion;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using API.Helpers;

[ApiController]
[Route("api/odontologo-liquidacion")]
[Authorize]
public class OdontologoLiquidacionController : ControllerBase
{
    private readonly OdontologoLiquidacionRepo _repo;

    public OdontologoLiquidacionController(OdontologoLiquidacionRepo repo) => _repo = repo;

    // GET /api/odontologo-liquidacion  — todos los odontólogos con su config
    [HttpGet]
    public async Task<IActionResult> Listar() => Ok(await _repo.ListarAsync());

    // POST /api/odontologo-liquidacion  — upsert config de un doctor
    [HttpPost]
    public async Task<IActionResult> Guardar([FromBody] OdontologoLiquidacionSaveDto dto)
    {
        if (!ModelState.IsValid) return BadRequest(ModelState);
        var (ok, mensaje, codigo) = await _repo.GuardarAsync(dto, this.ObtenerUsuarioId());
        if (!ok) return StatusCode(codigo ?? 400, new { mensaje });
        return Ok(new { mensaje });
    }
}
