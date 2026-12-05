// Marketing desactivado por decisión de Rubén (26/11/2026): el módulo no se usará más.
// Se conserva el código sin compilar. Para reactivarlo, definir el símbolo MARKETING en el .csproj.
#if MARKETING
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using DTOs.Marketing;
using Repositories;
using Services;

namespace Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public sealed class MarketingController : ControllerBase
{
    private readonly MarketingRepo _repo;
    private readonly MailService _mailService;
    private readonly IBlobStorageService _blobService;
    private readonly ILogger<MarketingController> _logger;

    public MarketingController(MarketingRepo repo, MailService mailService, IBlobStorageService blobService, ILogger<MarketingController> logger)
    {
        _repo        = repo;
        _mailService = mailService;
        _blobService = blobService;
        _logger      = logger;
    }

    [HttpGet("audiencia")]
    public async Task<ActionResult<IEnumerable<MarketingAudienciaDto>>> GetAudiencia([FromQuery] string tipo)
    {
        if (string.IsNullOrEmpty(tipo)) return BadRequest("El tipo de campaña es obligatorio.");

        var audiencia = await _repo.GetAudienciaAsync(tipo);
        return Ok(audiencia);
    }

    [HttpPost("enviar")]
    public async Task<IActionResult> EnviarCampana([FromBody] MarketingEnvioDto request)
    {
        if (request == null) return BadRequest("Cuerpo de solicitud vacío.");
        if (request.Pacientes == null || request.Pacientes.Count == 0 || string.IsNullOrEmpty(request.Mensaje))
            return BadRequest(new { mensaje = "Datos incompletos para lanzar campaña.", pacientes = request.Pacientes?.Count });

        var audienciaReal = await _repo.GetAudienciaInfoByIdsAsync(request.Pacientes);

        string subject = $"Boletín Especial: {request.Tipo.Replace("_", " ")} - Clínicas Alegría";
        var pacientesLista = audienciaReal.ToList();
        var mailServiceRef = _mailService;
        var loggerRef      = _logger;

        _ = Task.Run(async () =>
        {
            foreach (var p in pacientesLista)
            {
                if (string.IsNullOrEmpty(p.Email)) continue;
                try
                {
                    await mailServiceRef.SendMarketingEmailAsync(p.Email, p.NombreCompleto, subject, request.Mensaje, request.BannerUrl, p.Edad, p.Genero, p.EstadoCivil);
                    loggerRef.LogInformation("Marketing email enviado a {Email}", p.Email);
                }
                catch (Exception ex)
                {
                    loggerRef.LogError(ex, "Error enviando marketing email a {Email}", p.Email);
                }
            }
        });

        return Ok(new { success = true, mensaje = $"Campaña '{request.Tipo}' procesándose para {request.Pacientes.Count} pacientes en segundo plano." });
    }

    [HttpPost("banner")]
    [RequestSizeLimit(5 * 1024 * 1024)]
    public async Task<IActionResult> SubirBanner(IFormFile archivo)
    {
        try
        {
            var url = await _blobService.SubirBannerMarketingAsync(archivo);
            return Ok(new { url });
        }
        catch (ArgumentException ex)
        {
            return BadRequest(new { error = ex.Message });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error al subir banner de marketing");
            return StatusCode(500, new { error = "Error al procesar el archivo." });
        }
    }
}
#endif
