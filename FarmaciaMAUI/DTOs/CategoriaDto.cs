namespace FarmaciaMAUI.DTOs;

public class CategoriaDto
{
    public int IdCategoria { get; set; }
    public string NombreCategoria { get; set; } = "";
    public string? Descripcion { get; set; }
    public bool Activo { get; set; }
}