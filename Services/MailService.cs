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

    // ====================================================
    // ENVÍO SIMPLE SIN ARCHIVO ICS (prueba de Gmail SMTP)
    // ====================================================
    public async Task SendAppointmentConfirmationAsync(
        string toEmail,
        string patientName,
        DateTime appointmentDate,
        TimeSpan startTime,
        TimeSpan endTime,
        string doctorName,
        string location)
    {
        var subject = "Confirmación de Cita - Clínica Dental Alegría";
        var htmlBody = BuildEmailBody(patientName, appointmentDate, startTime, doctorName, location);

        // ===== Construcción del correo =====
        var message = new MimeMessage();
        message.From.Add(new MailboxAddress(_mailSettings.DisplayName, _mailSettings.Mail));
        message.To.Add(MailboxAddress.Parse(toEmail));
        message.Subject = subject;

        // Cuerpo solo en HTML
        var htmlPart = new TextPart("html") { Text = htmlBody };
        message.Body = htmlPart;

        // ===== Envío vía Gmail (App Password) =====
        using var smtp = new SmtpClient();

        await smtp.ConnectAsync(_mailSettings.Host, _mailSettings.Port, SecureSocketOptions.StartTls);
        await smtp.AuthenticateAsync(_mailSettings.Mail, _mailSettings.Password);
        await smtp.SendAsync(message);
        await smtp.DisconnectAsync(true);
    }

    // ====================================================
    // CUERPO HTML DEL MENSAJE
    // ====================================================
    private string BuildEmailBody(
        string patientName,
        DateTime appointmentDate,
        TimeSpan startTime,
        string doctorName,
        string location)
    {
        var hora = $"{startTime.Hours:D2}:{startTime.Minutes:D2}";

        return $@"
            <h3>Hola {patientName},</h3>
            <p>Te confirmamos tu cita en la <strong>Clínica Dental Alegría</strong>.</p>
            <p><strong>Fecha:</strong> {appointmentDate:dd/MM/yyyy}</p>
            <p><strong>Hora:</strong> {hora} hrs</p>
            <p><strong>Odontólogo(a):</strong> {doctorName}</p>
            <p><strong>Sede:</strong> {location}</p>
            <br />
            <p>¡Gracias por confiar en nosotros! Te esperamos.</p>
            <hr />
            <small>Este es un mensaje automático, por favor no responder.</small>";
    }
}
