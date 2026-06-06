using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using AppOdontologia.Services;
using System.Text.Json;
using DTOs.DentalAI;
using Services;
using API.Helpers;

namespace AppOdontologia.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class AiController : ControllerBase
{
    private readonly IGeminiService _geminiService;
    private readonly DentalAIService _dentalAI;
    private readonly IBlobStorageService _blob;
    private readonly RadiografiaRepo _radiografiaRepo;
    private readonly IAFeedbackRepo _feedbackRepo;

    private static readonly HashSet<string> VeredictosValidos =
        new() { "CORRECTO", "FALSO_POSITIVO", "CORREGIDO" };

    public AiController(
        IGeminiService geminiService,
        DentalAIService dentalAI,
        IBlobStorageService blob,
        RadiografiaRepo radiografiaRepo,
        IAFeedbackRepo feedbackRepo)
    {
        _geminiService  = geminiService;
        _dentalAI       = dentalAI;
        _blob           = blob;
        _radiografiaRepo = radiografiaRepo;
        _feedbackRepo   = feedbackRepo;
    }

    // POST /api/ai/analizar-radiografia/{radiografiaId}
    [HttpPost("analizar-radiografia/{radiografiaId:int}")]
    public async Task<IActionResult> AnalizarRadiografia(int radiografiaId)
    {
        var radiografia = await _radiografiaRepo.ObtenerAsync(radiografiaId);
        if (radiografia is null)
            return NotFound(new { mensaje = "Radiografía no encontrada." });

        if (string.IsNullOrWhiteSpace(radiografia.BlobName))
            return BadRequest(new { mensaje = "Esta radiografía no tiene archivo asociado." });

        try
        {
            var (stream, contentType) = await _blob.DescargarRadiografiaAsync(radiografia.BlobName);
            var resultado = await _dentalAI.AnalizarAsync(stream, contentType, radiografia.BlobName);
            return Ok(resultado);
        }
        catch (HttpRequestException ex) when (ex.StatusCode == System.Net.HttpStatusCode.ServiceUnavailable
                                           || ex.StatusCode == null)
        {
            return StatusCode(503, new { mensaje = "El servicio de IA no está disponible. Intenta más tarde." });
        }
        catch (Exception)
        {
            return StatusCode(500, new { mensaje = "Error al analizar la radiografía." });
        }
    }

    // GET /api/ai/dental/health
    [HttpGet("dental/health")]
    public async Task<IActionResult> HealthDentalAI()
    {
        var ok = await _dentalAI.VerificarSaludAsync();
        return ok ? Ok(new { status = "ok" }) : StatusCode(503, new { status = "unavailable" });
    }

    // POST /api/ai/feedback — el odontólogo valida un hallazgo del modelo
    [HttpPost("feedback")]
    public async Task<IActionResult> GuardarFeedback([FromBody] IAFeedbackCreateDto dto)
    {
        if (!VeredictosValidos.Contains(dto.Veredicto))
            return BadRequest(new { mensaje = "Veredicto inválido. Use CORRECTO, FALSO_POSITIVO o CORREGIDO." });

        if (dto.Veredicto == "CORREGIDO" && string.IsNullOrWhiteSpace(dto.ClaseReal))
            return BadRequest(new { mensaje = "Al corregir debe indicar la clase real." });

        var radiografia = await _radiografiaRepo.ObtenerAsync(dto.RadiografiaId);
        if (radiografia is null)
            return NotFound(new { mensaje = "Radiografía no encontrada." });

        var id = await _feedbackRepo.CrearAsync(dto, this.ObtenerUsuarioId());
        return Ok(new { id, mensaje = "Feedback registrado. Gracias por mejorar el modelo." });
    }

    // GET /api/ai/feedback/stats — tasa de acierto acumulada
    [HttpGet("feedback/stats")]
    public async Task<IActionResult> EstadisticasFeedback()
        => Ok(await _feedbackRepo.ObtenerEstadisticasAsync());

    [HttpPost("process-voice")]
    public async Task<IActionResult> ProcessVoice([FromBody] VoiceRequest request)
    {
        if (string.IsNullOrWhiteSpace(request?.Transcript))
            return BadRequest("El transcript es requerido.");

        try
        {
            var jsonRes = await _geminiService.ProcessVoiceTranscript(request.Transcript, request.SelectedTooth);
            var parsed = JsonSerializer.Deserialize<JsonElement>(jsonRes);
            return Ok(parsed);
        }
        catch (Exception ex)
        {
            if (ex.Message.Contains("Límite") || ex.Message.Contains("429"))
                return StatusCode(429, new { message = "Límite de solicitudes alcanzado. Intenta más tarde." });
            return StatusCode(500, new { message = "Error al procesar el comando de voz." });
        }
    }

    [HttpPost("process-tooth-batch")]
    public async Task<IActionResult> ProcessToothBatch([FromBody] ToothBatchRequest request)
    {
        if (request?.Commands == null || request.Commands.Count == 0 || string.IsNullOrWhiteSpace(request.Tooth))
            return BadRequest("Se requieren commands y tooth.");

        try
        {
            var jsonRes = await _geminiService.ProcessToothCommands(request.Commands, request.Tooth);
            var parsed = JsonSerializer.Deserialize<JsonElement>(jsonRes);
            return Ok(parsed);
        }
        catch (Exception ex)
        {
            if (ex.Message.Contains("Límite") || ex.Message.Contains("429"))
                return StatusCode(429, new { message = "Límite de solicitudes alcanzado. Intenta más tarde." });
            return StatusCode(500, new { message = "Error al procesar los comandos del diente." });
        }
    }
}

public class VoiceRequest
{
    public string Transcript { get; set; } = string.Empty;
    public string? SelectedTooth { get; set; }
}

public class ToothBatchRequest
{
    public string Tooth { get; set; } = string.Empty;
    public List<string> Commands { get; set; } = new();
}
