using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using AppOdontologia.Services;
using System.Text.Json;

namespace AppOdontologia.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class AiController : ControllerBase
{
    private readonly IGeminiService _geminiService;

    public AiController(IGeminiService geminiService)
    {
        _geminiService = geminiService;
    }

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
