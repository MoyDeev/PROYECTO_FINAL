using System.Net.Http.Json;
using FarmaciaMAUI.DTOs;

namespace FarmaciaMAUI.Services;

public sealed class LoteServicio(HttpClient cliente) : ILoteServicio
{
    public async Task<List<LoteDto>> ObtenerLotes(CancellationToken cancellationToken = default)
    {
        using var respuesta = await cliente.GetAsync("lotes", cancellationToken);
        await ProductoServicio.AsegurarExitoAsync(respuesta);
        return await respuesta.Content.ReadFromJsonAsync<List<LoteDto>>(cancellationToken: cancellationToken) ?? [];
    }

    public async Task<LoteDto> RegistrarLote(RegistrarLoteDto lote)
    {
        using var respuesta = await cliente.PostAsJsonAsync("lotes", lote);
        await ProductoServicio.AsegurarExitoAsync(respuesta);
        return await respuesta.Content.ReadFromJsonAsync<LoteDto>()
            ?? throw new HttpRequestException("La API no devolvió el lote registrado.");
    }
}
