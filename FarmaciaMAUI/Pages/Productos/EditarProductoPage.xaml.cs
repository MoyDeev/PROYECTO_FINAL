using FarmaciaMAUI.ViewModels;

namespace FarmaciaMAUI.Pages.Productos;

public partial class EditarProductoPage : ContentPage
{
    private readonly ProductoViewModel _productoViewModel;

    public EditarProductoPage(ProductoViewModel productoViewModel)
    {
        InitializeComponent();
        _productoViewModel = productoViewModel;
        BindingContext = productoViewModel;
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();
        await _productoViewModel.CargarCategoriasCommand.ExecuteAsync(null);
    }

    private async void CancelarBtn_Clicked(object? sender, EventArgs e)
    {
        await Shell.Current.GoToAsync("..");
    }
}
