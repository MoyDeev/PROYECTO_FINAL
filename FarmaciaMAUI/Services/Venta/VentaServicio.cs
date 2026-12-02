using System.Net;
using System.Net.Http.Json;
using FarmaciaMAUI.DTOs;

namespace FarmaciaMAUI.Services;

public class VentaServicio : IVentaServicio
{
    private readonly HttpClient _cliente;

    public VentaServicio(HttpClient cliente)
    {
        _cliente = cliente;
    }

    public async Task<List<VentaDto>> ObtenerVentas()
    {
        using var respuesta = await _cliente.GetAsync("ventas");
        await ProductoServicio.AsegurarExitoAsync(respuesta);
        return await respuesta.Content.ReadFromJsonAsync<List<VentaDto>>() ?? new List<VentaDto>();
    }

    public async Task<VentaDto?> ObtenerVentaPorId(int id)
    {
        using var respuesta = await _cliente.GetAsync($"ventas/{id}");

        if (respuesta.StatusCode == HttpStatusCode.NotFound)
        {
            return null;
        }

        await ProductoServicio.AsegurarExitoAsync(respuesta);
        return await respuesta.Content.ReadFromJsonAsync<VentaDto>();
    }

    public async Task<VentaDto> RegistrarVenta(RegistrarVentaDto venta)
    {
        using var respuesta = await _cliente.PostAsJsonAsync("ventas", venta);
        await ProductoServicio.AsegurarExitoAsync(respuesta);
        return await respuesta.Content.ReadFromJsonAsync<VentaDto>()
            ?? throw new HttpRequestException("La API no devolvió el folio de la venta.");
    }
}
