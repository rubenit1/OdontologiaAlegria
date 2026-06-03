using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class RecordatorioController : ControllerBase
{
    private readonly RecordatorioRepo _repo;
    private readonly MailService _mail;

    public RecordatorioController(RecordatorioRepo repo, MailService mail)
    {
        _repo = repo;
        _mail = mail;
    }

    // POST /api/recordatorio/test
    // Body: { "citaId": 23, "tipo": "24H" }
    // Envía un recordatorio de prueba a una cita específica sin validar ventana de tiempo.
    [HttpPost("test")]
    public async Task<IActionResult> Test([FromBody] RecordatorioTestRequest req)
    {
        var cita = await _repo.GetPorIdAsync(req.CitaId);
        if (cita is null)
            return NotFound(new { mensaje = $"Cita {req.CitaId} no encontrada." });

        try
        {
            await _mail.SendRecordatorioAsync(
                cita.PacienteEmail,
                cita.PacienteNombre,
                cita.FechaHoraInicio,
                cita.FechaHoraFin,
                cita.OdontologoNombre,
                cita.SedeNombre,
                req.Tipo);

            return Ok(new
            {
                mensaje  = $"Recordatorio {req.Tipo} enviado a {cita.PacienteEmail}",
                paciente = cita.PacienteNombre,
                cita     = cita.FechaHoraInicio.ToString("dd/MM/yyyy HH:mm")
            });
        }
        catch (Exception ex)
        {
            return StatusCode(500, new { mensaje = "Error al enviar.", detalle = ex.Message });
        }
    }
}

public class RecordatorioTestRequest
{
    public int CitaId { get; set; }
    public string Tipo { get; set; } = "24H"; // "24H" | "2H"
}
