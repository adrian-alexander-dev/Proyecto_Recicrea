using Microsoft.AspNetCore.Authorization;
using System.Security.Claims;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using Proyecto_Recicrea.Data;
using Proyecto_Recicrea.Models;

namespace Proyecto_Recicrea.Controllers;

// Panel de inicio después del login.
[Authorize]
public class PanelController(RecicreaContext db) : Controller
{
    public async Task<IActionResult> Index()
    {
        ViewBag.Proveedores = await db.Proveedores.CountAsync(p => p.Activo);
        ViewBag.Materias = await db.MateriasPrimas.CountAsync(m => m.Activo);
        ViewBag.Reglas = await db.ReglasClasificacion.CountAsync(r => r.Activo);
        ViewBag.Productos = User.IsInRole(Roles.CLI)
            ? await db.Productos.CountAsync(p => p.Estado == EstadoProducto.Habilitado)
            : await db.Productos.CountAsync();
        return View();
    }
}

// Base de los CRUD: borrado que avisa si el registro está en uso.
public abstract class CrudController(RecicreaContext db) : Controller
{
    protected readonly RecicreaContext Db = db;

    protected async Task<IActionResult> VistaForm<T>(int? id) where T : class, new()
    {
        if (id == null) return View("Form", new T());
        var e = await Db.Set<T>().FindAsync(id);
        return e == null ? NotFound() : View("Form", e);
    }

    // Guarda (alta o edición) y vuelve al listado; si hay errores o un dato repetido, regresa al formulario.
    protected async Task<IActionResult> Guardar<T>(T e, int id, string ok, Func<Task>? listas = null) where T : class
    {
        if (ModelState.IsValid)
        {
            if (id == 0) Db.Add(e); else Db.Update(e);
            try { await Db.SaveChangesAsync(); TempData["Ok"] = ok; return RedirectToAction("Index"); }
            catch (DbUpdateException) { Db.ChangeTracker.Clear(); ModelState.AddModelError("", "No se pudo guardar: ya existe un registro con esos datos."); }
        }
        if (listas != null) await listas();
        return View("Form", e);
    }

    // ¿El usuario tiene alguno de estos roles? ("ING,GES")
    protected bool Puede(string roles) => roles.Split(',').Any(User.IsInRole);

    protected int MiId() => int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);

    protected async Task<IActionResult> Borrar<T>(int id) where T : class
    {
        var e = await Db.Set<T>().FindAsync(id);
        if (e == null) return NotFound();
        Db.Remove(e);
        try { await Db.SaveChangesAsync(); TempData["Ok"] = "Registro eliminado."; }
        catch (DbUpdateException) { TempData["Error"] = "No se puede eliminar porque está en uso. Desactívelo en su lugar."; }
        return RedirectToAction("Index");
    }
}

// Módulo 02 · Proveedores — REC/ADM: CRUD.
[Authorize(Roles = $"{Roles.REC},{Roles.ADM}")]
public class ProveedoresController(RecicreaContext db) : CrudController(db)
{
    public async Task<IActionResult> Index(string? q) => View(await Db.Proveedores.Include(p => p.Organizacion)
        .Where(p => q == null || p.Nombre.Contains(q) || p.Identificacion.Contains(q) || (p.Ciudad != null && p.Ciudad.Contains(q)))
        .OrderBy(p => p.Nombre).ToListAsync());

    public async Task<IActionResult> Form(int? id)
    {
        await Listas();
        return await VistaForm<Proveedor>(id);
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Form(Proveedor p)
    {
        if (await Db.Proveedores.AnyAsync(x => x.Identificacion == p.Identificacion && x.Id != p.Id))
            ModelState.AddModelError(nameof(p.Identificacion), "Ya existe un proveedor con esa identificación");
        if (!ModelState.IsValid) { await Listas(); return View(p); }
        if (p.Id == 0) Db.Add(p);
        else { Db.Update(p); Db.Entry(p).Property(x => x.FechaRegistro).IsModified = false; }
        await Db.SaveChangesAsync();
        TempData["Ok"] = "Proveedor guardado.";
        return RedirectToAction(nameof(Index));
    }

    [HttpPost, ValidateAntiForgeryToken] public Task<IActionResult> Eliminar(int id) => Borrar<Proveedor>(id);

    async Task Listas() => ViewBag.Organizaciones = new SelectList(await Db.Organizaciones.Where(o => o.Activo).OrderBy(o => o.Nombre).ToListAsync(), "Id", "Nombre");
}

// Módulo 03 · Catálogo de materias primas — ADM: CRUD; ING/GES/REC: consultar.
[Authorize(Roles = $"{Roles.ADM},{Roles.ING},{Roles.GES},{Roles.REC}")]
public class MateriasPrimasController(RecicreaContext db) : CrudController(db)
{
    public async Task<IActionResult> Index(LineaMaterial? linea) => View(await Db.MateriasPrimas
        .Where(m => linea == null || m.Linea == linea).OrderBy(m => m.Linea).ThenBy(m => m.Codigo).ToListAsync());

    [Authorize(Roles = Roles.ADM)]
    public async Task<IActionResult> Form(int? id) =>
        await VistaForm<MateriaPrima>(id);

    [Authorize(Roles = Roles.ADM), HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Form(MateriaPrima m)
    {
        m.Codigo = m.Codigo.Trim().ToUpperInvariant();
        if (await Db.MateriasPrimas.AnyAsync(x => x.Codigo == m.Codigo && x.Id != m.Id))
            ModelState.AddModelError(nameof(m.Codigo), "Ese código ya existe");
        if (!ModelState.IsValid) return View(m);
        if (m.Id == 0) Db.Add(m); else Db.Update(m);
        await Db.SaveChangesAsync();
        TempData["Ok"] = "Materia prima guardada.";
        return RedirectToAction(nameof(Index));
    }

    [Authorize(Roles = Roles.ADM), HttpPost, ValidateAntiForgeryToken] public Task<IActionResult> Eliminar(int id) => Borrar<MateriaPrima>(id);
}

// Módulo 03 · Reglas de clasificación — ING/GES: CRUD; REC/ADM: consultar.
[Authorize(Roles = $"{Roles.ADM},{Roles.ING},{Roles.GES},{Roles.REC}")]
public class ClasificacionController(RecicreaContext db) : CrudController(db)
{
    public async Task<IActionResult> Index(int? materiaPrimaId)
    {
        ViewBag.Materias = new SelectList(await Db.MateriasPrimas.OrderBy(m => m.Codigo).ToListAsync(), "Id", "Codigo", materiaPrimaId);
        return View(await Db.ReglasClasificacion.Include(r => r.MateriaPrima)
            .Where(r => materiaPrimaId == null || r.MateriaPrimaId == materiaPrimaId)
            .OrderBy(r => r.MateriaPrima.Codigo).ThenBy(r => r.Grado).ToListAsync());
    }

    [Authorize(Roles = $"{Roles.ING},{Roles.GES}")]
    public async Task<IActionResult> Form(int? id)
    {
        await Listas();
        return await VistaForm<ReglaClasificacion>(id);
    }

    [Authorize(Roles = $"{Roles.ING},{Roles.GES}"), HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Form(ReglaClasificacion r)
    {
        if (!ModelState.IsValid) { await Listas(); return View(r); }
        if (r.Id == 0) Db.Add(r); else Db.Update(r);
        await Db.SaveChangesAsync();
        TempData["Ok"] = "Regla guardada.";
        return RedirectToAction(nameof(Index));
    }

    [Authorize(Roles = $"{Roles.ING},{Roles.GES}"), HttpPost, ValidateAntiForgeryToken] public Task<IActionResult> Eliminar(int id) => Borrar<ReglaClasificacion>(id);

    async Task Listas() => ViewBag.Materias = new SelectList(await Db.MateriasPrimas.Where(m => m.Activo).OrderBy(m => m.Codigo).ToListAsync(), "Id", "Codigo");
}

// Módulo 05 · Productos — ING: CRUD; GES: validar; ADM: habilitar; CLI: solo habilitados.
[Authorize(Roles = $"{Roles.ING},{Roles.GES},{Roles.ADM},{Roles.CLI}")]
public class ProductosController(RecicreaContext db) : CrudController(db)
{
    public async Task<IActionResult> Index(LineaMaterial? linea)
    {
        var soloHabilitados = User.IsInRole(Roles.CLI);
        return View(await Db.Productos.Include(p => p.CategoriaProducto)
            .Where(p => (!soloHabilitados || p.Estado == EstadoProducto.Habilitado) && (linea == null || p.Linea == linea))
            .OrderBy(p => p.Linea).ThenBy(p => p.Nombre).ToListAsync());
    }

    [Authorize(Roles = Roles.ING)]
    public async Task<IActionResult> Form(int? id)
    {
        await Listas();
        return await VistaForm<Producto>(id);
    }

    [Authorize(Roles = Roles.ING), HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Form(Producto p)
    {
        if (!await Db.CategoriasProducto.AnyAsync(c => c.Id == p.CategoriaProductoId))
            ModelState.AddModelError(nameof(p.CategoriaProductoId), "Seleccione una categoría válida");
        if (!ModelState.IsValid) { await Listas(); return View(p); }
        if (p.Id == 0) { p.Estado = EstadoProducto.Borrador; Db.Add(p); }
        else
        {
            var actual = await Db.Productos.AsNoTracking().FirstOrDefaultAsync(x => x.Id == p.Id);
            if (actual == null) return NotFound();
            // Editar un producto ya validado lo devuelve a borrador para que GES lo revise otra vez.
            p.Estado = actual.Estado == EstadoProducto.Inactivo ? EstadoProducto.Inactivo : EstadoProducto.Borrador;
            p.FechaCreacion = actual.FechaCreacion;
            Db.Update(p);
        }
        await Db.SaveChangesAsync();
        TempData["Ok"] = "Producto guardado.";
        return RedirectToAction(nameof(Index));
    }

    [Authorize(Roles = Roles.ING), HttpPost, ValidateAntiForgeryToken] public Task<IActionResult> Eliminar(int id) => Borrar<Producto>(id);

    // Flujo de aprobación: Borrador → Validado (GES) → Habilitado (ADM); ADM puede inactivar.
    [Authorize(Roles = Roles.GES), HttpPost, ValidateAntiForgeryToken]
    public Task<IActionResult> Validar(int id) => CambiarEstado(id, EstadoProducto.Borrador, EstadoProducto.Validado);

    [Authorize(Roles = Roles.ADM), HttpPost, ValidateAntiForgeryToken]
    public Task<IActionResult> Habilitar(int id) => CambiarEstado(id, EstadoProducto.Validado, EstadoProducto.Habilitado);

    [Authorize(Roles = Roles.ADM), HttpPost, ValidateAntiForgeryToken]
    public Task<IActionResult> Inactivar(int id) => CambiarEstado(id, null, EstadoProducto.Inactivo);

    // Reactivar no salta la revisión: vuelve a Borrador y pasa otra vez por GES y ADM.
    [Authorize(Roles = Roles.ADM), HttpPost, ValidateAntiForgeryToken]
    public Task<IActionResult> Reactivar(int id) => CambiarEstado(id, EstadoProducto.Inactivo, EstadoProducto.Borrador);

    async Task<IActionResult> CambiarEstado(int id, EstadoProducto? desde, EstadoProducto hacia)
    {
        var p = await Db.Productos.FindAsync(id);
        if (p == null) return NotFound();
        if (desde != null && p.Estado != desde) TempData["Error"] = $"El producto debe estar en estado {desde} para pasar a {hacia}.";
        else { p.Estado = hacia; await Db.SaveChangesAsync(); TempData["Ok"] = $"Producto en estado {hacia.Texto()}."; }
        return RedirectToAction(nameof(Index));
    }

    async Task Listas() => ViewBag.Categorias = new SelectList(await Db.CategoriasProducto.OrderBy(c => c.Nombre).ToListAsync(), "Id", "Nombre");
}

// Módulo 01 · Organizaciones — ADM: CRUD.
[Authorize(Roles = Roles.ADM)]
public class OrganizacionesController(RecicreaContext db) : CrudController(db)
{
    public async Task<IActionResult> Index() => View(await Db.Organizaciones.OrderBy(o => o.Nombre).ToListAsync());

    public async Task<IActionResult> Form(int? id) =>
        await VistaForm<Organizacion>(id);

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Form(Organizacion o)
    {
        if (!ModelState.IsValid) return View(o);
        if (o.Id == 0) Db.Add(o); else Db.Update(o);
        await Db.SaveChangesAsync();
        TempData["Ok"] = "Organización guardada.";
        return RedirectToAction(nameof(Index));
    }

    [HttpPost, ValidateAntiForgeryToken] public Task<IActionResult> Eliminar(int id) => Borrar<Organizacion>(id);
}
