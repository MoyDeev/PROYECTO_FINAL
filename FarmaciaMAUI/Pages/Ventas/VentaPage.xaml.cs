using FarmaciaMAUI.ViewModels;

namespace FarmaciaMAUI.Pages.Ventas;

public partial class VentaPage : ContentPage
{
    private readonly VentaViewModel _viewModel;

    public VentaPage(VentaViewModel viewModel)
    {
        InitializeComponent();
        _viewModel = viewModel;
        BindingContext = viewModel;
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();
        await _viewModel.CargarCatalogosCommand.ExecuteAsync(null);
    }

    private void QuitarProductoBtn_Clicked(object? sender, EventArgs e)
    {
        if (sender is Button { BindingContext: ProductoVenta producto })
        {
            _viewModel.QuitarProducto(producto);
        }
    }
}
