namespace FarmaciaMAUI.DTOs;

public sealed record ProductoVentaDto(
    int IdProducto,
    string CodigoBarras,
    string Nombre,
    string Presentacion,
    decimal PrecioVenta,
    int ExistenciaVendible)
{
    public bool SinExistencia => ExistenciaVendible <= 0;
    public bool TieneExistencia => ExistenciaVendible > 0;
}

public sealed record DetalleVentaEntradaDto(int IdProducto, int Cantidad);

public sealed record RegistrarVentaDto(int IdUsuario, List<DetalleVentaEntradaDto> Detalles);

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
