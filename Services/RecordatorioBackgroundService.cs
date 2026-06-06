using DTOs.Recordatorio;

public class RecordatorioBackgroundService : BackgroundService
{
    private readonly IServiceScopeFactory _scopeFactory;
    private readonly IConfiguration _config;
    private readonly ILogger<RecordatorioBackgroundService> _logger;

    public RecordatorioBackgroundService(
        IServiceScopeFactory scopeFactory,
        IConfiguration config,
        ILogger<RecordatorioBackgroundService> logger)
    {
        _scopeFactory = scopeFactory;
        _config = config;
        _logger = logger;
    }

    protected override async Task ExecuteAsync(CancellationToken ct)
    {
        var intervalMinutos = _config.GetValue<int>("Recordatorios:IntervalMinutos", 15);

        while (!ct.IsCancellationRequested)
        {
            try
            {
                await ProcesarAsync();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error en ciclo de recordatorios");
            }

            await Task.Delay(TimeSpan.FromMinutes(intervalMinutos), ct);
        }
    }

    private async Task ProcesarAsync()
    {
        using var scope = _scopeFactory.CreateScope();
        var repo = new RecordatorioRepo(_config);
        var mail = scope.ServiceProvider.GetRequiredService<MailService>();

        var pendientes24h    = await repo.GetPendientes24hAsync();
        var pendientes2h     = await repo.GetPendientes2hAsync();
        var pendientesSeguim = await repo.GetPendientesSeguimientoAsync();

        foreach (var cita in pendientes24h)
            await EnviarAsync(repo, mail, cita, "24H");

        foreach (var cita in pendientes2h)
            await EnviarAsync(repo, mail, cita, "2H");

        foreach (var cita in pendientesSeguim)
            await EnviarSeguimientoAsync(repo, mail, cita);
    }

    private async Task EnviarAsync(
        RecordatorioRepo repo,
        MailService mail,
        CitaRecordatorioDto cita,
        string tipo)
    {
        // ── EMAIL ──────────────────────────────────────────────────────────────
        try
        {
            await mail.SendRecordatorioAsync(
                cita.PacienteEmail,
                cita.PacienteNombre,
                cita.FechaHoraInicio,
                cita.FechaHoraFin,
                cita.OdontologoNombre,
                cita.SedeNombre,
                tipo);

            await repo.LogAsync(cita.Id, tipo, "EMAIL", exitoso: true);
            _logger.LogInformation("Recordatorio {Tipo} enviado por email a cita {CitaId}", tipo, cita.Id);
        }
        catch (Exception ex)
        {
            await repo.LogAsync(cita.Id, tipo, "EMAIL", exitoso: false, errorMsg: ex.Message[..Math.Min(500, ex.Message.Length)]);
            _logger.LogWarning("Error enviando recordatorio {Tipo} por email a cita {CitaId}: {Error}", tipo, cita.Id, ex.Message);
        }

        // ── WHATSAPP (preparado — pendiente autorización Meta) ─────────────────
        // var waHabilitado = _config.GetValue<bool>("Recordatorios:HabilitarWhatsApp", false);
        // if (waHabilitado && !string.IsNullOrWhiteSpace(cita.PacienteTelefono))
        // {
        //     using var scope = _scopeFactory.CreateScope();
        //     var waSvc = scope.ServiceProvider.GetRequiredService<IWaTemplateService>();
        //     var phone = ToE164(cita.PacienteTelefono);
        //     var url = await waSvc.BuildWaLinkAsync(phone, tipo == "24H" ? "recordatorio_24h" : "recordatorio_2h",
        //         new Dictionary<string, string>
        //         {
        //             ["nombre"] = cita.PacienteNombre,
        //             ["fecha"]  = cita.FechaHoraInicio.ToString("dd/MM/yyyy"),
        //             ["hora"]   = cita.FechaHoraInicio.ToString("hh:mm tt"),
        //             ["doctor"] = cita.OdontologoNombre,
        //             ["sede"]   = cita.SedeNombre
        //         });
        //     // TODO: llamar la API de Meta con el url construido
        //     await repo.LogAsync(cita.Id, tipo, "WHATSAPP", exitoso: true);
        // }
    }

    private async Task EnviarSeguimientoAsync(
        RecordatorioRepo repo,
        MailService mail,
        CitaRecordatorioDto cita)
    {
        try
        {
            await mail.SendSeguimientoAsync(
                cita.PacienteEmail,
                cita.PacienteNombre,
                cita.FechaHoraInicio,
                cita.OdontologoNombre,
                cita.SedeNombre);

            await repo.LogAsync(cita.Id, "SEGUIMIENTO", "EMAIL", exitoso: true);
            _logger.LogInformation("Seguimiento post-tratamiento enviado a cita {CitaId}", cita.Id);
        }
        catch (Exception ex)
        {
            await repo.LogAsync(cita.Id, "SEGUIMIENTO", "EMAIL", exitoso: false, errorMsg: ex.Message[..Math.Min(500, ex.Message.Length)]);
            _logger.LogWarning("Error enviando seguimiento a cita {CitaId}: {Error}", cita.Id, ex.Message);
        }
    }

    private static string ToE164(string? telefono, string? codigoPais = "502")
    {
        var digits = new string((telefono ?? "").Where(char.IsDigit).ToArray());
        var cc = new string((codigoPais ?? "502").Where(char.IsDigit).ToArray());
        if (!digits.StartsWith(cc)) digits = cc + digits;
        return digits;
    }
}
