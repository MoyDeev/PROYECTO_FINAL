using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using FarmaciaMAUI.ViewModels;

namespace FarmaciaMAUI.Pages.Categorias;
public partial class ConsultarCategoria : ContentPage
{
    public ConsultarCategoria(CategoriaViewModel categoriaViewModel)
    {
        InitializeComponent();
        BindingContext = categoriaViewModel;
    }
}