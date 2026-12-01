using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using FarmaciaMAUI.ViewModels;

namespace FarmaciaMAUI.Pages.Categorias;

public partial class AgregarCategoriaPage : ContentPage
{
    public AgregarCategoriaPage(CategoriaViewModel categoriaViewModel)
    {
        InitializeComponent();
        BindingContext = categoriaViewModel;
    }

    private async void CancelarBtn_Clicked(object? sender, EventArgs e)
    {
        await Shell.Current.GoToAsync("..");
    }
}