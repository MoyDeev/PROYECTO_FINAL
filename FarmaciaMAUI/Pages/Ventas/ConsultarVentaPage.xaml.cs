using FarmaciaMAUI.ViewModels;

namespace FarmaciaMAUI.Pages.Ventas;

public partial class ConsultarVentaPage : ContentPage, IQueryAttributable
{
    private readonly HistorialVentasViewModel _viewModel;

    public ConsultarVentaPage(HistorialVentasViewModel viewModel)
    {
        InitializeComponent();
        _viewModel = viewModel;
        BindingContext = viewModel;
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();
        await _viewModel.CargarDetalleCommand.ExecuteAsync(_id);
    }

    public void ApplyQueryAttributes(IDictionary<string, object> query)
    {
        if (query.TryGetValue("id", out var valor) && valor is int id)
        {
            _id = id;
        }
    }

    private int _id;
}
