using System.Text;

public class WaTemplateService : IWaTemplateService
{
    private readonly IWaPlantillaRepo _repo;
    public WaTemplateService(IWaPlantillaRepo repo) { _repo = repo; }

    public async Task<string> BuildWaLinkAsync(string telefonoE164, string plantillaClave, IDictionary<string, string> data)
    {
        var tpl = await _repo.GetByClaveAsync(plantillaClave)
                  ?? throw new Exception("plantilla no encontrada");

        var text = tpl.contenido ?? string.Empty;

        // {{placeholders}}
        foreach (var kv in data)
            text = text.Replace("{{" + kv.Key + "}}", kv.Value ?? "");

        // tokens -> emojis (UTF-32)
        var emoji = new Dictionary<string, string>
        {
            [":wave:"] = char.ConvertFromUtf32(0x1F44B), // 👋
            [":smile:"] = char.ConvertFromUtf32(0x1F60A), // 😊
            [":arrows_clockwise:"] = char.ConvertFromUtf32(0x1F501), // 🔄
            [":pushpin:"] = char.ConvertFromUtf32(0x1F4CC)  // 📌
        };
        foreach (var e in emoji) text = text.Replace(e.Key, e.Value);

        text = text.Replace("\r\n", "\n").Normalize(NormalizationForm.FormC);

        var phone = new string((telefonoE164 ?? "").Where(char.IsDigit).ToArray());
        var encoded = Uri.EscapeDataString(text);
        return $"https://wa.me/{phone}?text={encoded}";
    }
}
