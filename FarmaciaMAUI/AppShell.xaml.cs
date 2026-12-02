using FarmaciaMAUI.Pages.Categorias;
using FarmaciaMAUI.Pages.Cuenta;
using FarmaciaMAUI.Pages.Inventario;
using FarmaciaMAUI.Pages.Productos;
using FarmaciaMAUI.Pages.Roles;
using FarmaciaMAUI.Pages.Usuarios;
using FarmaciaMAUI.Pages.Ventas;
using FarmaciaMAUI.Services;

namespace FarmaciaMAUI;

public partial class AppShell : Shell
{
    public AppShell(SesionActual sesionActual)
    {
        InitializeComponent();

        // Roles y usuarios solo están disponibles para el administrador.
        RolesItem.IsVisible = sesionActual.EsAdministrador;
        UsuariosItem.IsVisible = sesionActual.EsAdministrador;

        Routing.RegisterRoute(nameof(AgregarCategoriaPage), typeof(AgregarCategoriaPage));
        Routing.RegisterRoute(nameof(EditarCategoriaPage), typeof(EditarCategoriaPage));
        Routing.RegisterRoute(nameof(ConsultarCategoria), typeof(ConsultarCategoria));

        Routing.RegisterRoute(nameof(AgregarProductoPage), typeof(AgregarProductoPage));
        Routing.RegisterRoute(nameof(EditarProductoPage), typeof(EditarProductoPage));
        Routing.RegisterRoute(nameof(ConsultarProductoPage), typeof(ConsultarProductoPage));

        Routing.RegisterRoute(nameof(InventarioPage), typeof(InventarioPage));

        Routing.RegisterRoute(nameof(AgregarRolPage), typeof(AgregarRolPage));
        Routing.RegisterRoute(nameof(EditarRolPage), typeof(EditarRolPage));
        Routing.RegisterRoute(nameof(ConsultarRolPage), typeof(ConsultarRolPage));

        Routing.RegisterRoute(nameof(AgregarUsuarioPage), typeof(AgregarUsuarioPage));
        Routing.RegisterRoute(nameof(EditarUsuarioPage), typeof(EditarUsuarioPage));
        Routing.RegisterRoute(nameof(ConsultarUsuarioPage), typeof(ConsultarUsuarioPage));
        Routing.RegisterRoute(nameof(ConsultarVentaPage), typeof(ConsultarVentaPage));

        // Cambiar contraseña se abre desde "Mi cuenta", no desde el menú lateral.
        Routing.RegisterRoute(nameof(CambiarContrasenaPage), typeof(CambiarContrasenaPage));
    }
}
