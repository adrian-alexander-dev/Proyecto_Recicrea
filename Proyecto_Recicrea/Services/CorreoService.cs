using System.Net;
using System.Net.Mail;

namespace Proyecto_Recicrea.Services;

// Envía correos por SMTP con la sección "Smtp" de la configuración.
public class CorreoService(IConfiguration cfg, ILogger<CorreoService> log, IWebHostEnvironment env)
{
    public async Task EnviarAsync(string para, string asunto, string html)
    {
        var s = cfg.GetSection("Smtp");
        if (string.IsNullOrWhiteSpace(s["Host"]))
        {
            // shortcut: sin SMTP configurado, en Development el correo solo se escribe en la consola; configurar Smtp antes de presentar.
            if (!env.IsDevelopment()) throw new InvalidOperationException("SMTP no configurado.");
            log.LogWarning("SMTP no configurado. Correo para {Para} | {Asunto}\n{Html}", para, asunto, html);
            return;
        }
        using var client = new SmtpClient(s["Host"], int.Parse(s["Port"] ?? "587"))
        {
            EnableSsl = true,
            Credentials = new NetworkCredential(s["Usuario"], s["Password"])
        };
        using var msg = new MailMessage(new MailAddress(s["De"] ?? s["Usuario"]!, "Recicrea"), new MailAddress(para))
        {
            Subject = asunto, Body = html, IsBodyHtml = true
        };
        await client.SendMailAsync(msg);
    }
}
