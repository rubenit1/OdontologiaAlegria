using DTOs.PlantillasWatsapp;
using Microsoft.AspNetCore.Mvc;

[ApiController]
[Route("api/wa")]
public class WhatsAppController : ControllerBase
{
    private readonly IWaTemplateService _svc;
    private readonly ICitaWhatsappRepo _citas;

    public WhatsAppController(IWaTemplateService svc, ICitaWhatsappRepo citas)
    { _svc = svc; _citas = citas; }

    [HttpPost("build")]
    public async Task<IActionResult> Build([FromBody] WaBuildRequest req)
    {
        string phone;
        Dictionary<string, string> data;

        if (req.citaId.HasValue)
        {
            var dto = await _citas.GetDtoAsync(req.citaId.Value);
            if (dto is null) return NotFound("Cita no encontrada");

            phone = ToE164(dto.paciente_telefono, dto.paciente_pais_codigo);

            data = new Dictionary<string, string>
            {
                ["nombre"] = dto.paciente_nombre,
                ["doctor"] = dto.odontologo_nombre,
                ["fecha"] = dto.fecha_hora.ToString("dd/MM/yyyy"),
                ["hora"] = dto.fecha_hora.ToString("hh:mm tt"),
                ["sede"] = dto.sede_nombre,
                ["ubicacion"] = dto.sede_ubicacion
            };
        }
        else
        {
            if (string.IsNullOrWhiteSpace(req.telefonoE164))
                return BadRequest("telefonoE164 requerido si no se envía citaId");

            phone = new string(req.telefonoE164.Where(char.IsDigit).ToArray());
            data = req.data ?? new();
        }

        var url = await _svc.BuildWaLinkAsync(phone, req.templateKey, data);
        return Ok(new { url });
    }

    private static string ToE164(string? telefono, string? codigoPais = "502")
    {
        var digits = new string((telefono ?? "").Where(char.IsDigit).ToArray());
        var cc = new string((codigoPais ?? "502").Where(char.IsDigit).ToArray());
        if (!digits.StartsWith(cc)) digits = cc + digits;
        return digits;
    }
}
