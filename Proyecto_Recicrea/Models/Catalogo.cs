using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;

namespace Proyecto_Recicrea.Models;

public enum LineaMaterial
{
    [Display(Name = "Plástico")] Plastico,
    [Display(Name = "Caucho")] Caucho,
    [Display(Name = "Orgánico")] Organico
}

public class Proveedor
{
    public int Id { get; set; }

    [Required(ErrorMessage = "El nombre es obligatorio"), StringLength(150)]
    public string Nombre { get; set; } = "";

    [Required(ErrorMessage = "La identificación es obligatoria"), StringLength(13, MinimumLength = 10, ErrorMessage = "Cédula (10) o RUC (13) dígitos")]
    [RegularExpression(@"^\d+$", ErrorMessage = "Solo números")]
    [Display(Name = "Cédula / RUC")]
    public string Identificacion { get; set; } = "";

    [Required(ErrorMessage = "Seleccione el tipo"), StringLength(40)]
    public string Tipo { get; set; } = "Reciclador";

    [StringLength(120), Display(Name = "Persona de contacto")]
    public string? Contacto { get; set; }

    [Phone(ErrorMessage = "Teléfono no válido"), StringLength(20), Display(Name = "Teléfono")]
    public string? Telefono { get; set; }

    [EmailAddress(ErrorMessage = "Correo no válido"), StringLength(120)]
    public string? Email { get; set; }

    [StringLength(80)] public string? Ciudad { get; set; }
    [StringLength(250), Display(Name = "Dirección")] public string? Direccion { get; set; }

    [Display(Name = "Organización")] public int? OrganizacionId { get; set; }
    [ValidateNever] public Organizacion? Organizacion { get; set; }

    public bool Activo { get; set; } = true;
    public DateTime FechaRegistro { get; set; } = DateTime.UtcNow;
}

// Catálogo de tipos de material (PET, HDPE, caucho NFU, residuo verde...).
public class MateriaPrima
{
    public int Id { get; set; }

    [Required(ErrorMessage = "El código es obligatorio"), StringLength(15), Display(Name = "Código")]
    public string Codigo { get; set; } = "";

    [Required(ErrorMessage = "El nombre es obligatorio"), StringLength(100)]
    public string Nombre { get; set; } = "";

    [Display(Name = "Línea")] public LineaMaterial Linea { get; set; }

    [StringLength(300), Display(Name = "Descripción")] public string? Descripcion { get; set; }

    [Range(0, 100, ErrorMessage = "Entre 0 y 100"), Display(Name = "Pureza mínima (%)")]
    public decimal PurezaMinima { get; set; }

    [Range(0, 100, ErrorMessage = "Entre 0 y 100"), Display(Name = "Contaminación máxima (%)")]
    public decimal ContaminacionMaxima { get; set; }

    public bool Activo { get; set; } = true;
}

public enum DecisionClasificacion
{
    [Display(Name = "Aceptar")] Aceptar,
    [Display(Name = "Aceptar con limpieza")] Condicional,
    [Display(Name = "Rechazar")] Rechazar
}

// Regla: según pureza/contaminación del lote se asigna un grado, una decisión y una ruta de proceso.
public class ReglaClasificacion
{
    public int Id { get; set; }

    [Display(Name = "Materia prima"), Range(1, int.MaxValue, ErrorMessage = "Seleccione la materia prima")]
    public int MateriaPrimaId { get; set; }
    [ValidateNever] public MateriaPrima MateriaPrima { get; set; } = null!;

    [Required(ErrorMessage = "El grado es obligatorio"), StringLength(10)]
    public string Grado { get; set; } = "A";

    [Range(0, 100, ErrorMessage = "Entre 0 y 100"), Display(Name = "Pureza desde (%)")]
    public decimal PurezaDesde { get; set; }

    [Range(0, 100, ErrorMessage = "Entre 0 y 100"), Display(Name = "Contaminación hasta (%)")]
    public decimal ContaminacionHasta { get; set; }

    [Display(Name = "Decisión")] public DecisionClasificacion Decision { get; set; }

    [StringLength(200), Display(Name = "Ruta de proceso")] public string? RutaProceso { get; set; }

    public bool Activo { get; set; } = true;
}

public enum EstadoProducto
{
    [Display(Name = "Borrador")] Borrador,
    [Display(Name = "Validado (GES)")] Validado,
    [Display(Name = "Habilitado (ADM)")] Habilitado,
    [Display(Name = "Inactivo")] Inactivo
}

public class Producto
{
    public int Id { get; set; }

    [Required(ErrorMessage = "El nombre es obligatorio"), StringLength(120)]
    public string Nombre { get; set; } = "";

    [Display(Name = "Material")] public LineaMaterial Linea { get; set; }

    [Display(Name = "Categoría"), Range(1, int.MaxValue, ErrorMessage = "Seleccione la categoría")]
    public int CategoriaProductoId { get; set; }
    [ValidateNever] public CategoriaProducto CategoriaProducto { get; set; } = null!;

    [Required(ErrorMessage = "La unidad es obligatoria"), StringLength(20)]
    public string Unidad { get; set; } = "unidad";

    [Range(0.001, 100000, ErrorMessage = "Debe ser mayor que 0"), Display(Name = "Peso unitario (kg)")]
    public decimal PesoUnitarioKg { get; set; }

    [StringLength(500), Display(Name = "Descripción")] public string? Descripcion { get; set; }

    public EstadoProducto Estado { get; set; } = EstadoProducto.Borrador;
    public DateTime FechaCreacion { get; set; } = DateTime.UtcNow;
}
