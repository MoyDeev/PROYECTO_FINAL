using System.ComponentModel.DataAnnotations;

namespace FarmaciaAPI.DTOs;

public sealed record RolDto(
    int IdRol,
    string NombreRol);

public sealed class CrearRolDto
{
    [Required(ErrorMessage = "El nombre del rol es obligatorio.")]
    [StringLength(50, ErrorMessage = "El nombre del rol no puede superar los 50 caracteres.")]
    public string NombreRol { get; set; } = string.Empty;
}
