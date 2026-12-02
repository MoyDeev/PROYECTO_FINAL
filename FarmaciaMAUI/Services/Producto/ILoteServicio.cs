using FarmaciaMAUI.DTOs;

namespace FarmaciaMAUI.Services;

public interface ILoteServicio
{
    Task<List<LoteDto>> ObtenerLotes();
    Task<LoteDto> RegistrarLote(RegistrarLoteDto lote);
}
