using System.ComponentModel.DataAnnotations;

namespace FarmaciaAPI.DTOs;

// Datos del perfil propio; no incluye la contraseña.
public sealed record CuentaDto(
    int IdUsuario,
    int IdRol,
    string NombreRol,
    string Nombre,
    string? NombreUsuario,
    string Correo,
    bool Activo,
    DateTime FechaRegistro);

public sealed class ActualizarCuentaDto
{
    [Required(ErrorMessage = "El nombre es obligatorio.")]
    [StringLength(100, ErrorMessage = "El nombre no puede superar los 100 caracteres.")]
    public string Nombre { get; set; } = string.Empty;

    [Required(ErrorMessage = "El nombre de usuario es obligatorio.")]
    [StringLength(200, ErrorMessage = "El nombre de usuario no puede superar los 200 caracteres.")]
    public string NombreUsuario { get; set; } = string.Empty;

    [Required(ErrorMessage = "El correo es obligatorio.")]
    [StringLength(150, ErrorMessage = "El correo no puede superar los 150 caracteres.")]
    public string Correo { get; set; } = string.Empty;
}

public sealed class CambiarContrasenaDto
{
    [Required(ErrorMessage = "La contraseña actual es obligatoria.")]
    public string Actual { get; set; } = string.Empty;

    [Required(ErrorMessage = "La nueva contraseña es obligatoria.")]
    [StringLength(255, ErrorMessage = "La nueva contraseña no puede superar los 255 caracteres.")]
    public string Nueva { get; set; } = string.Empty;
}
