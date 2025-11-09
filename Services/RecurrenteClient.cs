using System.Net.Http.Headers;
using System.Text.Json;
using Microsoft.Extensions.Options;

public sealed class RecurrenteClient
{
    private readonly HttpClient _http;
    private readonly RecurrenteOptions _opt;

    public RecurrenteClient(HttpClient http, IOptions<RecurrenteOptions> opt)
    {
        _http = http;
        _opt = opt.Value;

        _http.BaseAddress = new Uri(_opt.BaseUrl);
        _http.DefaultRequestHeaders.Accept.Clear();
        _http.DefaultRequestHeaders.Accept.Add(
            new MediaTypeWithQualityHeaderValue("application/json"));

        _http.DefaultRequestHeaders.Add("X-PUBLIC-KEY", _opt.PublicKey);
        _http.DefaultRequestHeaders.Add("X-SECRET-KEY", _opt.SecretKey);
    }

    public async Task<JsonDocument> CreateCheckoutAsync(
        string name,
        decimal amount,
        string currency,
        string successUrl,
        string cancelUrl)
    {
        var cents = (long)Math.Round(amount * 100m, 0);

        var fd = new MultipartFormDataContent();
        fd.Add(new StringContent(name), "items[][name]");
        fd.Add(new StringContent(currency), "items[][currency]");
        fd.Add(new StringContent(cents.ToString()), "items[][amount_in_cents]");
        fd.Add(new StringContent("1"), "items[][quantity]");
        fd.Add(new StringContent(successUrl), "success_url");
        fd.Add(new StringContent(cancelUrl),  "cancel_url");

        var res = await _http.PostAsync("/api/checkouts/", fd);
        var stream = await res.Content.ReadAsStreamAsync();

        if (!res.IsSuccessStatusCode)
        {
            var body = await new StreamReader(stream).ReadToEndAsync();
            throw new InvalidOperationException(
                $"Error Recurrente ({(int)res.StatusCode}): {body}");
        }

        return await JsonDocument.ParseAsync(stream);
    }
}