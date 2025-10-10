using MailKit.Net.Smtp;
using MailKit.Security;
using Microsoft.Extensions.Options;
using MimeKit;
using System.Text;

// Clase para leer la configuración de appsettings.json o Azure
public class MailSettings
{
    public string Mail { get; set; }
    public string DisplayName { get; set; }
    public string Password { get; set; }
    public string Host { get; set; }
    public int Port { get; set; }
}

public class MailService
{
    private readonly MailSettings _mailSettings;

    public MailService(IOptions<MailSettings> mailSettings)
    {
        _mailSettings = mailSettings.Value;
    }

    public async Task SendAppointmentConfirmationAsync(string toEmail, string patientName, DateTime appointmentDate, TimeSpan startTime, TimeSpan endTime, string doctorName, string location)
    {
        var subject = $"Confirmación de Cita - Clínica Dental Alegría";
        var body = BuildEmailBody(patientName, appointmentDate, startTime, doctorName, location);

        var email = new MimeMessage();
        email.From.Add(new MailboxAddress(_mailSettings.DisplayName, _mailSettings.Mail));
        email.To.Add(MailboxAddress.Parse(toEmail));
        email.Subject = subject;

        var builder = new BodyBuilder { HtmlBody = body };

        // Generar y adjuntar el archivo de calendario (.ics)
        var icsContent = GenerateIcsContent(appointmentDate, startTime, endTime, doctorName, location, subject);
        builder.Attachments.Add("invitacion.ics", icsContent, new ContentType("text", "calendar"));

        email.Body = builder.ToMessageBody();

        using var smtp = new SmtpClient();
        await smtp.ConnectAsync(_mailSettings.Host, _mailSettings.Port, SecureSocketOptions.StartTls);
        await smtp.AuthenticateAsync(_mailSettings.Mail, _mailSettings.Password);
        await smtp.SendAsync(email);
        await smtp.DisconnectAsync(true);
    }

    // Métodos privados para generar el .ics y el cuerpo del correo (sin cambios)
    private byte[] GenerateIcsContent(DateTime appointmentDate, TimeSpan startTime, TimeSpan endTime, string doctorName, string location, string subject)
    {
        var sb = new StringBuilder();
        var startDate = appointmentDate.Date.Add(startTime);
        var endDate = appointmentDate.Date.Add(endTime);

        sb.AppendLine("BEGIN:VCALENDAR");
        sb.AppendLine("VERSION:2.0");
        sb.AppendLine("PRODID:-//ClinicaDental/EN");
        sb.AppendLine("BEGIN:VEVENT");
        sb.AppendLine($"DTSTAMP:{DateTime.UtcNow:yyyyMMddTHHmmssZ}");
        sb.AppendLine($"UID:{Guid.NewGuid()}");
        sb.AppendLine($"DTSTART:{startDate.ToUniversalTime():yyyyMMddTHHmmssZ}");
        sb.AppendLine($"DTEND:{endDate.ToUniversalTime():yyyyMMddTHHmmssZ}");
        sb.AppendLine($"SUMMARY:{subject}");
        sb.AppendLine($"LOCATION:{location}");
        sb.AppendLine($"DESCRIPTION:Cita con el Dr./Dra. {doctorName}.");
        sb.AppendLine("END:VEVENT");
        sb.AppendLine("END:VCALENDAR");

        return Encoding.UTF8.GetBytes(sb.ToString());
    }

    private string BuildEmailBody(string patientName, DateTime appointmentDate, TimeSpan startTime, string doctorName, string location)
    {
        return $@"
            <h3>Hola {patientName},</h3>
            <p>Te confirmamos tu cita en la Clínica Dental Alegría.</p>
            <p><strong>Fecha:</strong> {appointmentDate:dd/MM/yyyy}</p>
            <p><strong>Hora:</strong> {startTime:hh\\:mm} hrs</p>
            <p><strong>Odontólogo(a):</strong> {doctorName}</p>
            <p><strong>Sede:</strong> {location}</p>
            <p>Hemos adjuntado una invitación para que puedas añadirla fácilmente a tu calendario.</p>
            <p>¡Te esperamos!</p>
        ";
    }
}