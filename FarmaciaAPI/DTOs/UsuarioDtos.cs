using System.ComponentModel.DataAnnotations;

namespace FarmaciaAPI.DTOs;

public sealed record UsuarioDto(
    int IdUsuario,
    int IdRol,
    string NombreRol,
    string Nombre,
    string? NombreUsuario,
    string Correo,
    bool Activo,
    DateTime FechaRegistro);

public sealed class CrearUsuarioDto
{
    [Range(1, int.MaxValue, ErrorMessage = "Debes seleccionar un rol.")]
    public int IdRol { get; set; }

    [Required(ErrorMessage = "El nombre es obligatorio.")]
    [StringLength(100, ErrorMessage = "El nombre no puede superar los 100 caracteres.")]
    public string Nombre { get; set; } = string.Empty;

    [Required(ErrorMessage = "El nombre de usuario es obligatorio.")]
    [StringLength(200, ErrorMessage = "El nombre de usuario no puede superar los 200 caracteres.")]
    public string NombreUsuario { get; set; } = string.Empty;

    [Required(ErrorMessage = "El correo es obligatorio.")]
    [StringLength(150, ErrorMessage = "El correo no puede superar los 150 caracteres.")]
    public string Correo { get; set; } = string.Empty;

    [Required(ErrorMessage = "La contraseña es obligatoria.")]
    [StringLength(255, ErrorMessage = "La contraseña no puede superar los 255 caracteres.")]
    public string Password { get; set; } = string.Empty;

    public bool Activo { get; set; } = true;
}

// Actualización de un usuario desde el módulo de administración; no cambia la contraseña.
public sealed class ActualizarUsuarioDto
{
    [Range(1, int.MaxValue, ErrorMessage = "Debes seleccionar un rol.")]
    public int IdRol { get; set; }

    [Required(ErrorMessage = "El nombre es obligatorio.")]
    [StringLength(100, ErrorMessage = "El nombre no puede superar los 100 caracteres.")]
    public string Nombre { get; set; } = string.Empty;

    [Required(ErrorMessage = "El nombre de usuario es obligatorio.")]
    [StringLength(200, ErrorMessage = "El nombre de usuario no puede superar los 200 caracteres.")]
    public string NombreUsuario { get; set; } = string.Empty;

    [Required(ErrorMessage = "El correo es obligatorio.")]
    [StringLength(150, ErrorMessage = "El correo no puede superar los 150 caracteres.")]
    public string Correo { get; set; } = string.Empty;

    public bool Activo { get; set; } = true;
}
