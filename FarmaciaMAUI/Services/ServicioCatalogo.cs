using System.Net;
using System.Net.Http.Json;
using System.Text.Json;

namespace FarmaciaMAUI.Services;

public abstract class ServicioCatalogo<TDto>(HttpClient cliente, string ruta)
    where TDto : class
{
    private static readonly JsonSerializerOptions OpcionesJson = new(JsonSerializerDefaults.Web);

    protected async Task<List<TDto>> ObtenerListaAsync(CancellationToken cancellationToken = default)
    {
        using var respuesta = await cliente.GetAsync(ruta, cancellationToken);
        return await LeerJsonAsync<List<TDto>>(respuesta, cancellationToken) ?? [];
    }

    protected async Task<TDto?> ObtenerPorIdAsync(int id)
    {
        using var respuesta = await cliente.GetAsync($"{ruta}/{id}");
        if (respuesta.StatusCode == HttpStatusCode.NotFound)
        {
            return null;
        }

        return await LeerJsonAsync<TDto>(respuesta);
    }

    protected async Task CrearAsync(TDto dto)
    {
        using var respuesta = await cliente.PostAsJsonAsync(ruta, dto, OpcionesJson);
        await AsegurarExitoAsync(respuesta);
    }

    protected async Task ActualizarAsync(int id, TDto dto)
    {
        using var respuesta = await cliente.PutAsJsonAsync($"{ruta}/{id}", dto, OpcionesJson);
        await AsegurarExitoAsync(respuesta);
    }

    protected async Task EliminarAsync(int id)
    {
        using var respuesta = await cliente.DeleteAsync($"{ruta}/{id}");
        await AsegurarExitoAsync(respuesta);
    }

    private static async Task<TRespuesta?> LeerJsonAsync<TRespuesta>(
        HttpResponseMessage respuesta, CancellationToken cancellationToken = default)
    {
        await AsegurarExitoAsync(respuesta, cancellationToken);
        return await respuesta.Content.ReadFromJsonAsync<TRespuesta>(OpcionesJson, cancellationToken);
    }

    internal static async Task AsegurarExitoAsync(
        HttpResponseMessage respuesta, CancellationToken cancellationToken = default)
    {
        if (respuesta.IsSuccessStatusCode)
        {
            return;
        }

        var detalle = $"Error {(int)respuesta.StatusCode} al comunicarse con la API.";
        try
        {
            using var documento = JsonDocument.Parse(await respuesta.Content.ReadAsStringAsync(cancellationToken));
            if (documento.RootElement.ValueKind == JsonValueKind.Object &&
                documento.RootElement.TryGetProperty("mensaje", out var mensaje) &&
                mensaje.ValueKind == JsonValueKind.String)
            {
                detalle = mensaje.GetString() ?? detalle;
            }
        }
        catch (JsonException)
        {
            // Algunas respuestas de error no contienen JSON.
        }

        throw new HttpRequestException(detalle, null, respuesta.StatusCode);
    }
}
