using System.Net.Http.Json;
using System.Text.Json;
using FarmaciaMAUI.DTOs;

namespace FarmaciaMAUI.Services;

public sealed class CuentaServicio(HttpClient cliente) : ICuentaServicio
{
    private static readonly JsonSerializerOptions OpcionesJson = new(JsonSerializerDefaults.Web);

    public async Task<CuentaDto> ObtenerCuenta()
    {
        using var respuesta = await cliente.GetAsync("cuenta");
        await ProductoServicio.AsegurarExitoAsync(respuesta);

        return await respuesta.Content.ReadFromJsonAsync<CuentaDto>(OpcionesJson)
            ?? throw new HttpRequestException("La API no devolvió los datos de la cuenta.");
    }

    public async Task<CuentaDto> ActualizarCuenta(ActualizarCuentaDto cuenta)
    {
        using var respuesta = await cliente.PutAsJsonAsync("cuenta", cuenta, OpcionesJson);
        await ProductoServicio.AsegurarExitoAsync(respuesta);

        return await respuesta.Content.ReadFromJsonAsync<CuentaDto>(OpcionesJson)
            ?? throw new HttpRequestException("La API no devolvió los datos de la cuenta.");
    }

    public async Task CambiarContrasena(CambiarContrasenaDto contrasena)
    {
        using var respuesta = await cliente.PutAsJsonAsync("cuenta/contrasena", contrasena, OpcionesJson);
        await ProductoServicio.AsegurarExitoAsync(respuesta);
    }
}
