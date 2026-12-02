using FarmaciaMAUI.DTOs;

namespace FarmaciaMAUI.Services;

public interface IVentaServicio
{
    Task<List<ProductoVentaDto>> ObtenerProductos();
    Task<List<VentaResumenDto>> ObtenerVentas();
    Task<VentaDto?> ObtenerVentaPorId(int id);
    Task<VentaDto> RegistrarVenta(RegistrarVentaDto venta);
}
