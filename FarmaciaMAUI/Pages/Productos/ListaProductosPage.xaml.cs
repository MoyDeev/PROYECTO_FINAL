using FarmaciaMAUI.DTOs;
using FarmaciaMAUI.ViewModels;

namespace FarmaciaMAUI.Pages.Productos;

public partial class ListaProductosPage : ContentPage
{
    private readonly ProductoViewModel _productoViewModel;

    public ListaProductosPage(ProductoViewModel productoViewModel)
    {
        InitializeComponent();
        _productoViewModel = productoViewModel;
        BindingContext = productoViewModel;
    }

    // Lo usa la plantilla de fila para ocultar "Editar" a los usuarios que no son administradores.
    public bool EsAdministrador => _productoViewModel.EsAdministrador;

    protected override async void OnAppearing()
    {
        base.OnAppearing();
        await _productoViewModel.CargarProductosCommand.ExecuteAsync(null);
    }

    private async void AgregarProductoBtn_Clicked(object? sender, EventArgs e)
    {
        await Shell.Current.GoToAsync(nameof(AgregarProductoPage));
    }

    private async void ConsultarProductoBtn_Clicked(object? sender, EventArgs e)
    {
        if (sender is Button { BindingContext: ProductoDto producto })
        {
            await Shell.Current.GoToAsync($"{nameof(ConsultarProductoPage)}?id={producto.IdProducto}");
        }
    }

    private async void EditarProductoBtn_Clicked(object? sender, EventArgs e)
    {
        if (sender is Button { BindingContext: ProductoDto producto })
        {
            await Shell.Current.GoToAsync($"{nameof(EditarProductoPage)}?id={producto.IdProducto}");
        }
    }
}
