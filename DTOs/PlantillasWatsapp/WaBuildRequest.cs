namespace DTOs.PlantillasWatsapp;
public class WaBuildRequest
{
    public int? citaId { get; set; }                 // opción A (backend arma todo)
    public string? telefonoE164 { get; set; }        // opción B (front manda teléfono)
    public string templateKey { get; set; } = "";    // "confirmacion" | "recordatorio" | "reprogramada"
    public Dictionary<string, string>? data { get; set; } // solo para opción B
}
