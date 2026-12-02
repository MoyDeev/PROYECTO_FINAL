using System.Collections.ObjectModel;
using System.Net;
using System.Text.Json;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using FarmaciaMAUI.DTOs;
using FarmaciaMAUI.Services;

namespace FarmaciaMAUI.ViewModels;

public partial class VentaViewModel : ObservableObject
{
    private readonly IVentaServicio _ventaServicio;
    private readonly IProductoServicio _productoServicio;
    private readonly IUsuarioServicio _usuarioServicio;

    public VentaViewModel(IVentaServicio ventaServicio, IProductoServicio productoServicio, IUsuarioServicio usuarioServicio)
    {
        _ventaServicio = ventaServicio;
        _productoServicio = productoServicio;
        _usuarioServicio = usuarioServicio;
    }

    [ObservableProperty]
    private List<ProductoDto> productos = new();

    [ObservableProperty]
    private List<UsuarioDto> usuarios = new();

    [ObservableProperty]
    private ProductoDto? productoSeleccionado;

    [ObservableProperty]
    private UsuarioDto? usuarioSeleccionado;

    [ObservableProperty]
    private string cantidad = "";

    [ObservableProperty]
    private string mensaje = "";

    [ObservableProperty]
    private bool ocupado;

    public ObservableCollection<ProductoVenta> Carrito { get; } = new();
    public decimal TotalEstimado => Carrito.Sum(item => item.Subtotal);

    [RelayCommand]
    private async Task CargarCatalogos()
    {
        if (Ocupado)
        {
            return;
        }

        Ocupado = true;

        try
        {
            var idProducto = ProductoSeleccionado?.IdProducto;
            var idUsuario = UsuarioSeleccionado?.IdUsuario;
            var productosActivos = await _productoServicio.ObtenerProductos();
            var usuariosActivos = await _usuarioServicio.ObtenerUsuarios();
            Productos = productosActivos.Where(producto => producto.Activo).ToList();
            Usuarios = usuariosActivos.Where(usuario => usuario.Activo).ToList();
            ProductoSeleccionado = Productos.Find(producto => producto.IdProducto == idProducto);
            UsuarioSeleccionado = Usuarios.Find(usuario => usuario.IdUsuario == idUsuario);
        }
        catch (Exception ex) when (ex is HttpRequestException or TaskCanceledException or JsonException)
        {
            Mensaje = $"No se pudieron cargar los catálogos. {ex.Message}";
        }
        finally
        {
            Ocupado = false;
        }
    }

    [RelayCommand]
    private void AgregarProducto()
    {
        if (Ocupado)
        {
            return;
        }

        if (ProductoSeleccionado is null || !int.TryParse(Cantidad, out var unidades) || unidades <= 0)
        {
            Mensaje = "Selecciona un producto e indica una cantidad entera mayor a cero.";
            return;
        }

        var existente = Carrito.FirstOrDefault(item => item.Producto.IdProducto == ProductoSeleccionado.IdProducto);
        var totalUnidades = (long)unidades + (existente?.Cantidad ?? 0);

        if (totalUnidades > int.MaxValue)
        {
            Mensaje = "La cantidad solicitada es demasiado grande.";
            return;
        }

        var nuevo = new ProductoVenta(ProductoSeleccionado, (int)totalUnidades);

        if (existente is null)
        {
            Carrito.Add(nuevo);
        }
        else
        {
            Carrito[Carrito.IndexOf(existente)] = nuevo;
        }

        Cantidad = "";
        Mensaje = "";
        OnPropertyChanged(nameof(TotalEstimado));
    }

    public void QuitarProducto(ProductoVenta producto)
    {
        if (!Ocupado)
        {
            Carrito.Remove(producto);
            OnPropertyChanged(nameof(TotalEstimado));
        }
    }

    [RelayCommand]
    private async Task ConfirmarVenta()
    {
        if (Ocupado)
        {
            return;
        }

        if (UsuarioSeleccionado is null || Carrito.Count == 0)
        {
            Mensaje = "Selecciona un usuario y agrega al menos un producto.";
            return;
        }

        var solicitud = new RegistrarVentaDto
        {
            IdUsuario = UsuarioSeleccionado.IdUsuario,
            Productos = Carrito.Select(item => new VentaProductoDto
            {
                IdProducto = item.Producto.IdProducto,
                Cantidad = item.Cantidad
            }).ToList()
        };

        Ocupado = true;
        Mensaje = "";

        try
        {
            var venta = await _ventaServicio.RegistrarVenta(solicitud);
            Carrito.Clear();
            Cantidad = "";
            OnPropertyChanged(nameof(TotalEstimado));
            Mensaje = $"Venta #{venta.IdVenta} registrada por {venta.Total:C2}.";
        }
        catch (HttpRequestException ex) when (ex.StatusCode is HttpStatusCode.BadRequest or HttpStatusCode.Conflict)
        {
            Mensaje = ex.Message;
        }
        catch (Exception ex) when (ex is HttpRequestException or TaskCanceledException or JsonException)
        {
            Mensaje = "No se pudo confirmar el resultado. Revisa el historial antes de volver a registrar la venta.";
        }
        finally
        {
            Ocupado = false;
        }
    }
}

public class ProductoVenta
{
    public ProductoVenta(ProductoDto producto, int cantidad)
    {
        Producto = producto;
        Cantidad = cantidad;
    }

    public ProductoDto Producto { get; }
    public int Cantidad { get; }
    public decimal Subtotal => Cantidad * Producto.PrecioVenta;
}
