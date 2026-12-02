using System.Text.Json;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using FarmaciaMAUI.DTOs;
using FarmaciaMAUI.Services;

namespace FarmaciaMAUI.ViewModels;

public partial class HistorialVentasViewModel : ObservableObject
{
    private readonly IVentaServicio _ventaServicio;

    public HistorialVentasViewModel(IVentaServicio ventaServicio)
    {
        _ventaServicio = ventaServicio;
    }

    [ObservableProperty]
    private List<VentaResumenDto> ventas = new();

    [ObservableProperty]
    private VentaDto? venta;

    [ObservableProperty]
    private string mensaje = "";

    [ObservableProperty]
    private bool ocupado;

    [RelayCommand]
    private async Task CargarVentas()
    {
        Ocupado = true;
        Mensaje = "";

        try
        {
            Ventas = await _ventaServicio.ObtenerVentas();
            if (Ventas.Count == 0)
            {
                Mensaje = "Todavía no hay ventas registradas.";
            }
        }
        catch (Exception ex) when (ex is HttpRequestException or TaskCanceledException or JsonException)
        {
            Mensaje = $"No se pudo cargar el historial. {ex.Message}";
        }
        finally
        {
            Ocupado = false;
        }
    }

    [RelayCommand]
    private async Task CargarDetalle(int id)
    {
        Ocupado = true;
        Mensaje = "";

        try
        {
            Venta = await _ventaServicio.ObtenerVentaPorId(id);
            if (Venta is null)
            {
                Mensaje = "No se encontró la venta.";
            }
        }
        catch (Exception ex) when (ex is HttpRequestException or TaskCanceledException or JsonException)
        {
            Mensaje = $"No se pudo cargar la venta. {ex.Message}";
        }
        finally
        {
            Ocupado = false;
        }
    }
}
