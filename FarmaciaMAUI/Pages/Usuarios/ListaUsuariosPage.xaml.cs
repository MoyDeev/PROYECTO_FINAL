using FarmaciaMAUI.DTOs;
using FarmaciaMAUI.ViewModels;

namespace FarmaciaMAUI.Pages.Usuarios;

public partial class ListaUsuariosPage : ContentPage
{
    private readonly UsuarioViewModel _usuarioViewModel;

    public ListaUsuariosPage(UsuarioViewModel usuarioViewModel)
    {
        InitializeComponent();
        _usuarioViewModel = usuarioViewModel;
        BindingContext = usuarioViewModel;
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();
        await _usuarioViewModel.CargarUsuariosCommand.ExecuteAsync(null);
    }

    private async void AgregarUsuarioBtn_Clicked(object? sender, EventArgs e)
    {
        await Shell.Current.GoToAsync(nameof(AgregarUsuarioPage));
    }

    private async void ConsultarUsuarioBtn_Clicked(object? sender, EventArgs e)
    {
        if (sender is Button { BindingContext: UsuarioDto usuario })
        {
            await Shell.Current.GoToAsync($"{nameof(ConsultarUsuarioPage)}?id={usuario.IdUsuario}");
        }
    }

    private async void EditarUsuarioBtn_Clicked(object? sender, EventArgs e)
    {
        if (sender is Button { BindingContext: UsuarioDto usuario })
        {
            await Shell.Current.GoToAsync($"{nameof(EditarUsuarioPage)}?id={usuario.IdUsuario}");
        }
    }
}
