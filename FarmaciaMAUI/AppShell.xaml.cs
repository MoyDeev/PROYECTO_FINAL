using FarmaciaMAUI.Pages.Categorias;
using FarmaciaMAUI.Pages.Productos;

namespace FarmaciaMAUI;

public partial class AppShell : Shell
{
    public AppShell()
    {
        InitializeComponent();

        Routing.RegisterRoute(nameof(AgregarCategoriaPage), typeof(AgregarCategoriaPage));
        Routing.RegisterRoute(nameof(EditarCategoriaPage), typeof(EditarCategoriaPage));
        Routing.RegisterRoute(nameof(ConsultarCategoria), typeof(ConsultarCategoria));

        Routing.RegisterRoute(nameof(AgregarProductoPage), typeof(AgregarProductoPage));
        Routing.RegisterRoute(nameof(EditarProductoPage), typeof(EditarProductoPage));
        Routing.RegisterRoute(nameof(ConsultarProductoPage), typeof(ConsultarProductoPage));
    }
}
