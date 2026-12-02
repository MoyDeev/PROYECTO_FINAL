using FarmaciaMAUI.DTOs;

namespace FarmaciaMAUI.Services;

public interface IVentaServicio
{
    Task<List<ProductoVentaDto>> ObtenerProductos();
    Task<VentaDto> RegistrarVenta(RegistrarVentaDto venta);
}
