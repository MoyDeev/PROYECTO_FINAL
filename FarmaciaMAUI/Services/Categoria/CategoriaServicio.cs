using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using FarmaciaMAUI.DTOs;

namespace FarmaciaMAUI.Services;

public class CategoriaServicio : ICategoriaServicio
{
    private readonly HttpClient _client;
    private static readonly JsonSerializerOptions JsonOpciones = new(JsonSerializerDefaults.Web);

    public CategoriaServicio(HttpClient client)
    {
        _client = client;
    }

    public async Task<List<CategoriaDto>> ObtenerCategorias()
    {
        var response = await _client.GetAsync("categorias");
        await AsegurarExitoAsync(response);

        var categorias = await response.Content.ReadFromJsonAsync<List<CategoriaDto>>(JsonOpciones);
        return categorias ?? new List<CategoriaDto>();
    }

    public async Task<CategoriaDto?> ObtenerCategoriaPorId(int id)
    {
        var response = await _client.GetAsync($"categorias/{id}");

        if (response.StatusCode == HttpStatusCode.NotFound)
        {
            return null;
        }

        await AsegurarExitoAsync(response);
        return await response.Content.ReadFromJsonAsync<CategoriaDto>(JsonOpciones);
    }

    public async Task AgregarCategoria(CategoriaDto categoria)
    {
        var response = await _client.PostAsJsonAsync("categorias", categoria, JsonOpciones);
        await AsegurarExitoAsync(response);
    }

    public async Task EditarCategoria(CategoriaDto categoria)
    {
        var response = await _client.PutAsJsonAsync($"categorias/{categoria.IdCategoria}", categoria, JsonOpciones);
        await AsegurarExitoAsync(response);
    }

    public async Task EliminarCategoria(int id)
    {
        var response = await _client.DeleteAsync($"categorias/{id}");
        await AsegurarExitoAsync(response);
    }

    private static async Task AsegurarExitoAsync(HttpResponseMessage response)
    {
        if (response.IsSuccessStatusCode)
        {
            return;
        }

        throw new HttpRequestException(
            await LeerMensajeErrorAsync(response),
            null,
            response.StatusCode);
    }

    private static async Task<string> LeerMensajeErrorAsync(HttpResponseMessage response)
    {
        try
        {
            var json = await response.Content.ReadAsStringAsync();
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

        return $"Error {(int)response.StatusCode} al comunicarse con la API.";
    }
}
