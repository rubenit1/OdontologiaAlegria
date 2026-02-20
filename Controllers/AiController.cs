using Microsoft.AspNetCore.Mvc;
using AppOdontologia.Services;
using System.Text.Json;

namespace AppOdontologia.Controllers;

[ApiController]
[Route("api/[controller]")]
public class AiController : ControllerBase
{
    private readonly IGeminiService _geminiService;

    public AiController(IGeminiService geminiService)
    {
        _geminiService = geminiService;
    }

    // ── Endpoint simple (un comando) ──
    [HttpPost("process-voice")]
    public async Task<IActionResult> ProcessVoice([FromBody] VoiceRequest request)
    {
        if (string.IsNullOrWhiteSpace(request?.Transcript))
            return BadRequest("El transcript es requerido.");

        Console.WriteLine($"[AI] Comando simple: '{request.Transcript}' | Diente: {request.SelectedTooth ?? "Ninguno"}");

        try
        {
            var jsonRes = await _geminiService.ProcessVoiceTranscript(request.Transcript, request.SelectedTooth);
            Console.WriteLine($"[AI] Respuesta: {jsonRes}");
            var parsed = JsonSerializer.Deserialize<JsonElement>(jsonRes);
            return Ok(parsed);
        }
        catch (Exception ex)
        {
            Console.WriteLine($"[AI] ERROR: {ex.Message}");
            if (ex.Message.Contains("Límite") || ex.Message.Contains("429"))
                return StatusCode(429, new { message = ex.Message });
            return StatusCode(500, new { message = ex.Message });
        }
    }

    // ── Endpoint batch: todos los comandos de un diente ──
    [HttpPost("process-tooth-batch")]
    public async Task<IActionResult> ProcessToothBatch([FromBody] ToothBatchRequest request)
    {
        if (request?.Commands == null || request.Commands.Count == 0 || string.IsNullOrWhiteSpace(request.Tooth))
            return BadRequest("Se requieren commands y tooth.");

        Console.WriteLine($"[AI BATCH] Pieza {request.Tooth} | {request.Commands.Count} comandos: {string.Join(" / ", request.Commands)}");

        try
        {
            var jsonRes = await _geminiService.ProcessToothCommands(request.Commands, request.Tooth);
            Console.WriteLine($"[AI BATCH] Respuesta: {jsonRes}");
            var parsed = JsonSerializer.Deserialize<JsonElement>(jsonRes);
            return Ok(parsed);
        }
        catch (Exception ex)
        {
            Console.WriteLine($"[AI BATCH] ERROR: {ex.Message}");
            if (ex.Message.Contains("Límite") || ex.Message.Contains("429"))
                return StatusCode(429, new { message = ex.Message });
            return StatusCode(500, new { message = ex.Message });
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
