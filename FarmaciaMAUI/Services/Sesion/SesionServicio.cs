using System.Net.Http.Json;
using System.Text.Json;
using FarmaciaMAUI.DTOs;

namespace FarmaciaMAUI.Services;

public sealed class SesionServicio(HttpClient cliente) : ISesionServicio
{
    private static readonly JsonSerializerOptions OpcionesJson = new(JsonSerializerDefaults.Web);

    public async Task<SesionDto> IniciarSesion(LoginDto credenciales)
    {
        using var respuesta = await cliente.PostAsJsonAsync("auth/login", credenciales, OpcionesJson);
        await ProductoServicio.AsegurarExitoAsync(respuesta);

        return await respuesta.Content.ReadFromJsonAsync<SesionDto>(OpcionesJson)
            ?? throw new HttpRequestException("La API no devolvió los datos de la sesión.");
    }
}
