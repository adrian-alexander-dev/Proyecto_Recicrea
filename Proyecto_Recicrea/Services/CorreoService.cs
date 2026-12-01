using System.Net;
using System.Net.Mail;

namespace Proyecto_Recicrea.Services;

// Envía correos por SMTP con la sección "Smtp" de la configuración (Gmail por defecto).
// Usuario y Password van en user-secrets, nunca en appsettings.json.
public class CorreoService(IConfiguration cfg, ILogger<CorreoService> log, IWebHostEnvironment env)
{
    // Devuelve false si el servidor SMTP rechazó el envío (credenciales malas, sin red...).
    public async Task<bool> EnviarAsync(string para, string asunto, string html)
    {
        var s = cfg.GetSection("Smtp");
        if (string.IsNullOrWhiteSpace(s["Usuario"]) || string.IsNullOrWhiteSpace(s["Password"]))
        {
            // shortcut: sin credenciales, en Development el correo solo se escribe en la consola.
            if (!env.IsDevelopment()) throw new InvalidOperationException("SMTP no configurado.");
            log.LogWarning("SMTP sin credenciales. Correo para {Para} | {Asunto}\n{Html}", para, asunto, html);
            return true;
        }
        try
        {
            using var client = new SmtpClient(s["Host"], int.Parse(s["Port"] ?? "587"))
            {
                EnableSsl = true,
                Timeout = 15000,
                Credentials = new NetworkCredential(s["Usuario"], s["Password"])
            };
            var de = string.IsNullOrWhiteSpace(s["De"]) ? s["Usuario"]! : s["De"]!;
            using var msg = new MailMessage(new MailAddress(de, "Recicrea"), new MailAddress(para))
            {
                Subject = asunto, Body = html, IsBodyHtml = true
            };
            await client.SendMailAsync(msg);
            return true;
        }
        catch (Exception ex) when (ex is SmtpException or InvalidOperationException or FormatException)
        {
            log.LogError(ex, "No se pudo enviar el correo a {Para}", para);
            return false;
        }
    }
}
