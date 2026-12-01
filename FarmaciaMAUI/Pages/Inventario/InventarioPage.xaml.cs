using FarmaciaMAUI.ViewModels;

namespace FarmaciaMAUI.Pages.Inventario;

public partial class InventarioPage : ContentPage
{
    private readonly InventarioViewModel viewModel;

    public InventarioPage(InventarioViewModel viewModel)
    {
        InitializeComponent();
        this.viewModel = viewModel;
        BindingContext = viewModel;
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();
        await viewModel.ActualizarCommand.ExecuteAsync(null);
    }
}
