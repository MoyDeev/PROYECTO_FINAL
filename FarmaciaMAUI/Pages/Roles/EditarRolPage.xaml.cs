using FarmaciaMAUI.ViewModels;

namespace FarmaciaMAUI.Pages.Roles;

public partial class EditarRolPage : ContentPage
{
    public EditarRolPage(RolViewModel rolViewModel)
    {
        InitializeComponent();
        BindingContext = rolViewModel;
    }

    private async void CancelarBtn_Clicked(object? sender, EventArgs e)
    {
        await Shell.Current.GoToAsync("..");
    }
}
