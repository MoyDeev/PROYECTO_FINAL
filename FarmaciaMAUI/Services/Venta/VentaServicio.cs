using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using FarmaciaMAUI.DTOs;

namespace FarmaciaMAUI.Services;

public sealed class VentaServicio(HttpClient cliente) : IVentaServicio
{
    private static readonly JsonSerializerOptions OpcionesJson = new(JsonSerializerDefaults.Web);

    public async Task<List<ProductoVentaDto>> ObtenerProductos()
    {
        using var respuesta = await cliente.GetAsync("ventas/productos");
        await ProductoServicio.AsegurarExitoAsync(respuesta);

        return await respuesta.Content.ReadFromJsonAsync<List<ProductoVentaDto>>(OpcionesJson)
            ?? [];
    }

    public async Task<List<VentaResumenDto>> ObtenerVentas()
    {
        using var respuesta = await cliente.GetAsync("ventas");
        await ProductoServicio.AsegurarExitoAsync(respuesta);

        return await respuesta.Content.ReadFromJsonAsync<List<VentaResumenDto>>(OpcionesJson)
            ?? [];
    }

    public async Task<VentaDto?> ObtenerVentaPorId(int id)
    {
        using var respuesta = await cliente.GetAsync($"ventas/{id}");

        if (respuesta.StatusCode == HttpStatusCode.NotFound)
        {
            return null;
        }

        await ProductoServicio.AsegurarExitoAsync(respuesta);
        return await respuesta.Content.ReadFromJsonAsync<VentaDto>(OpcionesJson);
    }

    public async Task<VentaDto> RegistrarVenta(RegistrarVentaDto venta)
    {
        using var respuesta = await cliente.PostAsJsonAsync("ventas", venta, OpcionesJson);
        await ProductoServicio.AsegurarExitoAsync(respuesta);

        return await respuesta.Content.ReadFromJsonAsync<VentaDto>(OpcionesJson)
            ?? throw new JsonException("La API no devolvió la venta registrada.");
    }
}
