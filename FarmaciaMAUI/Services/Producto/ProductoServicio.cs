using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using FarmaciaMAUI.DTOs;

namespace FarmaciaMAUI.Services;

public class ProductoServicio : IProductoServicio
{
    private readonly HttpClient _cliente;
    private static readonly JsonSerializerOptions OpcionesJson = new(JsonSerializerDefaults.Web);

    public ProductoServicio(HttpClient cliente)
    {
        _cliente = cliente;
    }

    public async Task<List<ProductoDto>> ObtenerProductos(CancellationToken cancellationToken = default)
    {
        using var respuesta = await _cliente.GetAsync("productos", cancellationToken);
        await AsegurarExitoAsync(respuesta);

        var productos = await respuesta.Content.ReadFromJsonAsync<List<ProductoDto>>(OpcionesJson, cancellationToken);
        return productos ?? new List<ProductoDto>();
    }

    public async Task<ProductoDto?> ObtenerProductoPorId(int id)
    {
        var respuesta = await _cliente.GetAsync($"productos/{id}");

        if (respuesta.StatusCode == HttpStatusCode.NotFound)
        {
            return null;
        }

        await AsegurarExitoAsync(respuesta);
        return await respuesta.Content.ReadFromJsonAsync<ProductoDto>(OpcionesJson);
    }

    public async Task AgregarProducto(ProductoDto producto)
    {
        var respuesta = await _cliente.PostAsJsonAsync("productos", producto, OpcionesJson);
        await AsegurarExitoAsync(respuesta);
    }

    public async Task EditarProducto(ProductoDto producto)
    {
        var respuesta = await _cliente.PutAsJsonAsync($"productos/{producto.IdProducto}", producto, OpcionesJson);
        await AsegurarExitoAsync(respuesta);
    }

    public async Task EliminarProducto(int id)
    {
        var respuesta = await _cliente.DeleteAsync($"productos/{id}");
        await AsegurarExitoAsync(respuesta);
    }

    internal static async Task AsegurarExitoAsync(HttpResponseMessage respuesta)
    {
        if (respuesta.IsSuccessStatusCode)
        {
            return;
        }

        throw new HttpRequestException(
            await LeerMensajeErrorAsync(respuesta),
            null,
            respuesta.StatusCode);
    }

    private static async Task<string> LeerMensajeErrorAsync(HttpResponseMessage respuesta)
    {
        try
        {
            var json = await respuesta.Content.ReadAsStringAsync();
            using var documento = JsonDocument.Parse(json);

            if (documento.RootElement.TryGetProperty("mensaje", out var mensaje) &&
                mensaje.ValueKind == JsonValueKind.String)
            {
                return mensaje.GetString() ?? "Error en la API.";
            }
        }
        catch (JsonException)
        {
            // La API no devolvió json
        }

        return $"Error {(int)respuesta.StatusCode} al comunicarse con la API.";
    }
}
