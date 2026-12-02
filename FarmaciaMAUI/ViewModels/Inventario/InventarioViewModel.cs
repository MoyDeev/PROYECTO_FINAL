using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using FarmaciaMAUI.DTOs;
using FarmaciaMAUI.Services;

namespace FarmaciaMAUI.ViewModels;

public partial class InventarioViewModel(
    ILoteServicio loteServicio,
    IProductoServicio productoServicio,
    SesionActual sesionActual) : ObservableObject
{
    private List<LoteDto> todosLosLotes = [];

    // Solo el administrador puede registrar entradas de inventario.
    public bool EsAdministrador => sesionActual.EsAdministrador;

    [ObservableProperty] public partial bool Ocupado { get; set; }
    [ObservableProperty] public partial string Mensaje { get; set; } = string.Empty;
    [ObservableProperty] public partial List<ProductoDto> Productos { get; set; } = [];
    [ObservableProperty] public partial List<ProductoDto> ProductosActivos { get; set; } = [];
    [ObservableProperty] public partial ProductoDto? ProductoEntrada { get; set; }
    [ObservableProperty] public partial ProductoDto? ProductoFiltro { get; set; }
    [ObservableProperty] public partial string NumeroLote { get; set; } = string.Empty;
    [ObservableProperty] public partial string Cantidad { get; set; } = string.Empty;
    [ObservableProperty] public partial DateTime FechaEntrada { get; set; } = DateTime.Today;
    [ObservableProperty] public partial DateTime FechaCaducidad { get; set; } = DateTime.Today;
    [ObservableProperty] public partial List<LoteDto> Lotes { get; set; } = [];
    [ObservableProperty] public partial string Resumen { get; set; } = string.Empty;

    [RelayCommand]
    private async Task Actualizar()
    {
        if (Ocupado)
        {
            return;
        }

        Ocupado = true;
        Mensaje = string.Empty;

        try
        {
            var productos = await productoServicio.ObtenerProductos();
            var lotes = await loteServicio.ObtenerLotes();

            var idEntrada = ProductoEntrada?.IdProducto;
            var idFiltro = ProductoFiltro?.IdProducto;
            Productos = productos;
            ProductosActivos = productos.Where(producto => producto.Activo).ToList();
            ProductoEntrada = ProductosActivos.Find(producto => producto.IdProducto == idEntrada);
            todosLosLotes = lotes;
            ProductoFiltro = productos.Find(producto => producto.IdProducto == idFiltro);
            FiltrarLotes();
        }
        catch (Exception ex) when (ex is HttpRequestException or TaskCanceledException or System.Text.Json.JsonException)
        {
            Mensaje = $"No se pudo actualizar el inventario. {ex.Message}";
        }
        finally
        {
            Ocupado = false;
        }
    }

    [RelayCommand]
    private async Task Registrar()
    {
        if (Ocupado)
        {
            return;
        }

        if (ProductoEntrada is null || string.IsNullOrWhiteSpace(NumeroLote) ||
            !int.TryParse(Cantidad, out var cantidad) || cantidad <= 0)
        {
            Mensaje = "Selecciona un producto e indica el número de lote y una cantidad entera positiva.";
            return;
        }

        var entrada = new RegistrarLoteDto(ProductoEntrada.IdProducto, NumeroLote,
            DateOnly.FromDateTime(FechaEntrada), DateOnly.FromDateTime(FechaCaducidad), cantidad);

        Ocupado = true;
        Mensaje = string.Empty;

        try
        {
            var lote = await loteServicio.RegistrarLote(entrada);
            NumeroLote = string.Empty;
            Cantidad = string.Empty;

            todosLosLotes.Add(lote);
            todosLosLotes = todosLosLotes.OrderBy(item => item.NombreProducto)
                .ThenBy(item => item.FechaCaducidad).ThenBy(item => item.IdLote).ToList();
            ProductoFiltro = Productos.Find(producto => producto.IdProducto == lote.IdProducto);
            FiltrarLotes();
            Mensaje = "Lote registrado.";
        }
        catch (Exception ex) when (ex is HttpRequestException or TaskCanceledException or System.Text.Json.JsonException)
        {
            Mensaje = $"No se confirmó el registro. {ex.Message} Actualiza el inventario para comprobarlo.";
        }
        finally
        {
            Ocupado = false;
        }
    }

    [RelayCommand]
    private void MostrarTodos() => ProductoFiltro = null;

    partial void OnProductoFiltroChanged(ProductoDto? value) => FiltrarLotes();

    private void FiltrarLotes()
    {
        Lotes = ProductoFiltro is null
            ? todosLosLotes
            : todosLosLotes.Where(lote => lote.IdProducto == ProductoFiltro.IdProducto).ToList();

        Resumen = ProductoFiltro is null
            ? $"{Lotes.Count} lotes"
            : $"{Lotes.Sum(lote => (long)lote.CantidadDisponible)} en existencia · " +
              $"{Lotes.Sum(lote => (long)lote.CantidadVendible)} vendibles · " +
              $"{Lotes.Where(lote => lote.Vencido).Sum(lote => (long)lote.CantidadDisponible)} vencidas";
    }
}
