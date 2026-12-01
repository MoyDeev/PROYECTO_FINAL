using FarmaciaMAUI.ViewModels;

namespace FarmaciaMAUI.Pages.Productos;

public partial class AgregarProductoPage : ContentPage
{
    public AgregarProductoPage(ProductoViewModel productoViewModel)
    {
        InitializeComponent();
        BindingContext = productoViewModel;
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();
        await ((ProductoViewModel)BindingContext).CargarCategoriasCommand.ExecuteAsync(null);
    }

    private async void CancelarBtn_Clicked(object? sender, EventArgs e)
    {
        await Shell.Current.GoToAsync("..");
    }
}
