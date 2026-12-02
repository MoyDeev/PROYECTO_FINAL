using System.Collections.ObjectModel;
using System.Globalization;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using FarmaciaMAUI.DTOs;
using FarmaciaMAUI.Services;

namespace FarmaciaMAUI.ViewModels;

// Línea del carrito del punto de venta.
public partial class LineaVenta(ProductoVentaDto producto, int cantidad) : ObservableObject
{
    public ProductoVentaDto Producto { get; } = producto;
    public int IdProducto => Producto.IdProducto;
    public string Nombre => Producto.Nombre;
    public string Presentacion => Producto.Presentacion;
    public decimal PrecioVenta => Producto.PrecioVenta;
    public int ExistenciaVendible => Producto.ExistenciaVendible;

    [ObservableProperty] public partial int Cantidad { get; set; } = cantidad;

    public decimal Subtotal => Cantidad * PrecioVenta;

    partial void OnCantidadChanged(int value) => OnPropertyChanged(nameof(Subtotal));
}

public partial class PuntoDeVentaViewModel(
    IVentaServicio ventaServicio,
    SesionActual sesionActual) : ObservableObject
{
    private List<ProductoVentaDto> todosLosProductos = [];

    [ObservableProperty] public partial bool Ocupado { get; set; }
    [ObservableProperty] public partial bool Cargado { get; set; }
    [ObservableProperty] public partial string Mensaje { get; set; } = string.Empty;
    [ObservableProperty] public partial string TextoBusqueda { get; set; } = string.Empty;
    [ObservableProperty] public partial List<ProductoVentaDto> Productos { get; set; } = [];
    [ObservableProperty] public partial decimal Total { get; set; }
    [ObservableProperty] public partial int Articulos { get; set; }

    public ObservableCollection<LineaVenta> Carrito { get; } = [];

    public string Cajero => sesionActual.EstaIniciada ? sesionActual.Nombre : "Sin sesión";

    partial void OnTextoBusquedaChanged(string value) => FiltrarProductos();

    // Carga el catálogo vendible al entrar al punto de venta.
    [RelayCommand]
    private async Task Cargar()
    {
        if (Ocupado)
        {
            return;
        }

        Ocupado = true;
        Mensaje = string.Empty;

        try
        {
            todosLosProductos = await ventaServicio.ObtenerProductos();
            FiltrarProductos();
            Cargado = true;
        }
        catch (Exception ex) when (ex is HttpRequestException or TaskCanceledException or System.Text.Json.JsonException)
        {
            Mensaje = $"No se pudo cargar el catálogo. {ex.Message}";
        }
        finally
        {
            Ocupado = false;
        }
    }

    // Agrega un producto al carrito o incrementa su cantidad.
    public void AgregarProducto(ProductoVentaDto producto)
    {
        if (Ocupado)
        {
            return;
        }

        if (producto.ExistenciaVendible <= 0)
        {
            Mensaje = $"'{producto.Nombre}' no tiene existencia vendible.";
            return;
        }

        var linea = Carrito.FirstOrDefault(item => item.IdProducto == producto.IdProducto);

        if (linea is null)
        {
            Carrito.Add(new LineaVenta(producto, 1));
        }
        else if (linea.Cantidad < linea.ExistenciaVendible)
        {
            linea.Cantidad++;
        }
        else
        {
            Mensaje = $"No hay más existencia de '{producto.Nombre}'.";
            return;
        }

        Mensaje = string.Empty;
        Recalcular();
    }

    // Aumenta la cantidad de una línea sin superar la existencia vendible.
    public void Aumentar(LineaVenta linea)
    {
        if (linea.Cantidad >= linea.ExistenciaVendible)
        {
            Mensaje = $"No hay más existencia de '{linea.Nombre}'.";
            return;
        }

        linea.Cantidad++;
        Mensaje = string.Empty;
        Recalcular();
    }

    // Disminuye la cantidad; si llega a cero se quita del carrito.
    public void Disminuir(LineaVenta linea)
    {
        if (linea.Cantidad > 1)
        {
            linea.Cantidad--;
        }
        else
        {
            Carrito.Remove(linea);
        }

        Mensaje = string.Empty;
        Recalcular();
    }

    public void Quitar(LineaVenta linea)
    {
        Carrito.Remove(linea);
        Mensaje = string.Empty;
        Recalcular();
    }

    [RelayCommand]
    private void Limpiar()
    {
        Carrito.Clear();
        Mensaje = string.Empty;
        Recalcular();
    }

    // Registra la venta en la API y actualiza las existencias.
    [RelayCommand]
    private async Task Cobrar()
    {
        if (Ocupado)
        {
            return;
        }

        if (!sesionActual.EstaIniciada)
        {
            Mensaje = "La sesión terminó. Vuelve a iniciar sesión.";
            return;
        }

        if (Carrito.Count == 0)
        {
            Mensaje = "Agrega al menos un producto a la venta.";
            return;
        }

        var detalles = Carrito
            .Select(linea => new DetalleVentaEntradaDto(linea.IdProducto, linea.Cantidad))
            .ToList();

        Ocupado = true;
        Mensaje = string.Empty;

        try
        {
            var venta = await ventaServicio.RegistrarVenta(
                new RegistrarVentaDto(sesionActual.IdUsuario, detalles));

            Carrito.Clear();
            Recalcular();
            Mensaje = $"Venta {venta.IdVenta} registrada. Total: {FormatearMoneda(venta.Total)}";

            try
            {
                todosLosProductos = await ventaServicio.ObtenerProductos();
                FiltrarProductos();
            }
            catch (Exception ex) when (ex is HttpRequestException or TaskCanceledException or System.Text.Json.JsonException)
            {
                Mensaje += " No se pudo actualizar el catálogo; presiona Actualizar.";
            }
        }
        catch (Exception ex) when (ex is HttpRequestException or TaskCanceledException or System.Text.Json.JsonException)
        {
            Mensaje = $"No se pudo registrar la venta. {ex.Message}";
        }
        finally
        {
            Ocupado = false;
        }
    }

    private void FiltrarProductos()
    {
        var texto = TextoBusqueda?.Trim() ?? string.Empty;

        Productos = texto.Length == 0
            ? todosLosProductos
            : todosLosProductos
                .Where(producto =>
                    producto.Nombre.Contains(texto, StringComparison.OrdinalIgnoreCase) ||
                    producto.CodigoBarras.Contains(texto, StringComparison.OrdinalIgnoreCase))
                .ToList();
    }

    private void Recalcular()
    {
        Total = Carrito.Sum(linea => linea.Subtotal);
        Articulos = Carrito.Sum(linea => linea.Cantidad);
    }

    public static string FormatearMoneda(decimal valor) =>
        valor.ToString("C2", CultureInfo.GetCultureInfo("es-MX"));
}
