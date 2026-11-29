using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using FarmaciaMAUI.DTOs;
using FarmaciaMAUI.Pages.Categorias;
using FarmaciaMAUI.ViewModels;

namespace FarmaciaMAUI.Pages;

public partial class ListaCategoriasPage : ContentPage
{
    private readonly CategoriaViewModel _categoriaViewModel;
    
    public ListaCategoriasPage(CategoriaViewModel categoriaViewModel)
    {
        InitializeComponent();
        _categoriaViewModel = categoriaViewModel;
        BindingContext = categoriaViewModel;
    }
    
    protected override async void OnAppearing()
    {
        base.OnAppearing();
        await _categoriaViewModel.CargarCategoriasCommand.ExecuteAsync(null);
    }

    public async void AgregarCategoriaBtn_Clicked(object sender, EventArgs e)
    {
        await Shell.Current.GoToAsync(nameof(AgregarCategoriaPage));
    }

    public async void ConsultarCategoriaBtn_Clicked(object sender, EventArgs e)
    {
        if (sender is Button { BindingContext: CategoriaDto categoria })
        {
            await Shell.Current.GoToAsync($"{nameof(ConsultarCategoria)}?id={categoria.IdCategoria}");
        }
    }
}