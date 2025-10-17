using MailKit.Net.Smtp;
using MailKit.Security;
using Microsoft.Extensions.Options;
using MimeKit;
using System.Text;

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

    public async Task SendAppointmentConfirmationAsync(
        string toEmail, string patientName,
        DateTime appointmentDate, TimeSpan startTime, TimeSpan endTime,
        string doctorName, string location)
    {
        var subject = "Confirmación de Cita - Clínica Dental Alegría";
        var htmlBody = BuildEmailBody(patientName, appointmentDate, startTime, doctorName, location);

        // 1) Construir el mensaje
        var message = new MimeMessage();
        message.From.Add(new MailboxAddress(_mailSettings.DisplayName, _mailSettings.Mail)); // From == usuario SMTP
        message.To.Add(MailboxAddress.Parse(toEmail));
        message.Subject = subject;

        // 2) Partes: HTML + CALENDAR (MIME correcto)
        var htmlPart = new TextPart("html") { Text = htmlBody };

        // ICS como texto plano (UTF-8) para evitar FormatException
        var icsText = GenerateIcsText(appointmentDate, startTime, endTime, doctorName, location, subject, toEmail);

        var calendarPart = new TextPart("calendar")
        {
            Text = icsText
        };
        // MIME indispensable para que clientes lo traten como invitación
        calendarPart.ContentType.Charset = "utf-8";
        calendarPart.ContentType.Parameters.Add("method", "REQUEST");
        // ⚠️ No usar ContentType.Parameters["name"] para evitar FormatException
        calendarPart.ContentDisposition = new ContentDisposition("attachment")
        {
            FileName = "invitacion.ics"
        };

        var body = new Multipart("mixed") { htmlPart, calendarPart };
        message.Body = body;

        // 3) Enviar por Gmail: 587 + STARTTLS + App Password
        using var smtp = new SmtpClient();
        await smtp.ConnectAsync(_mailSettings.Host, _mailSettings.Port, SecureSocketOptions.StartTls);
        await smtp.AuthenticateAsync(_mailSettings.Mail, _mailSettings.Password);
        await smtp.SendAsync(message);
        await smtp.DisconnectAsync(true);
    }

    // ICS con METHOD:REQUEST + ORGANIZER + ATTENDEE (UTC "Z")
    private string GenerateIcsText(
        DateTime appointmentDate, TimeSpan startTime, TimeSpan endTime,
        string doctorName, string location, string subject, string toEmail)
    {
        var startUtc = new DateTime(
            appointmentDate.Year, appointmentDate.Month, appointmentDate.Day,
            startTime.Hours, startTime.Minutes, 0, DateTimeKind.Utc);

        var endUtc = new DateTime(
            appointmentDate.Year, appointmentDate.Month, appointmentDate.Day,
            endTime.Hours, endTime.Minutes, 0, DateTimeKind.Utc);

        var uid = $"{Guid.NewGuid()}@clinicasalegria";
        var sb = new StringBuilder();
        sb.AppendLine("BEGIN:VCALENDAR");
        sb.AppendLine("PRODID:-//Clinicas Alegria//Odonto//ES");
        sb.AppendLine("VERSION:2.0");
        sb.AppendLine("METHOD:REQUEST");
        sb.AppendLine("BEGIN:VEVENT");
        sb.AppendLine($"UID:{uid}");
        sb.AppendLine($"DTSTAMP:{DateTime.UtcNow:yyyyMMddTHHmmssZ}");
        sb.AppendLine($"DTSTART:{startUtc:yyyyMMddTHHmmssZ}");
        sb.AppendLine($"DTEND:{endUtc:yyyyMMddTHHmmssZ}");
        sb.AppendLine("STATUS:CONFIRMED");
        sb.AppendLine($"SUMMARY:{subject}");
        sb.AppendLine($"LOCATION:{location}");
        sb.AppendLine($"DESCRIPTION:Cita con {doctorName}.");
        sb.AppendLine($"ORGANIZER;CN={_mailSettings.DisplayName}:MAILTO:{_mailSettings.Mail}");
        sb.AppendLine($"ATTENDEE;CN={toEmail};RSVP=TRUE:MAILTO:{toEmail}");
        sb.AppendLine("SEQUENCE:0");
        sb.AppendLine("END:VEVENT");
        sb.AppendLine("END:VCALENDAR");
        return sb.ToString();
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
            <p>Adjuntamos una invitación (.ics) para añadirla a tu calendario.</p>
            <p>¡Te esperamos!</p>";
    }
}
