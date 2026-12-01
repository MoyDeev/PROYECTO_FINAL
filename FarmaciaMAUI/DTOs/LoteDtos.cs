namespace FarmaciaMAUI.DTOs;

public sealed record RegistrarLoteDto(
    int IdProducto,
    string? NumeroLote,
    DateOnly FechaEntrada,
    DateOnly FechaCaducidad,
    int CantidadDisponible);

public sealed record LoteDto(
    int IdLote,
    int IdProducto,
    string NombreProducto,
    string CodigoBarras,
    bool ProductoActivo,
    string NumeroLote,
    DateOnly FechaEntrada,
    DateOnly FechaCaducidad,
    int CantidadDisponible,
    bool Vencido)
{
    public int CantidadVendible => ProductoActivo && !Vencido ? CantidadDisponible : 0;
}
