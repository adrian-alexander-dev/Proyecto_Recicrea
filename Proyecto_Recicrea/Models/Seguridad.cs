using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;

namespace Proyecto_Recicrea.Models;

// Códigos de rol definidos en el enunciado.
public static class Roles
{
    public const string ADM = "ADM", REC = "REC", ING = "ING", GES = "GES", CLI = "CLI";
}

public class Rol
{
    public int Id { get; set; }
    [Required, StringLength(3)] public string Codigo { get; set; } = "";
    [Required, StringLength(60)] public string Nombre { get; set; } = "";
    [StringLength(250)] public string? Descripcion { get; set; }
}

public class Organizacion
{
    public int Id { get; set; }

    [Required(ErrorMessage = "El nombre es obligatorio"), StringLength(150)]
    public string Nombre { get; set; } = "";

    [Display(Name = "RUC / Identificación"), StringLength(13)]
    public string? Ruc { get; set; }

    [Required(ErrorMessage = "Seleccione el tipo"), StringLength(40)]
    public string Tipo { get; set; } = "Cooperativa";

    [Phone(ErrorMessage = "Teléfono no válido"), StringLength(20), Display(Name = "Teléfono")]
    public string? Telefono { get; set; }

    [EmailAddress(ErrorMessage = "Correo no válido"), StringLength(120)]
    public string? Email { get; set; }

    [StringLength(250), Display(Name = "Dirección")]
    public string? Direccion { get; set; }

    public bool Activo { get; set; } = true;
}

public enum EstadoCuenta { Activo, Bloqueado, Inactivo }

public class Usuario
{
    public int Id { get; set; }
    [Required, StringLength(40)] public string NombreUsuario { get; set; } = "";
    [Required, StringLength(120)] public string NombreCompleto { get; set; } = "";
    [Required, EmailAddress, StringLength(120)] public string Email { get; set; } = "";
    [Required] public string PasswordHash { get; set; } = "";

    public int RolId { get; set; }
    [ValidateNever] public Rol Rol { get; set; } = null!;
    public int? OrganizacionId { get; set; }
    [ValidateNever] public Organizacion? Organizacion { get; set; }

    public EstadoCuenta Estado { get; set; } = EstadoCuenta.Activo;
    public int IntentosFallidos { get; set; }
    public DateTime? BloqueadoHasta { get; set; }
    public DateTime FechaCreacion { get; set; } = DateTime.UtcNow;
    public DateTime? UltimoAcceso { get; set; }
}

// Código de 6 dígitos enviado por correo para restablecer la contraseña.
public class CodigoRecuperacion
{
    public int Id { get; set; }
    public int UsuarioId { get; set; }
    public Usuario Usuario { get; set; } = null!;
    [Required] public string CodigoHash { get; set; } = "";
    public DateTime Expira { get; set; }
    public bool Usado { get; set; }
    public int Intentos { get; set; }
}

// Trazabilidad de cada intento de acceso.
public class RegistroAcceso
{
    public int Id { get; set; }
    public int? UsuarioId { get; set; }
    [StringLength(120)] public string UsuarioIngresado { get; set; } = "";
    public DateTime Fecha { get; set; } = DateTime.UtcNow;
    [StringLength(40)] public string Evento { get; set; } = "";
    public bool Exitoso { get; set; }
    [StringLength(45)] public string? Ip { get; set; }
}
