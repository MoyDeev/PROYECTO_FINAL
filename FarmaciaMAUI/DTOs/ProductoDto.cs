namespace FarmaciaMAUI.DTOs;

public class ProductoDto
{
    public int IdProducto { get; set; }
    public int IdCategoria { get; set; }
    public string NombreCategoria { get; set; } = "";
    public string CodigoBarras { get; set; } = "";
    public string Nombre { get; set; } = "";
    public string Presentacion { get; set; } = "";
    public decimal PrecioVenta { get; set; }
    public bool Activo { get; set; }
}
