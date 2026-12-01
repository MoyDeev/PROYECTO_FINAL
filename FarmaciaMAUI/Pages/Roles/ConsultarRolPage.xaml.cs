using FarmaciaMAUI.ViewModels;

namespace FarmaciaMAUI.Pages.Roles;

public partial class ConsultarRolPage : ContentPage
{
    public ConsultarRolPage(RolViewModel rolViewModel)
    {
        InitializeComponent();
        BindingContext = rolViewModel;
    }
}
