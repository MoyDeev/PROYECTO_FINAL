using FarmaciaMAUI.ViewModels;

namespace FarmaciaMAUI.Pages.Categorias;

public partial class EditarCategoriaPage : ContentPage
{
    public EditarCategoriaPage(CategoriaViewModel categoriaViewModel)
    {
        InitializeComponent();
        BindingContext = categoriaViewModel;
    }

    private async void CancelarBtn_Clicked(object? sender, EventArgs e)
    {
        await Shell.Current.GoToAsync("..");
    }
}
