using System.ComponentModel.DataAnnotations;
using System.Reflection;

namespace Proyecto_Recicrea.Models;

public static class Extensiones
{
    // Texto de [Display(Name)] de un enum, para mostrarlo en tablas.
    public static string Texto(this Enum e) =>
        e.GetType().GetField(e.ToString())?.GetCustomAttribute<DisplayAttribute>()?.Name ?? e.ToString();
}
