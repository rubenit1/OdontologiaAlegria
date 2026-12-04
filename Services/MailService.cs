using MailKit.Net.Smtp;
using MailKit.Security;
using Microsoft.Extensions.Options;
using MimeKit;
using MimeKit.Cryptography;
using System;
using System.Threading.Tasks;
using Ical.Net;
using Ical.Net.CalendarComponents;
using Ical.Net.DataTypes;
using Ical.Net.Serialization;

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
        string toEmail,
        string patientName,
        DateTime appointmentDate,
        TimeSpan startTime,
        TimeSpan endTime,
        string doctorName,
        string location)
    {
        var subject = "Confirmación de Cita - Clínica Dental Alegría";
        var hora = $"{startTime.Hours:D2}:{startTime.Minutes:D2}";
        var htmlBody = $@"
            <h3>Hola {patientName},</h3>
            <p>Te confirmamos tu cita en la <strong>Clínica Dental Alegría</strong>.</p>
            <p><strong>Fecha:</strong> {appointmentDate:dd/MM/yyyy}</p>
            <p><strong>Hora:</strong> {hora} hrs (hora local de Guatemala)</p>
            <p><strong>Odontólogo(a):</strong> {doctorName}</p>
            <p><strong>Sede:</strong> {location}</p>
            <p>Adjuntamos una invitación (.ics) para añadirla a tu calendario.</p>
            <p>¡Te esperamos!</p>";

        await SendEmailWithCalendarEventAsync(toEmail, patientName, subject, htmlBody, appointmentDate, startTime, endTime, doctorName, location);
    }

    public async Task SendRescheduleNotificationAsync(
        string toEmail,
        string patientName,
        DateTime newAppointmentDate,
        TimeSpan newStartTime,
        TimeSpan newEndTime,
        string doctorName,
        string location)
    {
        var subject = "Aviso de Reagendamiento de Cita - Clínica Dental Alegría";
        var hora = $"{newStartTime.Hours:D2}:{newStartTime.Minutes:D2}";
        var htmlBody = $@"
            <h3>Hola {patientName},</h3>
            <p>Te informamos que tu cita en la <strong>Clínica Dental Alegría</strong> ha sido <strong>REAGENDADA</strong>.</p>
            <p><strong>Nueva Fecha:</strong> {newAppointmentDate:dd/MM/yyyy}</p>
            <p><strong>Nueva Hora:</strong> {hora} hrs (hora local de Guatemala)</p>
            <p><strong>Odontólogo(a):</strong> {doctorName}</p>
            <p><strong>Sede:</strong> {location}</p>
            <p>Adjuntamos la invitación actualizada (.ics) para tu calendario.</p>";

        await SendEmailWithCalendarEventAsync(toEmail, patientName, subject, htmlBody, newAppointmentDate, newStartTime, newEndTime, doctorName, location);
    }

    public async Task SendUpdateNotificationAsync(
        string toEmail,
        string patientName,
        DateTime appointmentDate,
        TimeSpan startTime,
        TimeSpan endTime,
        string doctorName,
        string location)
    {
        var subject = "Aviso de Actualización de Cita - Clínica Dental Alegría";
        var hora = $"{startTime.Hours:D2}:{startTime.Minutes:D2}";
        var htmlBody = $@"
            <h3>Hola {patientName},</h3>
            <p>Te informamos que los detalles de tu cita en la <strong>Clínica Dental Alegría</strong> han sido <strong>ACTUALIZADOS</strong>.</p>
            <p>Los datos más recientes son:</p>
            <p><strong>Fecha:</strong> {appointmentDate:dd/MM/yyyy}</p>
            <p><strong>Hora:</strong> {hora} hrs (hora local de Guatemala)</p>
            <p><strong>Odontólogo(a):</strong> {doctorName}</p>
            <p><strong>Sede:</strong> {location}</p>
            <p>Hemos actualizado la invitación en tu calendario.</p>";

        await SendEmailWithCalendarEventAsync(toEmail, patientName, subject, htmlBody, appointmentDate, startTime, endTime, doctorName, location);
    }

    private async Task SendEmailWithCalendarEventAsync(
        string toEmail, string patientName, string subject, string htmlBody,
        DateTime appointmentDate, TimeSpan startTime, TimeSpan endTime, string doctorName, string location)
    {
        var calendar = new Calendar { Method = "REQUEST", ProductId = "-//Clinica Dental Alegría//Citas//ES" };
        var tz = new VTimeZone("America/Guatemala");
        calendar.AddTimeZone(tz);

        var startLocal = new CalDateTime(appointmentDate.Year, appointmentDate.Month, appointmentDate.Day, startTime.Hours, startTime.Minutes, 0, "America/Guatemala");
        var endLocal = new CalDateTime(appointmentDate.Year, appointmentDate.Month, appointmentDate.Day, endTime.Hours, endTime.Minutes, 0, "America/Guatemala");

        var evt = new CalendarEvent
        {
            Summary = subject,
            Description = $"Cita con {doctorName} en {location}.",
            Location = location,
            Start = startLocal,
            End = endLocal,
            Uid = Guid.NewGuid().ToString(),
            Status = "CONFIRMED",
            Organizer = new Organizer($"MAILTO:{_mailSettings.Mail}") { CommonName = _mailSettings.DisplayName }
        };
        evt.Attendees.Add(new Attendee($"MAILTO:{toEmail}") { CommonName = patientName, Rsvp = true });
        evt.Alarms.Add(new Alarm { Action = AlarmAction.Display, Trigger = new Trigger(new Duration(-0, 0, -30, 0)), Description = "Recordatorio de cita odontológica" });
        calendar.Events.Add(evt);

        var serializer = new CalendarSerializer();
        var icsString = serializer.SerializeToString(calendar);

        var message = new MimeMessage();
        message.From.Add(new MailboxAddress(_mailSettings.DisplayName, _mailSettings.Mail));
        message.To.Add(MailboxAddress.Parse(toEmail));
        message.Subject = subject;

        var htmlPart = new TextPart("html") { Text = htmlBody };
        var calendarPart = new TextPart("calendar") { Text = icsString };

        if (!calendarPart.ContentType.Parameters.Contains("method"))
            calendarPart.ContentType.Parameters.Add("method", "REQUEST");
        else
            calendarPart.ContentType.Parameters["method"] = "REQUEST";

        if (!calendarPart.ContentType.Parameters.Contains("charset"))
            calendarPart.ContentType.Parameters.Add("charset", "utf-8");
        else
            calendarPart.ContentType.Parameters["charset"] = "utf-8";

        if (!calendarPart.Headers.Contains("Content-Class"))
            calendarPart.Headers.Add("Content-Class", "urn:content-classes:calendarmessage");

        var multipart = new Multipart("alternative") { htmlPart, calendarPart };
        message.Body = multipart;

        using var smtp = new SmtpClient();
        await smtp.ConnectAsync(_mailSettings.Host, _mailSettings.Port, SecureSocketOptions.StartTls);
        // App Passwords de Gmail solo funcionan con AUTH LOGIN — desactivar todo lo demás
        smtp.AuthenticationMechanisms.Clear();
        smtp.AuthenticationMechanisms.Add("LOGIN");
        await smtp.AuthenticateAsync(_mailSettings.Mail, _mailSettings.Password);
        await smtp.SendAsync(message);
        await smtp.DisconnectAsync(true);
    }

    // --- 👇 MÉTODO NUEVO AÑADIDO ---
    public async Task SendCancellationNotificationAsync(
        string toEmail,
        string patientName,
        DateTime appointmentDate,
        TimeSpan startTime)
    {
        var subject = "Aviso de Cancelación de Cita - Clínica Dental Alegría";
        var hora = $"{startTime.Hours:D2}:{startTime.Minutes:D2}";

        var htmlBody = $@"
            <h3>Hola {patientName},</h3>
            <p>Te informamos que tu cita en la <strong>Clínica Dental Alegría</strong> ha sido <strong>CANCELADA</strong>.</p>
            <p>Detalles de la cita cancelada:</p>
            <ul>
                <li><strong>Fecha:</strong> {appointmentDate:dd/MM/yyyy}</li>
                <li><strong>Hora:</strong> {hora} hrs</li>
            </ul>
            <p>Si deseas programar una nueva cita, no dudes en contactarnos.</p>";

        var message = new MimeMessage();
        message.From.Add(new MailboxAddress(_mailSettings.DisplayName, _mailSettings.Mail));
        message.To.Add(MailboxAddress.Parse(toEmail));
        message.Subject = subject;
        message.Body = new TextPart("html") { Text = htmlBody };

        using var smtp = new SmtpClient();
        await smtp.ConnectAsync(_mailSettings.Host, _mailSettings.Port, SecureSocketOptions.StartTls);
        // App Passwords de Gmail solo funcionan con AUTH LOGIN — desactivar todo lo demás
        smtp.AuthenticationMechanisms.Clear();
        smtp.AuthenticationMechanisms.Add("LOGIN");
        await smtp.AuthenticateAsync(_mailSettings.Mail, _mailSettings.Password);
        await smtp.SendAsync(message);
        await smtp.DisconnectAsync(true);
    }
    public async Task SendRecordatorioAsync(
        string toEmail,
        string patientName,
        DateTime fechaHoraInicio,
        DateTime fechaHoraFin,
        string doctorName,
        string location,
        string tipo) // "24H" | "2H"
    {
        var hora       = fechaHoraInicio.ToString("hh:mm tt");
        var horaFin    = fechaHoraFin.ToString("hh:mm tt");
        var fecha      = fechaHoraInicio.ToString("dd/MM/yyyy");
        bool es24h     = tipo == "24H";

        var subject = es24h
            ? "Recordatorio: Tu cita es mañana — Clínica Dental Alegría"
            : "Tu cita dental es en 2 horas — Clínica Dental Alegría";

        var intro = es24h
            ? $"Te recordamos que <strong>mañana</strong> tienes una cita en la <strong>Clínica Dental Alegría</strong>."
            : $"Tu cita dental es <strong>hoy en aproximadamente 2 horas</strong>. ¡Ya casi es tu turno!";

        var htmlBody = $@"
            <div style='font-family:Arial,sans-serif;max-width:600px;margin:auto;padding:24px;
                        border:1px solid #e0e0e0;border-radius:12px;background:#ffffff;'>
                <div style='text-align:center;margin-bottom:20px;'>
                    <h2 style='color:#0d7377;margin:0;'>🦷 Clínicas Alegría</h2>
                    <p style='color:#888;font-size:13px;margin-top:4px;'>Tu sonrisa, nuestra mayor alegría</p>
                </div>
                <h3 style='color:#2c3e50;'>Hola {patientName},</h3>
                <p style='font-size:16px;color:#444;'>{intro}</p>
                <div style='background:#f0fafa;border-left:4px solid #0d7377;border-radius:8px;
                            padding:16px 20px;margin:20px 0;'>
                    <p style='margin:6px 0;'><strong>📅 Fecha:</strong> {fecha}</p>
                    <p style='margin:6px 0;'><strong>🕐 Hora:</strong> {hora} – {horaFin}</p>
                    <p style='margin:6px 0;'><strong>👨‍⚕️ Odontólogo(a):</strong> {doctorName}</p>
                    <p style='margin:6px 0;'><strong>📍 Sede:</strong> {location}</p>
                </div>
                <p style='font-size:14px;color:#666;'>Si necesitas cancelar o reagendar, contáctanos con anticipación.</p>
                <hr style='border:0;border-top:1px solid #eee;margin:24px 0;'/>
                <p style='text-align:center;color:#bbb;font-size:12px;'>
                    &copy; {DateTime.Now.Year} Clínicas Alegría
                </p>
            </div>";

        var message = new MimeMessage();
        message.From.Add(new MailboxAddress(_mailSettings.DisplayName, _mailSettings.Mail));
        message.To.Add(MailboxAddress.Parse(toEmail));
        message.Subject = subject;
        message.Body = new TextPart("html") { Text = htmlBody };

        using var smtp = new SmtpClient();
        await smtp.ConnectAsync(_mailSettings.Host, _mailSettings.Port, SecureSocketOptions.StartTls);
        smtp.AuthenticationMechanisms.Clear();
        smtp.AuthenticationMechanisms.Add("LOGIN");
        await smtp.AuthenticateAsync(_mailSettings.Mail, _mailSettings.Password);
        await smtp.SendAsync(message);
        await smtp.DisconnectAsync(true);
    }

    public async Task SendRecetaAsync(
        string toEmail,
        string patientName,
        byte[] pdfBytes,
        int recetaId,
        string doctorName)
    {
        var subject = "Tu receta médica — Clínicas Alegría";

        var htmlBody = $@"
            <div style='font-family:Arial,sans-serif;max-width:600px;margin:auto;padding:24px;
                        border:1px solid #e0e0e0;border-radius:12px;background:#ffffff;'>
                <div style='text-align:center;margin-bottom:20px;'>
                    <h2 style='color:#0d7377;margin:0;'>🦷 Clínicas Alegría</h2>
                    <p style='color:#888;font-size:13px;margin-top:4px;'>Tu sonrisa, nuestra mayor alegría</p>
                </div>
                <h3 style='color:#2c3e50;'>Hola {patientName},</h3>
                <p style='font-size:16px;color:#444;'>
                    Adjuntamos tu <strong>receta médica</strong> emitida por <strong>{doctorName}</strong>
                    en la Clínica Dental Alegría.
                </p>
                <div style='background:#f0fafa;border-left:4px solid #0d7377;border-radius:8px;
                            padding:16px 20px;margin:20px 0;'>
                    <p style='margin:6px 0;'>📄 Encontrarás el documento PDF adjunto a este correo.</p>
                    <p style='margin:6px 0;font-size:14px;color:#666;'>
                        Sigue las indicaciones de dosis y frecuencia según lo prescrito.
                        Ante cualquier duda, contáctanos.
                    </p>
                </div>
                <hr style='border:0;border-top:1px solid #eee;margin:24px 0;'/>
                <p style='text-align:center;color:#bbb;font-size:12px;'>
                    &copy; {DateTime.Now.Year} Clínicas Alegría
                </p>
            </div>";

        var builder = new BodyBuilder { HtmlBody = htmlBody };
        builder.Attachments.Add($"receta-{recetaId:D4}.pdf", pdfBytes, ContentType.Parse("application/pdf"));

        var message = new MimeMessage();
        message.From.Add(new MailboxAddress(_mailSettings.DisplayName, _mailSettings.Mail));
        message.To.Add(MailboxAddress.Parse(toEmail));
        message.Subject = subject;
        message.Body = builder.ToMessageBody();

        using var smtp = new SmtpClient();
        await smtp.ConnectAsync(_mailSettings.Host, _mailSettings.Port, SecureSocketOptions.StartTls);
        smtp.AuthenticationMechanisms.Clear();
        smtp.AuthenticationMechanisms.Add("LOGIN");
        await smtp.AuthenticateAsync(_mailSettings.Mail, _mailSettings.Password);
        await smtp.SendAsync(message);
        await smtp.DisconnectAsync(true);
    }

    public async Task SendSeguimientoAsync(
        string toEmail,
        string patientName,
        DateTime fechaCita,
        string doctorName,
        string sede)
    {
        var fecha   = fechaCita.ToString("dd/MM/yyyy");
        var subject = "¿Cómo te has sentido después de tu cita? — Clínicas Alegría";

        var htmlBody = $@"
            <div style='font-family:Arial,sans-serif;max-width:600px;margin:auto;padding:24px;
                        border:1px solid #e0e0e0;border-radius:12px;background:#ffffff;'>
                <div style='text-align:center;margin-bottom:20px;'>
                    <h2 style='color:#0d7377;margin:0;'>🦷 Clínicas Alegría</h2>
                    <p style='color:#888;font-size:13px;margin-top:4px;'>Tu sonrisa, nuestra mayor alegría</p>
                </div>
                <h3 style='color:#2c3e50;'>Hola {patientName},</h3>
                <p style='font-size:16px;color:#444;'>
                    Han pasado unos días desde tu cita del <strong>{fecha}</strong> con
                    <strong>{doctorName}</strong> en nuestra sede <strong>{sede}</strong>,
                    y queremos saber cómo te has sentido.
                </p>
                <div style='background:#f0fafa;border-left:4px solid #0d7377;border-radius:8px;
                            padding:16px 20px;margin:20px 0;'>
                    <p style='margin:6px 0;font-weight:bold;color:#0d7377;'>Recuerda estos cuidados post-tratamiento:</p>
                    <ul style='margin:8px 0;padding-left:20px;color:#444;line-height:1.8;'>
                        <li>Sigue las indicaciones de higiene que te recomendó tu odontólogo/a.</li>
                        <li>Evita alimentos muy duros o muy calientes por 24-48 horas si tuviste algún procedimiento.</li>
                        <li>Si tomaste antibióticos o analgésicos, completa el tratamiento indicado.</li>
                    </ul>
                </div>
                <p style='font-size:15px;color:#444;'>
                    Si tienes alguna molestia, duda o necesitas una consulta de seguimiento,
                    no dudes en contactarnos. Estamos aquí para ayudarte. 😊
                </p>
                <div style='text-align:center;margin:28px 0;'>
                    <a href='https://clinicas-alegria.vercel.app'
                       style='background:#0d7377;color:#fff;padding:12px 28px;border-radius:8px;
                              text-decoration:none;font-weight:bold;font-size:15px;'>
                        Agendar seguimiento
                    </a>
                </div>
                <hr style='border:0;border-top:1px solid #eee;margin:24px 0;'/>
                <p style='text-align:center;color:#bbb;font-size:12px;'>
                    &copy; {DateTime.Now.Year} Clínicas Alegría
                </p>
            </div>";

        var message = new MimeMessage();
        message.From.Add(new MailboxAddress(_mailSettings.DisplayName, _mailSettings.Mail));
        message.To.Add(MailboxAddress.Parse(toEmail));
        message.Subject = subject;
        message.Body = new TextPart("html") { Text = htmlBody };

        using var smtp = new SmtpClient();
        await smtp.ConnectAsync(_mailSettings.Host, _mailSettings.Port, SecureSocketOptions.StartTls);
        smtp.AuthenticationMechanisms.Clear();
        smtp.AuthenticationMechanisms.Add("LOGIN");
        await smtp.AuthenticateAsync(_mailSettings.Mail, _mailSettings.Password);
        await smtp.SendAsync(message);
        await smtp.DisconnectAsync(true);
    }

    // Marketing desactivado por decisión de Rubén (26/11/2026): el módulo no se usará más.
    // Se conserva el código sin compilar. Para reactivarlo, definir el símbolo MARKETING en el .csproj.
#if MARKETING
    public async Task SendMarketingEmailAsync(string toEmail, string patientName, string subject, string plainTextBody, string? bannerUrl = null, int edad = 0, string genero = "", string estadoCivil = "")
    {
        var formattedBody = plainTextBody.Replace("\n", "<br/>")
            .Replace("[Nombre]", patientName)
            .Replace("[Edad]", edad.ToString())
            .Replace("[Genero]", genero)
            .Replace("[EstadoCivil]", estadoCivil);

        // Si el banner es base64, se embebe como adjunto CID para compatibilidad con todos los clientes de correo
        bool hasBase64Banner = !string.IsNullOrEmpty(bannerUrl) && bannerUrl.StartsWith("data:image/");
        bool hasUrlBanner    = !string.IsNullOrEmpty(bannerUrl) && !hasBase64Banner;

        var bannerHtml = hasBase64Banner
            ? "<div style='text-align:center;margin-bottom:20px;'><img src='cid:banner_img' style='max-width:100%;border-radius:10px;box-shadow:0 4px 8px rgba(0,0,0,0.1);' alt='Banner Campaña'/></div>"
            : hasUrlBanner
                ? $"<div style='text-align:center;margin-bottom:20px;'><img src='{bannerUrl}' style='max-width:100%;border-radius:10px;box-shadow:0 4px 8px rgba(0,0,0,0.1);' alt='Banner Campaña'/></div>"
                : "";

        var htmlBody = $@"
            <div style='font-family: Arial, sans-serif; max-width: 600px; margin: auto; padding: 20px; border: 1px solid #eee; border-radius: 15px;'>
                <div style='text-align: center; padding-bottom: 20px;'>
                    <h1 style='color: #2c3e50; margin: 0;'>Clínicas Alegría</h1>
                    <p style='color: #7f8c8d; font-size: 14px; margin-top: 5px;'>Tu sonrisa, nuestra mayor alegría</p>
                </div>
                {bannerHtml}
                <div style='color: #34495e; line-height: 1.6; font-size: 16px;'>
                    {formattedBody}
                </div>
                <hr style='border: 0; border-top: 1px solid #eee; margin: 30px 0;'/>
                <div style='text-align: center; color: #bdc3c7; font-size: 12px;'>
                    <p>&copy; {DateTime.Now.Year} Clínicas Alegría. Todos los derechos reservados.</p>
                    <p>Si no deseas recibir más correos, puedes contactarnos directamente.</p>
                </div>
            </div>";

        var message = new MimeMessage();
        message.From.Add(new MailboxAddress(_mailSettings.DisplayName, _mailSettings.Mail));
        message.To.Add(MailboxAddress.Parse(toEmail));
        message.Subject = subject;

        var htmlPart = new TextPart("html") { Text = htmlBody };

        if (hasBase64Banner)
        {
            // Extraer mime-type y bytes del data URI
            var comma      = bannerUrl!.IndexOf(',');
            var meta       = bannerUrl[5..bannerUrl.IndexOf(';')]; // e.g. "image/jpeg"
            var imgBytes   = Convert.FromBase64String(bannerUrl[(comma + 1)..]);
            var ext        = meta.Split('/').Last(); // "jpeg" | "png" | "gif"

            var imgPart = new MimePart(meta)
            {
                Content            = new MimeContent(new System.IO.MemoryStream(imgBytes)),
                ContentDisposition = new ContentDisposition(ContentDisposition.Inline),
                ContentTransferEncoding = ContentEncoding.Base64,
                ContentId          = "banner_img",
                FileName           = $"banner.{ext}"
            };

            var related = new MultipartRelated { htmlPart, imgPart };
            message.Body = related;
        }
        else
        {
            message.Body = htmlPart;
        }

        // System.Net.Mail funciona con App Passwords de Gmail; MailKit falla por negociación TLS/AUTH
        using var netSmtp = new System.Net.Mail.SmtpClient(_mailSettings.Host, _mailSettings.Port)
        {
            EnableSsl             = true,
            UseDefaultCredentials = false,
            Credentials           = new System.Net.NetworkCredential(_mailSettings.Mail, _mailSettings.Password)
        };

        if (hasBase64Banner)
        {
            var comma    = bannerUrl!.IndexOf(',');
            var meta     = bannerUrl[5..bannerUrl.IndexOf(';')];
            var imgBytes = Convert.FromBase64String(bannerUrl[(comma + 1)..]);

            var netMsg = new System.Net.Mail.MailMessage(_mailSettings.Mail, toEmail, subject, "")
                { IsBodyHtml = true };
            var av = System.Net.Mail.AlternateView.CreateAlternateViewFromString(htmlBody, null, "text/html");
            av.LinkedResources.Add(new System.Net.Mail.LinkedResource(
                new System.IO.MemoryStream(imgBytes), meta) { ContentId = "banner_img" });
            netMsg.AlternateViews.Add(av);
            await netSmtp.SendMailAsync(netMsg);
        }
        else
        {
            await netSmtp.SendMailAsync(new System.Net.Mail.MailMessage(
                _mailSettings.Mail, toEmail, subject, htmlBody) { IsBodyHtml = true });
        }
    }
#endif

    public async Task SendPasswordResetAsync(string toEmail, string usuarioNombre, string resetUrl)
    {
        var htmlBody = $@"
<!DOCTYPE html>
<html lang=""es"">
<head><meta charset=""UTF-8""></head>
<body style=""font-family:'Inter var',sans-serif;background:#f8fafc;margin:0;padding:0;"">
  <table width=""100%"" cellpadding=""0"" cellspacing=""0"" style=""background:#f8fafc;padding:40px 0;"">
    <tr><td align=""center"">
      <table width=""520"" cellpadding=""0"" cellspacing=""0"" style=""background:#ffffff;border-radius:12px;overflow:hidden;box-shadow:0 2px 8px rgba(0,0,0,.08);"">
        <tr><td style=""background:#0d47a1;padding:28px 40px;"">
          <p style=""margin:0;font-size:18px;font-weight:700;color:#ffffff;"">Odontología Alegría</p>
          <p style=""margin:4px 0 0;font-size:13px;color:#90caf9;"">Sistema de Gestión Dental</p>
        </td></tr>
        <tr><td style=""padding:36px 40px 28px;"">
          <p style=""margin:0 0 8px;font-size:15px;color:#1e293b;"">Hola, <strong>{usuarioNombre}</strong></p>
          <p style=""margin:0 0 24px;font-size:14px;color:#64748b;line-height:1.6;"">
            Recibimos una solicitud para restablecer la contraseña de tu cuenta.
            Si no fuiste vos, podés ignorar este correo — tu contraseña no cambiará.
          </p>
          <a href=""{resetUrl}"" style=""display:inline-block;padding:13px 28px;background:#0d47a1;color:#ffffff;font-weight:600;font-size:14px;border-radius:8px;text-decoration:none;"">
            Restablecer contraseña
          </a>
          <p style=""margin:24px 0 0;font-size:12px;color:#94a3b8;"">
            Este enlace expira en <strong>1 hora</strong> y solo puede usarse una vez.
          </p>
          <p style=""margin:8px 0 0;font-size:12px;color:#94a3b8;"">
            Si el botón no funciona, copiá este enlace en tu navegador:<br>
            <span style=""color:#0d47a1;word-break:break-all;"">{resetUrl}</span>
          </p>
        </td></tr>
        <tr><td style=""background:#f1f5f9;padding:16px 40px;"">
          <p style=""margin:0;font-size:12px;color:#94a3b8;"">Odontología Alegría · Sistema de Gestión Dental</p>
        </td></tr>
      </table>
    </td></tr>
  </table>
</body>
</html>";

        var message = new MimeMessage();
        message.From.Add(new MailboxAddress(_mailSettings.DisplayName, _mailSettings.Mail));
        message.To.Add(MailboxAddress.Parse(toEmail));
        message.Subject = "Restablecer contraseña — Odontología Alegría";
        message.Body = new TextPart("html") { Text = htmlBody };

        using var smtp = new MailKit.Net.Smtp.SmtpClient();
        await smtp.ConnectAsync(_mailSettings.Host, _mailSettings.Port, MailKit.Security.SecureSocketOptions.StartTls);
        smtp.AuthenticationMechanisms.Clear();
        smtp.AuthenticationMechanisms.Add("LOGIN");
        await smtp.AuthenticateAsync(_mailSettings.Mail, _mailSettings.Password);
        await smtp.SendAsync(message);
        await smtp.DisconnectAsync(true);
    }
}