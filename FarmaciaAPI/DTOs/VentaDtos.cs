namespace FarmaciaAPI.DTOs;

// Producto con su existencia vendible para el punto de venta.
public sealed record ProductoVentaDto(
    int IdProducto,
    string CodigoBarras,
    string Nombre,
    string Presentacion,
    decimal PrecioVenta,
    int ExistenciaVendible);

// Línea que envía el cliente; el precio lo determina la API.
public sealed record DetalleVentaEntradaDto(int IdProducto, int Cantidad);

public sealed record RegistrarVentaDto(int IdUsuario, List<DetalleVentaEntradaDto>? Detalles);

public sealed record DetalleVentaSalidaDto(
    int IdProducto,
    string Nombre,
    int Cantidad,
    decimal PrecioUnitario,
    decimal Subtotal);

public sealed record VentaDto(
    int IdVenta,
    DateTime FechaVenta,
    decimal Total,
    string Estado,
    List<DetalleVentaSalidaDto> Detalles);
