using DTOs.DentalAI;
using System.Net.Http.Headers;
using System.Text.Json;

public class DentalAIService
{
    private readonly HttpClient _http;
    private readonly string _apiKey;

    private static readonly JsonSerializerOptions _jsonOpts = new()
    {
        PropertyNameCaseInsensitive = true,
        PropertyNamingPolicy = JsonNamingPolicy.SnakeCaseLower,
    };

    public DentalAIService(IHttpClientFactory factory, IConfiguration config)
    {
        _http   = factory.CreateClient("DentalAI");
        _apiKey = config["DentalAI:ApiKey"] ?? "";
    }

    public async Task<DentalAIResultDto> AnalizarAsync(Stream imagenStream, string contentType, string nombreArchivo)
    {
        using var content = new MultipartFormDataContent();
        using var fileContent = new StreamContent(imagenStream);

        fileContent.Headers.ContentType = MediaTypeHeaderValue.Parse(contentType);
        content.Add(fileContent, "file", nombreArchivo);

        using var request = new HttpRequestMessage(HttpMethod.Post, "/api/v1/analizar-radiografia");
        request.Headers.Add("X-Internal-Key", _apiKey);
        request.Content = content;

        var response = await _http.SendAsync(request);
        response.EnsureSuccessStatusCode();

        var json = await response.Content.ReadAsStringAsync();
        return JsonSerializer.Deserialize<DentalAIResultDto>(json, _jsonOpts)
               ?? throw new InvalidOperationException("Respuesta vacía del servicio de IA");
    }

    public async Task<bool> VerificarSaludAsync()
    {
        try
        {
            var response = await _http.GetAsync("/health");
            return response.IsSuccessStatusCode;
        }
        catch { return false; }
    }
}
