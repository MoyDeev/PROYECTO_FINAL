using FarmaciaMAUI.Pages.Categorias;

namespace FarmaciaMAUI;

public partial class AppShell : Shell
{
    public AppShell()
    {
        InitializeComponent();

        Routing.RegisterRoute(nameof(AgregarCategoriaPage), typeof(AgregarCategoriaPage));
        Routing.RegisterRoute(nameof(EditarCategoriaPage), typeof(EditarCategoriaPage));
        Routing.RegisterRoute(nameof(ConsultarCategoria), typeof(ConsultarCategoria));
    }
}
