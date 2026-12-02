namespace FarmaciaMAUI.DTOs;

public class RegistrarVentaDto
{
    public int IdUsuario { get; set; }
    public List<VentaProductoDto> Productos { get; set; } = new();
}

public class VentaProductoDto
{
    public int IdProducto { get; set; }
    public int Cantidad { get; set; }
}

public class VentaDto
{
    public int IdVenta { get; set; }
    public string NombreUsuario { get; set; } = "";
    public DateTime FechaVenta { get; set; }
    public decimal Total { get; set; }
    public string Estado { get; set; } = "";
    public List<DetalleVentaDto> Detalles { get; set; } = new();
}

public class DetalleVentaDto
{
    public string NombreProducto { get; set; } = "";
    public int Cantidad { get; set; }
    public decimal PrecioUnitario { get; set; }
    public decimal Subtotal { get; set; }
    public List<VentaLoteDto> Lotes { get; set; } = new();
}

public class VentaLoteDto
{
    public string NumeroLote { get; set; } = "";
    public int Cantidad { get; set; }
}
