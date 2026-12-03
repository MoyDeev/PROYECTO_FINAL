using FarmaciaMAUI.DTOs;

namespace FarmaciaMAUI.ViewModels;

public abstract class FiltroLotes(string nombre)
{
    public string Nombre { get; } = nombre;

    public abstract bool Incluye(LoteDto lote, DateOnly hoy);
}
// vendibles
public sealed class FiltroLotesVendibles() : FiltroLotes("Vendibles")
{
    public override bool Incluye(LoteDto lote, DateOnly hoy) => lote.CantidadVendible > 0;
}
// por vencer
public sealed class FiltroLotesPorVencer() : FiltroLotes($"Por vencer ({DiasDeAviso} días)")
{
    // un mes 
    public const int DiasDeAviso = 30;

    public override bool Incluye(LoteDto lote, DateOnly hoy)
    {
        var diasHastaCaducidad = lote.FechaCaducidad.DayNumber - hoy.DayNumber;
        return lote.CantidadVendible > 0 && diasHastaCaducidad >= 0 && diasHastaCaducidad <= DiasDeAviso;
    }
}
// vencidos
public sealed class FiltroLotesVencidos() : FiltroLotes("Vencidos")
{
    public override bool Incluye(LoteDto lote, DateOnly hoy) => lote.Vencido;
}
