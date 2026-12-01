using System.Security.Claims;
using System.Security.Cryptography;
using System.Text;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Proyecto_Recicrea.Data;
using Proyecto_Recicrea.Models;
using Proyecto_Recicrea.Services;

namespace Proyecto_Recicrea.Controllers;

[Authorize]
public class CuentaController(RecicreaContext db, CorreoService correo) : Controller
{
    const int MaxIntentos = 5;
    static readonly TimeSpan TiempoBloqueo = TimeSpan.FromMinutes(15);
    static readonly TimeSpan VigenciaCodigo = TimeSpan.FromMinutes(15);
    readonly PasswordHasher<Usuario> hasher = new();

    // ---------- Login ----------
    [AllowAnonymous]
    public IActionResult Login(string? returnUrl) =>
        User.Identity?.IsAuthenticated == true ? RedirectToAction("Index", "Panel") : View(new LoginVM { ReturnUrl = returnUrl });

    [AllowAnonymous, HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Login(LoginVM vm)
    {
        if (!ModelState.IsValid) return View(vm);
        var u = await db.Usuarios.Include(x => x.Rol).FirstOrDefaultAsync(x => x.NombreUsuario == vm.NombreUsuario.Trim());

        string? error = null;
        if (u == null) error = "Usuario o contraseña incorrectos.";
        else if (u.Estado == EstadoCuenta.Inactivo) error = "La cuenta está inactiva. Contacte al administrador.";
        else if (u.Estado == EstadoCuenta.Bloqueado) error = "La cuenta está bloqueada por el administrador.";
        else if (u.BloqueadoHasta > DateTime.UtcNow)
            error = $"Cuenta bloqueada temporalmente por intentos fallidos. Intente en {Math.Ceiling((u.BloqueadoHasta.Value - DateTime.UtcNow).TotalMinutes)} min.";
        else if (hasher.VerifyHashedPassword(u, u.PasswordHash, vm.Password) == PasswordVerificationResult.Failed)
        {
            u.IntentosFallidos++;
            if (u.IntentosFallidos >= MaxIntentos) { u.BloqueadoHasta = DateTime.UtcNow + TiempoBloqueo; u.IntentosFallidos = 0; }
            error = "Usuario o contraseña incorrectos.";
        }

        Registrar(u?.Id, vm.NombreUsuario, "Login", error == null);
        if (error != null)
        {
            await db.SaveChangesAsync();
            ModelState.AddModelError("", error);
            return View(vm);
        }

        u!.IntentosFallidos = 0;
        u.BloqueadoHasta = null;
        u.UltimoAcceso = DateTime.UtcNow;
        await db.SaveChangesAsync();
        await IniciarSesion(u, vm.Recordarme);
        return Url.IsLocalUrl(vm.ReturnUrl) ? Redirect(vm.ReturnUrl!) : RedirectToAction("Index", "Panel");
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Logout()
    {
        Registrar(UsuarioId(), User.Identity!.Name ?? "", "Logout", true);
        await db.SaveChangesAsync();
        await HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
        TempData["Ok"] = "Sesión cerrada correctamente.";
        return RedirectToAction(nameof(Login));
    }

    // ---------- Registro (crea cuenta CLI; ADM puede cambiar el rol) ----------
    [AllowAnonymous] public IActionResult Registro() => View(new RegistroVM());

    [AllowAnonymous, HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Registro(RegistroVM vm)
    {
        if (await db.Usuarios.AnyAsync(x => x.NombreUsuario == vm.NombreUsuario))
            ModelState.AddModelError(nameof(vm.NombreUsuario), "Ese nombre de usuario ya existe");
        if (await db.Usuarios.AnyAsync(x => x.Email == vm.Email))
            ModelState.AddModelError(nameof(vm.Email), "Ese correo ya está registrado");
        if (!ModelState.IsValid) return View(vm);

        var rolCli = await db.Roles.SingleAsync(r => r.Codigo == Roles.CLI);
        var u = new Usuario { NombreUsuario = vm.NombreUsuario.Trim(), NombreCompleto = vm.NombreCompleto.Trim(), Email = vm.Email.Trim(), RolId = rolCli.Id };
        u.PasswordHash = hasher.HashPassword(u, vm.Password);
        db.Usuarios.Add(u);
        Registrar(null, u.NombreUsuario, "Registro", true);
        await db.SaveChangesAsync();
        TempData["Ok"] = "Cuenta creada. Ya puede iniciar sesión.";
        return RedirectToAction(nameof(Login));
    }

    // ---------- Olvidé mi contraseña: envía código de 6 dígitos ----------
    [AllowAnonymous] public IActionResult Olvide() => View(new OlvideVM());

    [AllowAnonymous, HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Olvide(OlvideVM vm)
    {
        if (!ModelState.IsValid) return View(vm);
        var clave = vm.UsuarioOEmail.Trim();
        var u = await db.Usuarios.FirstOrDefaultAsync(x => x.NombreUsuario == clave || x.Email == clave);
        if (u != null && u.Estado == EstadoCuenta.Activo)
        {
            await db.CodigosRecuperacion.Where(c => c.UsuarioId == u.Id && !c.Usado).ExecuteUpdateAsync(s => s.SetProperty(c => c.Usado, true));
            var codigo = RandomNumberGenerator.GetInt32(0, 1_000_000).ToString("D6");
            db.CodigosRecuperacion.Add(new CodigoRecuperacion { UsuarioId = u.Id, CodigoHash = Hash(codigo), Expira = DateTime.UtcNow + VigenciaCodigo });
            Registrar(u.Id, clave, "SolicitudCodigo", true);
            await db.SaveChangesAsync();
            if (!await correo.EnviarAsync(u.Email, "Recicrea · Código para restablecer su contraseña",
                $"<p>Hola {u.NombreCompleto},</p><p>Su código es: <b style='font-size:22px'>{codigo}</b></p><p>Vence en {VigenciaCodigo.TotalMinutes} minutos. Si no lo solicitó, ignore este correo.</p>"))
            {
                ModelState.AddModelError("", "No se pudo enviar el correo en este momento. Intente más tarde.");
                return View(vm);
            }
        }
        // Mismo mensaje exista o no la cuenta, para no revelar usuarios registrados.
        TempData["Ok"] = "Si la cuenta existe, enviamos un código a su correo registrado.";
        return RedirectToAction(nameof(Restablecer), new { u = clave });
    }

    [AllowAnonymous] public IActionResult Restablecer(string u) => View(new RestablecerVM { UsuarioOEmail = u });

    [AllowAnonymous, HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Restablecer(RestablecerVM vm)
    {
        if (!ModelState.IsValid) return View(vm);
        var clave = vm.UsuarioOEmail.Trim();
        var u = await db.Usuarios.FirstOrDefaultAsync(x => x.NombreUsuario == clave || x.Email == clave);
        var cod = u == null ? null : await db.CodigosRecuperacion
            .Where(c => c.UsuarioId == u.Id && !c.Usado && c.Expira > DateTime.UtcNow)
            .OrderByDescending(c => c.Id).FirstOrDefaultAsync();

        if (cod == null || cod.Intentos >= MaxIntentos)
        {
            ModelState.AddModelError("", "El código no es válido o ya venció. Solicite uno nuevo.");
            return View(vm);
        }
        if (cod.CodigoHash != Hash(vm.Codigo))
        {
            cod.Intentos++;
            await db.SaveChangesAsync();
            ModelState.AddModelError(nameof(vm.Codigo), "Código incorrecto.");
            return View(vm);
        }

        cod.Usado = true;
        u!.PasswordHash = hasher.HashPassword(u, vm.Password);
        u.IntentosFallidos = 0;
        u.BloqueadoHasta = null;
        Registrar(u.Id, clave, "RestablecerPassword", true);
        await db.SaveChangesAsync();
        TempData["Ok"] = "Contraseña actualizada. Ya puede iniciar sesión.";
        return RedirectToAction(nameof(Login));
    }

    // ---------- Recuperar usuario: envía el nombre de usuario al correo ----------
    [AllowAnonymous] public IActionResult RecuperarUsuario() => View(new RecuperarUsuarioVM());

    [AllowAnonymous, HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> RecuperarUsuario(RecuperarUsuarioVM vm)
    {
        if (!ModelState.IsValid) return View(vm);
        var u = await db.Usuarios.FirstOrDefaultAsync(x => x.Email == vm.Email.Trim());
        if (u != null)
        {
            Registrar(u.Id, vm.Email, "RecuperarUsuario", true);
            await db.SaveChangesAsync();
            if (!await correo.EnviarAsync(u.Email, "Recicrea · Su nombre de usuario",
                $"<p>Hola {u.NombreCompleto},</p><p>Su nombre de usuario es: <b>{u.NombreUsuario}</b></p>"))
            {
                ModelState.AddModelError("", "No se pudo enviar el correo en este momento. Intente más tarde.");
                return View(vm);
            }
        }
        TempData["Ok"] = "Si el correo está registrado, le enviamos su nombre de usuario.";
        return RedirectToAction(nameof(Login));
    }

    // ---------- Perfil propio (todos los roles) ----------
    public async Task<IActionResult> Perfil()
    {
        var u = await db.Usuarios.Include(x => x.Rol).SingleAsync(x => x.Id == UsuarioId());
        return View(new PerfilVM { NombreUsuario = u.NombreUsuario, Rol = u.Rol.Nombre, NombreCompleto = u.NombreCompleto, Email = u.Email });
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Perfil(PerfilVM vm)
    {
        var u = await db.Usuarios.Include(x => x.Rol).SingleAsync(x => x.Id == UsuarioId());
        vm.NombreUsuario = u.NombreUsuario; vm.Rol = u.Rol.Nombre;
        if (await db.Usuarios.AnyAsync(x => x.Email == vm.Email && x.Id != u.Id))
            ModelState.AddModelError(nameof(vm.Email), "Ese correo ya está registrado");
        if (!string.IsNullOrEmpty(vm.PasswordNueva) &&
            (vm.PasswordActual == null || hasher.VerifyHashedPassword(u, u.PasswordHash, vm.PasswordActual) == PasswordVerificationResult.Failed))
            ModelState.AddModelError(nameof(vm.PasswordActual), "La contraseña actual no es correcta");
        if (!ModelState.IsValid) return View(vm);

        u.NombreCompleto = vm.NombreCompleto.Trim();
        u.Email = vm.Email.Trim();
        if (!string.IsNullOrEmpty(vm.PasswordNueva)) u.PasswordHash = hasher.HashPassword(u, vm.PasswordNueva);
        await db.SaveChangesAsync();
        // Refresca el nombre en la cookie sin perder el "Recuérdame".
        var actual = await HttpContext.AuthenticateAsync(CookieAuthenticationDefaults.AuthenticationScheme);
        await IniciarSesion(u, actual.Properties?.IsPersistent == true);
        TempData["Ok"] = "Perfil actualizado.";
        return RedirectToAction(nameof(Perfil));
    }

    [AllowAnonymous] public IActionResult AccesoDenegado() => View();

    // ---------- Auxiliares ----------
    // recordar = cookie persistente 30 días; si no, la cookie muere al cerrar el navegador (máx. 8 h).
    async Task IniciarSesion(Usuario u, bool recordar)
    {
        var claims = new List<Claim>
        {
            new(ClaimTypes.NameIdentifier, u.Id.ToString()),
            new(ClaimTypes.Name, u.NombreUsuario),
            new(ClaimTypes.Role, u.Rol.Codigo),
            new("NombreCompleto", u.NombreCompleto),
            new("RolNombre", u.Rol.Nombre)
        };
        await HttpContext.SignInAsync(CookieAuthenticationDefaults.AuthenticationScheme,
            new ClaimsPrincipal(new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme)),
            new AuthenticationProperties
            {
                IsPersistent = recordar,
                ExpiresUtc = recordar ? DateTimeOffset.UtcNow.AddDays(30) : null
            });
    }

    int UsuarioId() => int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);

    void Registrar(int? usuarioId, string ingresado, string evento, bool ok) =>
        db.RegistrosAcceso.Add(new RegistroAcceso
        {
            UsuarioId = usuarioId, UsuarioIngresado = ingresado.Length > 120 ? ingresado[..120] : ingresado,
            Evento = evento, Exitoso = ok, Ip = HttpContext.Connection.RemoteIpAddress?.ToString()
        });

    static string Hash(string s) => Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes(s)));
}
