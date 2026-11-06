using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using API.Helpers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
[RequierePermiso("/inicio/honorarios")]   // lo que gana cada doctor: no para cualquier rol
public class HonorariosController : ControllerBase
{
    private readonly HonorariosRepo _repo;
    private readonly HonorariosPdfService _pdf;

    public HonorariosController(HonorariosRepo repo, HonorariosPdfService pdf)
    {
        _repo = repo;
        _pdf = pdf;
    }

    // GET /api/honorarios?sedeId=1&fecha=2026-06-26
    [HttpGet]
    public async Task<IActionResult> Reporte([FromQuery] int sedeId, [FromQuery] DateTime fecha)
        => Ok(await _repo.ReporteAsync(sedeId, fecha));

    // GET /api/honorarios/pdf?sedeId=1&fecha=2026-06-26
    [HttpGet("pdf")]
    public async Task<IActionResult> Pdf([FromQuery] int sedeId, [FromQuery] DateTime fecha)
    {
        var rep = await _repo.ReporteAsync(sedeId, fecha);
        var bytes = _pdf.Generar(rep);
        return File(bytes, "application/pdf", $"honorarios-{rep.SedeNombre}-{rep.Fecha:yyyy-MM-dd}.pdf");
    }
}
