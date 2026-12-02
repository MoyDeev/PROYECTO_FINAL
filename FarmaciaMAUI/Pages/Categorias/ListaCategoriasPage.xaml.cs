using FarmaciaMAUI.DTOs;
using FarmaciaMAUI.ViewModels;

namespace FarmaciaMAUI.Pages.Categorias;

public partial class ListaCategoriasPage : ContentPage
{
    private readonly CategoriaViewModel _categoriaViewModel;

    public ListaCategoriasPage(CategoriaViewModel categoriaViewModel)
    {
        InitializeComponent();
        _categoriaViewModel = categoriaViewModel;
        BindingContext = categoriaViewModel;
    }

    // Lo usa la plantilla de fila para ocultar "Editar" a los usuarios que no son administradores.
    public bool EsAdministrador => _categoriaViewModel.EsAdministrador;

    protected override async void OnAppearing()
    {
        base.OnAppearing();
        await _categoriaViewModel.CargarCategoriasCommand.ExecuteAsync(null);
    }

    private async void AgregarCategoriaBtn_Clicked(object? sender, EventArgs e)
    {
        await Shell.Current.GoToAsync(nameof(AgregarCategoriaPage));
    }

    private async void ConsultarCategoriaBtn_Clicked(object? sender, EventArgs e)
    {
        if (sender is Button { BindingContext: CategoriaDto categoria })
        {
            await Shell.Current.GoToAsync($"{nameof(ConsultarCategoria)}?id={categoria.IdCategoria}");
        }
    }

    private async void EditarCategoriaBtn_Clicked(object? sender, EventArgs e)
    {
        if (sender is Button { BindingContext: CategoriaDto categoria })
        {
            await Shell.Current.GoToAsync($"{nameof(EditarCategoriaPage)}?id={categoria.IdCategoria}");
        }
    }
}
