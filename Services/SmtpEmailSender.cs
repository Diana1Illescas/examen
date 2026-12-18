using System.Net;
using System.Net.Mail;
using Microsoft.AspNetCore.Identity.UI.Services;

namespace PrimeVideoApp.Services;

// Credenciales SMTP: se leen de user-secrets / variables de entorno (nunca en el repo).
public class SmtpEmailSender : IEmailSender
{
    private readonly IConfiguration _cfg;
    private readonly ILogger<SmtpEmailSender> _log;
    public SmtpEmailSender(IConfiguration cfg, ILogger<SmtpEmailSender> log) { _cfg = cfg; _log = log; }

    public async Task SendEmailAsync(string email, string subject, string htmlMessage)
    {
        var host = _cfg["Smtp:Host"];
        var user = _cfg["Smtp:User"];
        var pass = _cfg["Smtp:Password"];
        var from = _cfg["Smtp:From"];
        if (string.IsNullOrWhiteSpace(user) || string.IsNullOrWhiteSpace(pass))
        {
            _log.LogWarning("SMTP no configurado. Correo para {Email}: {Subject}\n{Body}", email, subject, htmlMessage);
            return;
        }

        var cuerpo = $@"<div style='font-family:Arial,sans-serif;max-width:520px;margin:auto;border:1px solid #ddd;border-radius:8px;overflow:hidden'>
  <div style='background:#00A8E1;color:#fff;padding:16px;font-size:20px'>PrimeVideo - ESPE</div>
  <div style='padding:20px;color:#222'>{htmlMessage}</div>
  <div style='background:#f4f4f4;color:#777;padding:10px;font-size:12px'>Mensaje automatico. No responder.</div>
</div>";

        using var client = new SmtpClient(host, int.Parse(_cfg["Smtp:Port"] ?? "587"))
        {
            EnableSsl = true,
            Credentials = new NetworkCredential(user, pass)
        };
        using var msg = new MailMessage(from ?? user, email, subject, cuerpo) { IsBodyHtml = true };
        await client.SendMailAsync(msg);
    }
}
