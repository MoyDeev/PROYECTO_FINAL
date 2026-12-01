using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using FarmaciaMAUI.DTOs;

namespace FarmaciaMAUI.Services;

public class RolServicio : IRolServicio
{
    private readonly HttpClient _cliente;
    private static readonly JsonSerializerOptions OpcionesJson = new(JsonSerializerDefaults.Web);

    public RolServicio(HttpClient cliente)
    {
        _cliente = cliente;
    }

    public async Task<List<RolDto>> ObtenerRoles()
    {
        var respuesta = await _cliente.GetAsync("roles");
        await AsegurarExitoAsync(respuesta);

        var roles = await respuesta.Content.ReadFromJsonAsync<List<RolDto>>(OpcionesJson);
        return roles ?? new List<RolDto>();
    }

    public async Task<RolDto?> ObtenerRolPorId(int id)
    {
        var respuesta = await _cliente.GetAsync($"roles/{id}");

        if (respuesta.StatusCode == HttpStatusCode.NotFound)
        {
            return null;
        }

        await AsegurarExitoAsync(respuesta);
        return await respuesta.Content.ReadFromJsonAsync<RolDto>(OpcionesJson);
    }

    public async Task AgregarRol(RolDto rol)
    {
        var respuesta = await _cliente.PostAsJsonAsync("roles", rol, OpcionesJson);
        await AsegurarExitoAsync(respuesta);
    }

    public async Task EditarRol(RolDto rol)
    {
        var respuesta = await _cliente.PutAsJsonAsync($"roles/{rol.IdRol}", rol, OpcionesJson);
        await AsegurarExitoAsync(respuesta);
    }

    public async Task EliminarRol(int id)
    {
        var respuesta = await _cliente.DeleteAsync($"roles/{id}");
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
            // La API no devolvió json
        }

        return $"Error {(int)respuesta.StatusCode} al comunicarse con la API.";
    }
}
