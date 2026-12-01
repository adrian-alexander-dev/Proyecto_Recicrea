using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using Proyecto_Recicrea.Data;
using Proyecto_Recicrea.Models;

namespace Proyecto_Recicrea.Controllers;

// Módulo 01 · Usuarios y permisos — solo ADM.
[Authorize(Roles = Roles.ADM)]
public class UsuariosController(RecicreaContext db) : Controller
{
    public async Task<IActionResult> Index(string? q) => View(await db.Usuarios.Include(u => u.Rol).Include(u => u.Organizacion)
        .Where(u => q == null || u.NombreUsuario.Contains(q) || u.NombreCompleto.Contains(q) || u.Email.Contains(q))
        .OrderBy(u => u.NombreUsuario).ToListAsync());

    public async Task<IActionResult> Form(int? id)
    {
        var vm = new UsuarioFormVM();
        if (id != null)
        {
            var u = await db.Usuarios.FindAsync(id);
            if (u == null) return NotFound();
            vm = new UsuarioFormVM { Id = u.Id, NombreUsuario = u.NombreUsuario, NombreCompleto = u.NombreCompleto, Email = u.Email, RolId = u.RolId, OrganizacionId = u.OrganizacionId, Estado = u.Estado };
        }
        await Listas();
        return View(vm);
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Form(UsuarioFormVM vm)
    {
        if (vm.Id == 0 && string.IsNullOrEmpty(vm.Password)) ModelState.AddModelError(nameof(vm.Password), "La contraseña es obligatoria para un usuario nuevo");
        if (await db.Usuarios.AnyAsync(x => x.NombreUsuario == vm.NombreUsuario && x.Id != vm.Id)) ModelState.AddModelError(nameof(vm.NombreUsuario), "Ese nombre de usuario ya existe");
        if (await db.Usuarios.AnyAsync(x => x.Email == vm.Email && x.Id != vm.Id)) ModelState.AddModelError(nameof(vm.Email), "Ese correo ya está registrado");
        if (vm.Id == MiId() && (vm.Estado != EstadoCuenta.Activo || vm.RolId != await RolAdmId()))
            ModelState.AddModelError("", "No puede quitarse el rol ADM ni desactivar su propia cuenta.");
        if (!ModelState.IsValid) { await Listas(); return View(vm); }

        var u = vm.Id == 0 ? new Usuario() : await db.Usuarios.FindAsync(vm.Id);
        if (u == null) return NotFound();
        u.NombreUsuario = vm.NombreUsuario.Trim();
        u.NombreCompleto = vm.NombreCompleto.Trim();
        u.Email = vm.Email.Trim();
        u.RolId = vm.RolId;
        u.OrganizacionId = vm.OrganizacionId;
        if (u.Estado != vm.Estado && vm.Estado == EstadoCuenta.Activo) { u.IntentosFallidos = 0; u.BloqueadoHasta = null; }
        u.Estado = vm.Estado;
        if (!string.IsNullOrEmpty(vm.Password)) u.PasswordHash = new PasswordHasher<Usuario>().HashPassword(u, vm.Password);
        if (u.Id == 0) db.Usuarios.Add(u);
        await db.SaveChangesAsync();
        TempData["Ok"] = "Usuario guardado.";
        return RedirectToAction(nameof(Index));
    }

    // Los usuarios no se borran (trazabilidad): se inactivan.
    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> CambiarEstado(int id, EstadoCuenta estado)
    {
        if (id == MiId()) { TempData["Error"] = "No puede cambiar el estado de su propia cuenta."; return RedirectToAction(nameof(Index)); }
        var u = await db.Usuarios.FindAsync(id);
        if (u == null) return NotFound();
        u.Estado = estado;
        if (estado == EstadoCuenta.Activo) { u.IntentosFallidos = 0; u.BloqueadoHasta = null; }
        await db.SaveChangesAsync();
        TempData["Ok"] = $"Cuenta {u.NombreUsuario}: {estado}.";
        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> Accesos() =>
        View(await db.RegistrosAcceso.OrderByDescending(r => r.Id).Take(200).ToListAsync());

    public async Task<IActionResult> RolesYPermisos() => View(await db.Roles.OrderBy(r => r.Id).ToListAsync());

    async Task Listas()
    {
        ViewBag.Roles = new SelectList(await db.Roles.OrderBy(r => r.Id).ToListAsync(), "Id", "Nombre");
        ViewBag.Organizaciones = new SelectList(await db.Organizaciones.Where(o => o.Activo).OrderBy(o => o.Nombre).ToListAsync(), "Id", "Nombre");
    }

    int MiId() => int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
    async Task<int> RolAdmId() => (await db.Roles.SingleAsync(r => r.Codigo == Roles.ADM)).Id;
}
