using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using DTOs.Cita;
using AppOdontologia.Services;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public sealed class CitaController : ControllerBase
{
    private readonly CitaRepo _repo;
    private readonly MailService _mailService;

    public CitaController(CitaRepo repo, MailService mailService)
    {
        _repo = repo;
        _mailService = mailService;
    }

    // GET /api/cita
    [HttpGet]
    public async Task<ActionResult<IEnumerable<CitaDto>>> Get(
        [FromQuery] int? id,
        [FromQuery] int? paciente_id,
        [FromQuery] int? odontologo_id,
        [FromQuery] int? sede_id)
        => Ok(await _repo.ListarAsync(id, paciente_id, odontologo_id, sede_id));

    // GET /api/cita/{id}
    [HttpGet("{id:int}")]
    public async Task<ActionResult<CitaDto>> Get(int id)
        => (await _repo.ObtenerAsync(id)) is { } x ? Ok(x) : NotFound();

    // POST /api/cita
    [HttpPost]
    public async Task<IActionResult> Post([FromBody] CitaCreateDto dto)
    {
        var (ok, msg, idOrCode) = await _repo.CrearAsync(dto);

        if (ok && idOrCode.HasValue)
            return CreatedAtAction(nameof(Get), new { id = idOrCode.Value }, new { mensaje = msg, id = idOrCode.Value });

        return ToHttp(idOrCode, msg);
    }

    // PUT /api/cita/{id}
    [HttpPut("{id:int}")]
    public async Task<IActionResult> Put(int id, [FromBody] CitaUpdateDto dto)
    {
        var (ok, msg, code) = await _repo.ActualizarAsync(id, dto);
        return ok ? NoContent() : ToHttp(code, msg);
    }

    // DELETE /api/cita/{id}
    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id)
    {
        var (ok, msg, code) = await _repo.CancelarAsync(id);
        return ok ? NoContent() : ToHttp(code, msg);
    }

    // ================================
    // POST /api/Cita/crear_con_confirmacion
    // Crea la cita y envía el correo con .ics
    // ================================
    [HttpPost("crear_con_confirmacion")]
    public async Task<IActionResult> CrearConConfirmacion([FromBody] CitaCreateDto dto)
    {
        var (ok, mensaje, nuevaCitaId) = await _repo.CrearAsync(dto);
        if (!ok || !nuevaCitaId.HasValue)
            return BadRequest(new { mensaje });

        var datosCita = await _repo.ObtenerDatosParaCorreoAsync(nuevaCitaId.Value);

        bool emailEnviado = false;
        string? errorCorreo = null;

        if (datosCita is not null)
        {
            try
            {
                await _mailService.SendAppointmentConfirmationAsync(
                    datosCita.PacienteEmail,
                    datosCita.PacienteNombre,
                    datosCita.Fecha,
                    datosCita.HoraInicio,
                    datosCita.HoraFin,
                    datosCita.OdontologoNombre,
                    datosCita.SedeNombre
                );
                emailEnviado = true;
            }
            catch (Exception ex)
            {
                // No revertimos la cita; devolvemos el error para diagnósticos.
                errorCorreo = ex.Message;
            }
        }

        return StatusCode(201, new { id = nuevaCitaId.Value, emailEnviado, errorCorreo });
    }

    // ================================
    // POST /api/Cita/test_correo?to=...
    // Prueba directa de SMTP + .ics (sin BD)
    // ================================
    [HttpPost("test_correo")]
    public async Task<IActionResult> TestCorreo([FromQuery] string to)
    {
        try
        {
            var fecha = DateTime.UtcNow.Date;
            var inicio = new TimeSpan(15, 0, 0);
            var fin = new TimeSpan(15, 30, 0);

            await _mailService.SendAppointmentConfirmationAsync(
                to, "Prueba SMTP", fecha, inicio, fin, "Dra. Prueba", "Sede Prueba"
            );

            return Ok(new { enviado = true, a = to });
        }
        catch (Exception ex)
        {
            return StatusCode(500, new { enviado = false, tipo = ex.GetType().FullName, error = ex.Message });
        }
    }

    // ================================
    // GET /api/Cita/diag_mail
    // Verifica que MailSettings llegue desde Azure
    // ================================
    [HttpGet("diag_mail")]
    public IActionResult DiagMail([FromServices] Microsoft.Extensions.Options.IOptions<MailSettings> opt)
    {
        var s = opt.Value;
        return Ok(new
        {
            s.Mail,
            s.DisplayName,
            s.Host,
            s.Port,
            PasswordSet = !string.IsNullOrWhiteSpace(s.Password)
        });
    }

    // Helper para mapear códigos de negocio a HTTP
    private ObjectResult ToHttp(int? codigo, string mensaje) => codigo switch
    {
        404 => NotFound(new { mensaje }),
        409 => Conflict(new { mensaje }),
        500 => StatusCode(500, new { mensaje }),
        _ => BadRequest(new { mensaje })
    };
}
