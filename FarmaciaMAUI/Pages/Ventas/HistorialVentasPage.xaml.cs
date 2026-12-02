using FarmaciaMAUI.DTOs;
using FarmaciaMAUI.ViewModels;

namespace FarmaciaMAUI.Pages.Ventas;

public partial class HistorialVentasPage : ContentPage
{
    private readonly HistorialVentasViewModel _viewModel;

    public HistorialVentasPage(HistorialVentasViewModel viewModel)
    {
        InitializeComponent();
        _viewModel = viewModel;
        BindingContext = viewModel;
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();
        await _viewModel.CargarVentasCommand.ExecuteAsync(null);
    }

    private async void ConsultarVentaBtn_Clicked(object? sender, EventArgs e)
    {
        if (sender is Button { BindingContext: VentaResumenDto venta })
        {
            var parametros = new ShellNavigationQueryParameters { ["id"] = venta.IdVenta };
            await Shell.Current.GoToAsync(nameof(ConsultarVentaPage), parametros);
        }
    }
}
