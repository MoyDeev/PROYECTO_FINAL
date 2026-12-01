using FarmaciaMAUI.ViewModels;

namespace FarmaciaMAUI.Pages.Usuarios;

public partial class ConsultarUsuarioPage : ContentPage
{
    public ConsultarUsuarioPage(UsuarioViewModel usuarioViewModel)
    {
        InitializeComponent();
        BindingContext = usuarioViewModel;
    }
}
