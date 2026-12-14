using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using Proyecto_Recicrea.Data;
using Proyecto_Recicrea.Models;

namespace Proyecto_Recicrea.Controllers;

// Módulo 05 · Categorías de producto — ING: CRUD; GES/ADM: consultar.
[Authorize(Roles = $"{Roles.ING},{Roles.GES},{Roles.ADM}")]
public class CategoriasController(RecicreaContext db) : CrudController(db)
{
    public async Task<IActionResult> Index()
    {
        ViewBag.Editar = Puede(Roles.ING);
        ViewBag.Uso = await Db.Productos.GroupBy(p => p.CategoriaProductoId).ToDictionaryAsync(g => g.Key, g => g.Count());
        return View(await Db.CategoriasProducto.OrderBy(c => c.Nombre).ToListAsync());
    }

    [Authorize(Roles = Roles.ING)] public Task<IActionResult> Form(int? id) => VistaForm<CategoriaProducto>(id);

    [Authorize(Roles = Roles.ING), HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Form(CategoriaProducto c)
    {
        c.Nombre = c.Nombre?.Trim() ?? "";
        if (await Db.CategoriasProducto.AnyAsync(x => x.Nombre == c.Nombre && x.Id != c.Id)) ModelState.AddModelError(nameof(c.Nombre), "Esa categoría ya existe");
        return await Guardar(c, c.Id, "Categoría guardada.");
    }

    [Authorize(Roles = Roles.ING), HttpPost, ValidateAntiForgeryToken] public Task<IActionResult> Eliminar(int id) => Borrar<CategoriaProducto>(id);
}
