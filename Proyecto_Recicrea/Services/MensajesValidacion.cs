using System.ComponentModel.DataAnnotations;
using System.Text.RegularExpressions;
using Microsoft.AspNetCore.Mvc.ModelBinding.Metadata;

namespace Proyecto_Recicrea.Services;

// Mensajes de validación en español y etiquetas legibles ("CapacidadKg" → "Capacidad (kg)")
// para los campos que no tienen [Display] ni ErrorMessage propio.
public partial class MensajesValidacion : IValidationMetadataProvider, IDisplayMetadataProvider
{
    static readonly Dictionary<string, string> Tildes = new(StringComparer.OrdinalIgnoreCase)
    {
        ["Descripcion"] = "Descripción", ["Codigo"] = "Código", ["Numero"] = "Número", ["Simbolo"] = "Símbolo",
        ["Formula"] = "Fórmula", ["Ubicacion"] = "Ubicación", ["Telefono"] = "Teléfono", ["Direccion"] = "Dirección",
        ["Proporcion"] = "Proporción", ["Duracion"] = "Duración", ["Categoria"] = "Categoría", ["Periodo"] = "Período",
        ["Hipotesis"] = "Hipótesis", ["Observacion"] = "Observación", ["Emision"] = "Emisión", ["Fabricacion"] = "Fabricación",
        ["Caracterizacion"] = "Caracterización", ["Recepcion"] = "Recepción", ["Clasificacion"] = "Clasificación",
        ["Version"] = "Versión", ["Produccion"] = "Producción", ["Contaminacion"] = "Contaminación", ["Decision"] = "Decisión",
        ["Modulo"] = "Módulo", ["Linea"] = "Línea", ["Medicion"] = "Medición", ["Simulacion"] = "Simulación",
        ["Almacen"] = "Almacén", ["Analitico"] = "Analítico", ["Proposito"] = "Propósito", ["Evidencia"] = "Evidencia",
        ["Pct"] = "(%)", ["Kg"] = "(kg)", ["Url"] = "URL",
    };

    public void CreateValidationMetadata(ValidationMetadataProviderContext c)
    {
        foreach (var a in c.ValidationMetadata.ValidatorMetadata.OfType<ValidationAttribute>())
            if (a.ErrorMessage == null && a.ErrorMessageResourceName == null)
                a.ErrorMessage = a switch
                {
                    RequiredAttribute => "Obligatorio",
                    StringLengthAttribute s when s.MinimumLength > 0 => "Debe tener entre {2} y {1} caracteres",
                    StringLengthAttribute => "Máximo {1} caracteres",
                    RangeAttribute => "Debe estar entre {1} y {2}",
                    EmailAddressAttribute => "Correo no válido",
                    PhoneAttribute => "Teléfono no válido",
                    _ => null
                };
    }

    public void CreateDisplayMetadata(DisplayMetadataProviderContext c)
    {
        if (c.Key.MetadataKind != ModelMetadataKind.Property || c.DisplayMetadata.DisplayName != null) return;
        var texto = Etiqueta(c.Key.Name!);
        c.DisplayMetadata.DisplayName = () => texto;
    }

    // "ValorMinKg" → "Valor min (kg)"; "ProveedorId" → "Proveedor".
    public static string Etiqueta(string nombre)
    {
        if (nombre != "Id" && nombre.EndsWith("Id")) nombre = nombre[..^2];
        var palabras = Palabras().Matches(nombre).Select(m => Tildes.GetValueOrDefault(m.Value, m.Value)).ToList();
        var s = string.Join(' ', palabras.Select((p, i) => i == 0 ? p : p.ToLowerInvariant()));
        return s.Replace("(Kg)", "(kg)");
    }

    [GeneratedRegex("[A-Z][a-z0-9]*|[a-z0-9]+")] private static partial Regex Palabras();
}
