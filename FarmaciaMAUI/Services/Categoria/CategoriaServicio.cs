using System.Net.Http.Json;
using System.Text.Json;
using FarmaciaMAUI.DTOs;

namespace FarmaciaMAUI.Services;

public class CategoriaServicio : ICategoriaServicio
{
    private readonly HttpClient _client;

    public CategoriaServicio(HttpClient client)
    {
        _client = client;
    }

    public async Task<List<CategoriaDto>> ObtenerCategorias()
    {
        var categorias = await _client.GetFromJsonAsync<List<CategoriaDto>>("categorias");

        return categorias ?? new List<CategoriaDto>();
    }

    public async Task<CategoriaDto> ObtenerCategoriaPorId(int id)
    {
        var response = await _client.GetAsync($"categorias/{id}");
        response.EnsureSuccessStatusCode();

        var json = await response.Content.ReadAsStringAsync();

        var opciones = new JsonSerializerOptions
        {
            PropertyNameCaseInsensitive = true
        };

        return JsonSerializer.Deserialize<CategoriaDto>(json, opciones);
        
    }

    public async Task AgregarCategoria(CategoriaDto categoria)
    {
        var response = await _client.PostAsJsonAsync("categorias", categoria);
        response.EnsureSuccessStatusCode();
    }
}