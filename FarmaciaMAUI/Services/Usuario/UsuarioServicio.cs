using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using FarmaciaMAUI.DTOs;

namespace FarmaciaMAUI.Services;

public class UsuarioServicio : IUsuarioServicio
{
    private readonly HttpClient _cliente;
    private static readonly JsonSerializerOptions OpcionesJson = new(JsonSerializerDefaults.Web);

    public UsuarioServicio(HttpClient cliente)
    {
        _cliente = cliente;
    }

    public async Task<List<UsuarioDto>> ObtenerUsuarios()
    {
        var respuesta = await _cliente.GetAsync("usuarios");
        await AsegurarExitoAsync(respuesta);

        var usuarios = await respuesta.Content.ReadFromJsonAsync<List<UsuarioDto>>(OpcionesJson);
        return usuarios ?? new List<UsuarioDto>();
    }

    public async Task<UsuarioDto?> ObtenerUsuarioPorId(int id)
    {
        var respuesta = await _cliente.GetAsync($"usuarios/{id}");

        if (respuesta.StatusCode == HttpStatusCode.NotFound)
        {
            return null;
        }

        await AsegurarExitoAsync(respuesta);
        return await respuesta.Content.ReadFromJsonAsync<UsuarioDto>(OpcionesJson);
    }

    public async Task AgregarUsuario(UsuarioDto usuario)
    {
        var respuesta = await _cliente.PostAsJsonAsync("usuarios", usuario, OpcionesJson);
        await AsegurarExitoAsync(respuesta);
    }

    public async Task EditarUsuario(UsuarioDto usuario)
    {
        var respuesta = await _cliente.PutAsJsonAsync($"usuarios/{usuario.IdUsuario}", usuario, OpcionesJson);
        await AsegurarExitoAsync(respuesta);
    }

    public async Task EliminarUsuario(int id)
    {
        var respuesta = await _cliente.DeleteAsync($"usuarios/{id}");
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
