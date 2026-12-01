using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using FarmaciaMAUI.DTOs;

namespace FarmaciaMAUI.Services;

public class CategoriaServicio : ICategoriaServicio
{
    private readonly HttpClient _cliente;
    private static readonly JsonSerializerOptions OpcionesJson = new(JsonSerializerDefaults.Web);

    public CategoriaServicio(HttpClient cliente)
    {
        _cliente = cliente;
    }

    public async Task<List<CategoriaDto>> ObtenerCategorias()
    {
        var respuesta = await _cliente.GetAsync("categorias");
        await AsegurarExitoAsync(respuesta);

        var categorias = await respuesta.Content.ReadFromJsonAsync<List<CategoriaDto>>(OpcionesJson);
        return categorias ?? new List<CategoriaDto>();
    }

    public async Task<CategoriaDto?> ObtenerCategoriaPorId(int id)
    {
        var respuesta = await _cliente.GetAsync($"categorias/{id}");

        if (respuesta.StatusCode == HttpStatusCode.NotFound)
        {
            return null;
        }

        await AsegurarExitoAsync(respuesta);
        return await respuesta.Content.ReadFromJsonAsync<CategoriaDto>(OpcionesJson);
    }

    public async Task AgregarCategoria(CategoriaDto categoria)
    {
        var respuesta = await _cliente.PostAsJsonAsync("categorias", categoria, OpcionesJson);
        await AsegurarExitoAsync(respuesta);
    }

    public async Task EditarCategoria(CategoriaDto categoria)
    {
        var respuesta = await _cliente.PutAsJsonAsync($"categorias/{categoria.IdCategoria}", categoria, OpcionesJson);
        await AsegurarExitoAsync(respuesta);
    }

    public async Task EliminarCategoria(int id)
    {
        var respuesta = await _cliente.DeleteAsync($"categorias/{id}");
        await AsegurarExitoAsync(respuesta);
    }

    private static async Task AsegurarExitoAsync(HttpResponseMessage respuesta)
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
            // La API no devolvió JSON (por ejemplo, un error 500 de IIS).
        }

        return $"Error {(int)respuesta.StatusCode} al comunicarse con la API.";
    }
}
