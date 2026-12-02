namespace FarmaciaMAUI.DTOs;

public sealed record ProductoVentaDto(
    int IdProducto,
    string CodigoBarras,
    string Nombre,
    string Presentacion,
    decimal PrecioVenta,
    int ExistenciaVendible);

public sealed record DetalleVentaEntradaDto(int IdProducto, int Cantidad);

public sealed record RegistrarVentaDto(int IdUsuario, List<DetalleVentaEntradaDto> Detalles);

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
