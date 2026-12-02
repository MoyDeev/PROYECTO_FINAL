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

// Resumen de una venta para el historial.
public sealed record VentaResumenDto(
    int IdVenta,
    string NombreUsuario,
    DateTime FechaVenta,
    decimal Total,
    string Estado);

public sealed record VentaLoteDto(string NumeroLote, int Cantidad);

public sealed record DetalleVentaDto(
    int IdProducto,
    string NombreProducto,
    int Cantidad,
    decimal PrecioUnitario,
    decimal Subtotal,
    List<VentaLoteDto> Lotes);

public sealed record VentaDto(
    int IdVenta,
    string NombreUsuario,
    DateTime FechaVenta,
    decimal Total,
    string Estado,
    List<DetalleVentaDto> Detalles);
