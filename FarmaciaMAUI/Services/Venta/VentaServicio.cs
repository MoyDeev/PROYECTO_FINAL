using System.Net.Http.Json;
using System.Text.Json;
using FarmaciaMAUI.DTOs;

namespace FarmaciaMAUI.Services;

public sealed class VentaServicio(HttpClient cliente) : IVentaServicio
{
    private static readonly JsonSerializerOptions OpcionesJson = new(JsonSerializerDefaults.Web);

    public async Task<List<ProductoVentaDto>> ObtenerProductos()
    {
        var respuesta = await cliente.GetAsync("ventas/productos");
        await ProductoServicio.AsegurarExitoAsync(respuesta);

        return await respuesta.Content.ReadFromJsonAsync<List<ProductoVentaDto>>(OpcionesJson)
            ?? [];
    }

    public async Task<VentaDto> RegistrarVenta(RegistrarVentaDto venta)
    {
        var respuesta = await cliente.PostAsJsonAsync("ventas", venta, OpcionesJson);
        await ProductoServicio.AsegurarExitoAsync(respuesta);

        return await respuesta.Content.ReadFromJsonAsync<VentaDto>(OpcionesJson)
            ?? throw new JsonException("La API no devolvió la venta registrada.");
    }
}
