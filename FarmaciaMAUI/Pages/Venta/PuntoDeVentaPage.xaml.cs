using System.ComponentModel;
using FarmaciaMAUI.DTOs;
using FarmaciaMAUI.ViewModels;

namespace FarmaciaMAUI.Pages.Venta;

public partial class PuntoDeVentaPage : ContentPage
{
    private readonly PuntoDeVentaViewModel _viewModel;

    public PuntoDeVentaPage(PuntoDeVentaViewModel viewModel)
    {
        InitializeComponent();
        _viewModel = viewModel;
        BindingContext = viewModel;
        _viewModel.PropertyChanged += ViewModel_PropertyChanged;
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();

        if (!_viewModel.Cargado)
        {
            await _viewModel.CargarCommand.ExecuteAsync(null);
        }
    }

    // Al abrir la ventana de cobro, el cursor queda listo en el efectivo recibido.
    private void ViewModel_PropertyChanged(object? sender, PropertyChangedEventArgs e)
    {
        if (e.PropertyName == nameof(PuntoDeVentaViewModel.CobroVisible) && _viewModel.CobroVisible)
        {
            Dispatcher.Dispatch(() => EntradaEfectivo.Focus());
        }
    }

    private async void ConfirmarCobro_Completed(object? sender, EventArgs e)
    {
        await _viewModel.ConfirmarCobroCommand.ExecuteAsync(null);
    }

    private void AgregarProductoBtn_Clicked(object? sender, EventArgs e)
    {
        if (sender is Button { BindingContext: ProductoVentaDto producto })
        {
            _viewModel.AgregarProducto(producto);
        }
    }

    // Si se escribe un código de barras exacto y se confirma, se agrega directo.
    private void BuscarProducto_SearchButtonPressed(object? sender, EventArgs e)
    {
        var texto = _viewModel.TextoBusqueda?.Trim();

        if (string.IsNullOrEmpty(texto))
        {
            return;
        }

        var producto = _viewModel.Productos.FirstOrDefault(item =>
            string.Equals(item.CodigoBarras, texto, StringComparison.OrdinalIgnoreCase));

        if (producto is not null)
        {
            _viewModel.AgregarProducto(producto);
        }
    }

    private void AumentarBtn_Clicked(object? sender, EventArgs e)
    {
        if (sender is Button { BindingContext: LineaVenta linea })
        {
            _viewModel.Aumentar(linea);
        }
    }

    private void DisminuirBtn_Clicked(object? sender, EventArgs e)
    {
        if (sender is Button { BindingContext: LineaVenta linea })
        {
            _viewModel.Disminuir(linea);
        }
    }

    private void QuitarBtn_Clicked(object? sender, EventArgs e)
    {
        if (sender is Button { BindingContext: LineaVenta linea })
        {
            _viewModel.Quitar(linea);
        }
    }
}
