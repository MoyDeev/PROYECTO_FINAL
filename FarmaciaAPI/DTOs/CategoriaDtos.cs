using System.ComponentModel.DataAnnotations;

namespace FarmaciaAPI.DTOs;

public sealed record CategoriaDto(
    int IdCategoria,
    string NombreCategoria,
    string? Descripcion,
    bool Activo);

public sealed class CategoriaUpsertDto
{
    [Required(ErrorMessage = "El nombre de la categoría es obligatorio.")]
    [StringLength(100, ErrorMessage = "El nombre no puede superar los 100 caracteres.")]
    public string NombreCategoria { get; set; } = string.Empty;

    [StringLength(200, ErrorMessage = "La descripción no puede superar los 200 caracteres.")]
    public string? Descripcion { get; set; }

    public bool Activo { get; set; } = true;
}

public sealed class CrearCategoriaDto
{
    [Required(ErrorMessage = "El nombre de la categoría es obligatorio.")]
    [StringLength(100, ErrorMessage = "El nombre no puede superar los 100 caracteres.")]
    public string NombreCategoria { get; set; } = string.Empty;

    [StringLength(200, ErrorMessage = "La descripción no puede superar los 200 caracteres.")]
    public string? Descripcion { get; set; }

    public bool Activo { get; set; } = true;
}
