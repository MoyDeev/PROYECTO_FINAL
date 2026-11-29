using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using FarmaciaMAUI.ViewModels;

namespace FarmaciaMAUI.Pages.Categorias;

public partial class AgregarCategoriaPage : ContentPage
{
    private readonly CategoriaViewModel _categoriaViewModel;
    
    public AgregarCategoriaPage(CategoriaViewModel categoriaViewModel)
    {
        InitializeComponent();
        _categoriaViewModel = categoriaViewModel;
        BindingContext = categoriaViewModel;
    }

    public async void CancelarBtn_Clicked(object sender, EventArgs args)
    {
        await Shell.Current.GoToAsync((".."));
    }
    
}