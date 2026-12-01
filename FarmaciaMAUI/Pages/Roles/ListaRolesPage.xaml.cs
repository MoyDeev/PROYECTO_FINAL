using FarmaciaMAUI.DTOs;
using FarmaciaMAUI.ViewModels;

namespace FarmaciaMAUI.Pages.Roles;

public partial class ListaRolesPage : ContentPage
{
    private readonly RolViewModel _rolViewModel;

    public ListaRolesPage(RolViewModel rolViewModel)
    {
        InitializeComponent();
        _rolViewModel = rolViewModel;
        BindingContext = rolViewModel;
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();
        await _rolViewModel.CargarRolesCommand.ExecuteAsync(null);
    }

    private async void AgregarRolBtn_Clicked(object? sender, EventArgs e)
    {
        await Shell.Current.GoToAsync(nameof(AgregarRolPage));
    }

    private async void ConsultarRolBtn_Clicked(object? sender, EventArgs e)
    {
        if (sender is Button { BindingContext: RolDto rol })
        {
            await Shell.Current.GoToAsync($"{nameof(ConsultarRolPage)}?id={rol.IdRol}");
        }
    }

    private async void EditarRolBtn_Clicked(object? sender, EventArgs e)
    {
        if (sender is Button { BindingContext: RolDto rol })
        {
            await Shell.Current.GoToAsync($"{nameof(EditarRolPage)}?id={rol.IdRol}");
        }
    }
}
