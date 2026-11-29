using FarmaciaMAUI.Pages;
using FarmaciaMAUI.Pages.Categorias;

namespace FarmaciaMAUI;

public partial class AppShell : Shell
{
	public AppShell()
	{
		InitializeComponent();
		//categorias
		// Routing.RegisterRoute(nameof(ListaCategoriasPage), typeof(ListaCategoriasPage));
		Routing.RegisterRoute(nameof(AgregarCategoriaPage), typeof(AgregarCategoriaPage));
		Routing.RegisterRoute(nameof(ConsultarCategoria), typeof(ConsultarCategoria));
	}
}
