using FarmaciaMAUI.DTOs;

namespace FarmaciaMAUI.Services;

public interface ILoteServicio
{
    Task<List<LoteDto>> ObtenerLotes(CancellationToken cancellationToken = default);
    Task<LoteDto> RegistrarLote(RegistrarLoteDto lote);
}
