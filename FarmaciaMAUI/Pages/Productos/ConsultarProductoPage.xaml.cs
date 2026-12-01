using FarmaciaMAUI.ViewModels;

namespace FarmaciaMAUI.Pages.Productos;

public partial class ConsultarProductoPage : ContentPage
{
    public ConsultarProductoPage(ProductoViewModel productoViewModel)
    {
        InitializeComponent();
        BindingContext = productoViewModel;
    }
}
