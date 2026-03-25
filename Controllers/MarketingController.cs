using Microsoft.AspNetCore.Mvc;
using DTOs.Marketing;

namespace Controllers;

[ApiController]
[Route("api/[controller]")]
public sealed class MarketingController : ControllerBase
{
    private readonly MarketingRepo _repo;

    public MarketingController(MarketingRepo repo)
    {
        _repo = repo;
    }

    [HttpGet("audiencia")]
    public async Task<ActionResult<IEnumerable<MarketingAudienciaDto>>> GetAudiencia([FromQuery] string tipo)
    {
        if (string.IsNullOrEmpty(tipo)) return BadRequest("El tipo de campaña es obligatorio.");
        
        var audiencia = await _repo.GetAudienciaAsync(tipo);
        return Ok(audiencia);
    }

    [HttpPost("enviar")]
    public IActionResult EnviarCampana([FromBody] dynamic request)
    {
        // Por el momento simulamos el éxito.
        // Aquí se implementaría la lógica de encolamiento background.
        return Ok(new { success = true, mensaje = "Campaña encolada para envío en segundo plano corporativo." });
    }
}
