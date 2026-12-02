using FarmaciaMAUI.DTOs;

namespace FarmaciaMAUI.Services;

public interface IVentaServicio
{
    Task<List<VentaDto>> ObtenerVentas();
    Task<VentaDto?> ObtenerVentaPorId(int id);
    Task<VentaDto> RegistrarVenta(RegistrarVentaDto venta);
}
