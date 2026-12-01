using System.ComponentModel.DataAnnotations;

namespace Proyecto_Recicrea.Models;

public static class ReglasPassword
{
    public const string Patron = @"^(?=.*[A-Za-z])(?=.*\d).{8,64}$";
    public const string Mensaje = "Mínimo 8 caracteres, con letras y números";
}

public class LoginVM
{
    [Required(ErrorMessage = "Ingrese su usuario"), Display(Name = "Nombre de usuario")]
    public string NombreUsuario { get; set; } = "";
    [Required(ErrorMessage = "Ingrese su contraseña"), DataType(DataType.Password), Display(Name = "Contraseña")]
    public string Password { get; set; } = "";
    [Display(Name = "Recuérdame")] public bool Recordarme { get; set; }
    public string? ReturnUrl { get; set; }
}

public class RegistroVM
{
    [Required(ErrorMessage = "Obligatorio"), StringLength(120), Display(Name = "Nombre completo")]
    public string NombreCompleto { get; set; } = "";
    [Required(ErrorMessage = "Obligatorio"), StringLength(40, MinimumLength = 4, ErrorMessage = "Entre 4 y 40 caracteres")]
    [RegularExpression(@"^[a-zA-Z0-9._]+$", ErrorMessage = "Solo letras, números, punto y guion bajo")]
    [Display(Name = "Nombre de usuario")]
    public string NombreUsuario { get; set; } = "";
    [Required(ErrorMessage = "Obligatorio"), EmailAddress(ErrorMessage = "Correo no válido"), Display(Name = "Correo")]
    public string Email { get; set; } = "";
    [Required(ErrorMessage = "Obligatorio"), RegularExpression(ReglasPassword.Patron, ErrorMessage = ReglasPassword.Mensaje)]
    [DataType(DataType.Password), Display(Name = "Contraseña")]
    public string Password { get; set; } = "";
    [Compare(nameof(Password), ErrorMessage = "Las contraseñas no coinciden"), DataType(DataType.Password), Display(Name = "Confirmar contraseña")]
    public string Confirmar { get; set; } = "";
}

public class OlvideVM
{
    [Required(ErrorMessage = "Ingrese su usuario o correo"), Display(Name = "Usuario o correo")]
    public string UsuarioOEmail { get; set; } = "";
}

public class RestablecerVM
{
    [Required] public string UsuarioOEmail { get; set; } = "";
    [Required(ErrorMessage = "Ingrese el código"), RegularExpression(@"^\d{6}$", ErrorMessage = "El código tiene 6 dígitos"), Display(Name = "Código recibido")]
    public string Codigo { get; set; } = "";
    [Required(ErrorMessage = "Obligatorio"), RegularExpression(ReglasPassword.Patron, ErrorMessage = ReglasPassword.Mensaje)]
    [DataType(DataType.Password), Display(Name = "Nueva contraseña")]
    public string Password { get; set; } = "";
    [Compare(nameof(Password), ErrorMessage = "Las contraseñas no coinciden"), DataType(DataType.Password), Display(Name = "Confirmar contraseña")]
    public string Confirmar { get; set; } = "";
}

public class RecuperarUsuarioVM
{
    [Required(ErrorMessage = "Ingrese su correo"), EmailAddress(ErrorMessage = "Correo no válido"), Display(Name = "Correo registrado")]
    public string Email { get; set; } = "";
}

public class PerfilVM
{
    [Display(Name = "Nombre de usuario")] public string NombreUsuario { get; set; } = "";
    [Display(Name = "Rol")] public string Rol { get; set; } = "";
    [Required(ErrorMessage = "Obligatorio"), StringLength(120), Display(Name = "Nombre completo")]
    public string NombreCompleto { get; set; } = "";
    [Required(ErrorMessage = "Obligatorio"), EmailAddress(ErrorMessage = "Correo no válido"), Display(Name = "Correo")]
    public string Email { get; set; } = "";
    [DataType(DataType.Password), Display(Name = "Contraseña actual")]
    public string? PasswordActual { get; set; }
    [RegularExpression(ReglasPassword.Patron, ErrorMessage = ReglasPassword.Mensaje), DataType(DataType.Password), Display(Name = "Nueva contraseña (opcional)")]
    public string? PasswordNueva { get; set; }
}

// Formulario de administración de usuarios (ADM).
public class UsuarioFormVM
{
    public int Id { get; set; }
    [Required(ErrorMessage = "Obligatorio"), StringLength(40, MinimumLength = 4, ErrorMessage = "Entre 4 y 40 caracteres")]
    [RegularExpression(@"^[a-zA-Z0-9._]+$", ErrorMessage = "Solo letras, números, punto y guion bajo")]
    [Display(Name = "Nombre de usuario")]
    public string NombreUsuario { get; set; } = "";
    [Required(ErrorMessage = "Obligatorio"), StringLength(120), Display(Name = "Nombre completo")]
    public string NombreCompleto { get; set; } = "";
    [Required(ErrorMessage = "Obligatorio"), EmailAddress(ErrorMessage = "Correo no válido"), Display(Name = "Correo")]
    public string Email { get; set; } = "";
    [Display(Name = "Rol"), Range(1, int.MaxValue, ErrorMessage = "Seleccione un rol")]
    public int RolId { get; set; }
    [Display(Name = "Organización")] public int? OrganizacionId { get; set; }
    [Display(Name = "Estado")] public EstadoCuenta Estado { get; set; } = EstadoCuenta.Activo;
    [RegularExpression(ReglasPassword.Patron, ErrorMessage = ReglasPassword.Mensaje), DataType(DataType.Password)]
    [Display(Name = "Contraseña (vacía = no cambiar)")]
    public string? Password { get; set; }
}
