using System.Net.Http.Json;
using System.Text.Json;
using System.Text.RegularExpressions;

namespace AppOdontologia.Services;

public interface IGeminiService
{
    Task<string> ProcessVoiceTranscript(string transcript, string? selectedTooth = null);
    Task<string> ProcessToothCommands(List<string> commands, string tooth);
}

public class GeminiService : IGeminiService
{
    private readonly HttpClient _httpClient;
    private readonly IConfiguration _configuration;

    public GeminiService(HttpClient httpClient, IConfiguration configuration)
    {
        _httpClient = httpClient;
        _configuration = configuration;
    }

    // ── MODO BATCH: todos los comandos de un diente en 1 sola llamada ──
    public async Task<string> ProcessToothCommands(List<string> commands, string tooth)
    {
        var url = BuildUrl();
        var commandList = string.Join("\n", commands.Select((c, i) => $"{i + 1}. \"{c}\""));

        var requestBody = new
        {
            contents = new[]
            {
                new
                {
                    parts = new[]
                    {
                        new
                        {
                            text = $@"Eres un asistente dental experto. El odontólogo dictó los siguientes comandos de voz para la pieza dental {tooth}:

{commandList}

Extrae TODOS los hallazgos clínicos mencionados y devuelve ÚNICAMENTE un array JSON:
[
  {{
    ""hallazgo"": ""nombre estándar"",
    ""superficieId"": número o null
  }}
]
DATOS DE REFERENCIA (Usa estos IDs exactos):
SUPERFICIES: 1:Mesial, 2:Distal, 3:Bucal, 4:Lingual/Palatina, 5:Oclusal/Incisal, 6:Cervical.
HALLAZGOS FRECUENTES:
- ""caries"", ""picadura"", ""hueco"" -> Caries Superficial (6) o Caries Profunda (7)
- ""ausente"", ""no está"", ""extraído"" -> Diente Ausente (10)
- ""infección"", ""absceso"", ""flemón"" -> Infección Dental (11)
- ""fractura"", ""roto"", ""quebrado"" -> Fractura Dental (12)
- ""tapada"", ""resina"", ""calza"" -> Restauración Funcional (17) o Restauración Deficiente (16)
- ""endodoncia"", ""tratamiento de canales"" -> Endodoncia Funcional (18)
- ""movilidad"" -> Movilidad Grado 1/2/3/4 (3,4,5,27)

REGLAS:
1. Todos los hallazgos son para la pieza {tooth}.
2. Mapea lenguaje coloquial a los nombres de referencia.
3. Si un comando no tiene hallazgo reconocible, ignóralo.
4. Responde SOLO el array JSON."
                        }
                    }
                }
            }
        };

        var response = await SendWithRetryAsync(url, requestBody);

        if (!response.IsSuccessStatusCode)
        {
            var errorBody = await response.Content.ReadAsStringAsync();
            Console.WriteLine($"[Gemini BATCH ERROR] {response.StatusCode} | {errorBody}");
            if ((int)response.StatusCode == 429)
                throw new Exception("Límite de solicitudes alcanzado. Espera unos segundos.");
            throw new Exception($"Gemini API Error {(int)response.StatusCode}");
        }

        var result = await response.Content.ReadFromJsonAsync<JsonElement>();
        var content = result.GetProperty("candidates")[0]
            .GetProperty("content").GetProperty("parts")[0]
            .GetProperty("text").GetString();

        if (content != null)
            content = Regex.Replace(content, @"```json|```", "").Trim();

        return content ?? "[]";
    }

    // ── MODO SIMPLE (fallback / compatibilidad) ──
    public async Task<string> ProcessVoiceTranscript(string transcript, string? selectedTooth = null)
    {
        var url = BuildUrl();
        var ctx = selectedTooth != null
            ? $"El diente seleccionado es {selectedTooth}. Si no se menciona otro, usa ese."
            : "";

        var requestBody = new
        {
            contents = new[]
            {
                new
                {
                    parts = new[]
                    {
                        new
                        {
                            text = $@"Eres un asistente dental experto. Extrae el hallazgo clínico de este comando de voz: ""{transcript}"". {ctx}
Responde SOLO con este JSON (sin markdown):
{{
  ""pieza"":""FDI o null"",
  ""hallazgo"":""nombre clínico (ej. Caries Superficial, Diente Ausente, Restauración Funcional)"",
  ""superficieId"": número_o_null (1:Mesial, 2:Distal, 3:Bucal, 4:Lingual/Palatina, 5:Oclusal/Incisal, 6:Cervical)
}}
REGLAS DE MAPEO:
- ""caries"" -> Caries Superficial
- ""tapada/resina"" -> Restauración Funcional
- ""infección"" -> Infección Dental
- ""ausente"" -> Diente Ausente"
                        }
                    }
                }
            }
        };

        var response = await SendWithRetryAsync(url, requestBody);

        if (!response.IsSuccessStatusCode)
        {
            var errorBody = await response.Content.ReadAsStringAsync();
            Console.WriteLine($"[Gemini ERROR] {response.StatusCode} | {errorBody}");
            if ((int)response.StatusCode == 429)
                throw new Exception("Límite de solicitudes alcanzado. Espera unos segundos.");
            throw new Exception($"Gemini API Error {(int)response.StatusCode}");
        }

        var result = await response.Content.ReadFromJsonAsync<JsonElement>();
        var content = result.GetProperty("candidates")[0]
            .GetProperty("content").GetProperty("parts")[0]
            .GetProperty("text").GetString();

        if (content != null)
            content = Regex.Replace(content, @"```json|```", "").Trim();

        return content ?? "{}";
    }

    private string BuildUrl()
    {
        var apiKey  = _configuration["Gemini:ApiKey"];
        var model   = _configuration["Gemini:Model"];
        var baseUrl = _configuration["Gemini:BaseUrl"];
        return $"{baseUrl}{model}:generateContent?key={apiKey}";
    }

    private async Task<HttpResponseMessage> SendWithRetryAsync(string url, object body, int maxRetries = 3)
    {
        int delay = 5000;
        for (int i = 0; i < maxRetries; i++)
        {
            var resp = await _httpClient.PostAsJsonAsync(url, body);
            if ((int)resp.StatusCode != 429) return resp;
            Console.WriteLine($"[Gemini] Rate limit 429. Reintentando en {delay / 1000}s... ({i+1}/{maxRetries})");
            await Task.Delay(delay);
            delay *= 2;
        }
        return await _httpClient.PostAsJsonAsync(url, body);
    }
}
