using System.Collections.ObjectModel;
using System.Globalization;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using FarmaciaMAUI.DTOs;
using FarmaciaMAUI.Services;
using Microsoft.Extensions.Logging;

namespace FarmaciaMAUI.ViewModels;

[QueryProperty(nameof(IdProducto), "id")]
public partial class ProductoViewModel : FormularioProductoViewModel
{
    private readonly IProductoServicio _productoServicio;
    private readonly ICategoriaServicio _categoriaServicio;
    private readonly ILogger<ProductoViewModel> _logger;

    private List<CategoriaDto> _categorias = new();

    public ObservableCollection<ProductoDto> ListaProductos { get; } = new();
    public ObservableCollection<string> Categorias { get; } = new();

    public ProductoViewModel(
        IProductoServicio productoServicio,
        ICategoriaServicio categoriaServicio,
        SesionActual sesionActual,
        ILogger<ProductoViewModel> logger)
    {
        _productoServicio = productoServicio;
        _categoriaServicio = categoriaServicio;
        _logger = logger;
        EsAdministrador = sesionActual.EsAdministrador;
    }

    // Solo el administrador puede crear, editar o eliminar.
    public bool EsAdministrador { get; }

    [ObservableProperty]
    private int idProducto;

    [ObservableProperty]
    private string nombreCategoria = string.Empty;

    [ObservableProperty]
    private bool activo = true;

    [ObservableProperty]
    private string? categoriaSeleccionada;

    [ObservableProperty]
    private bool ocupado;

    public bool EsEdicion => IdProducto > 0;

    partial void OnIdProductoChanged(int value)
    {
        OnPropertyChanged(nameof(EsEdicion));

        if (value > 0)
        {
            // La propia command captura y muestra cualquier error al usuario.
            _ = ObtenerProductoPorIdCommand.ExecuteAsync(value);
        }
    }

    partial void OnCategoriaSeleccionadaChanged(string? value)
    {
        IdCategoria = _categorias.FirstOrDefault(c => c.NombreCategoria == value)?.IdCategoria ?? 0;
    }

    [RelayCommand(AllowConcurrentExecutions = false)]
    public async Task CargarProductos()
    {
        try
        {
            Ocupado = true;
            _logger.LogInformation("Consultando productos...");

            var productosApi = await _productoServicio.ObtenerProductos();

            ListaProductos.Clear();
            foreach (var producto in productosApi)
            {
                ListaProductos.Add(producto);
            }

            _logger.LogInformation("Se cargaron {Cantidad} productos.", ListaProductos.Count);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error al obtener los productos.");
            await MostrarErrorAsync("No se pudo cargar la lista de productos.", ex);
        }
        finally
        {
            Ocupado = false;
        }
    }

    [RelayCommand(AllowConcurrentExecutions = false)]
    public async Task CargarCategorias()
    {
        try
        {
            Ocupado = true;
            _categorias = await _categoriaServicio.ObtenerCategorias();

            Categorias.Clear();
            foreach (var categoria in _categorias)
            {
                Categorias.Add(categoria.NombreCategoria);
            }

            CategoriaSeleccionada = _categorias
                .FirstOrDefault(c => c.IdCategoria == IdCategoria)?.NombreCategoria;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error al obtener las categorías para el selector.");
            await MostrarErrorAsync("No se pudo cargar las categorías.", ex);
        }
        finally
        {
            Ocupado = false;
        }
    }

    [RelayCommand(AllowConcurrentExecutions = false)]
    private async Task ObtenerProductoPorId(int id)
    {
        try
        {
            Ocupado = true;
            var producto = await _productoServicio.ObtenerProductoPorId(id);

            if (producto is null)
            {
                await Shell.Current.DisplayAlertAsync(
                    "Aviso", $"No existe el producto con id {id}.", "OK");
                return;
            }

            IdProducto = producto.IdProducto;
            IdCategoria = producto.IdCategoria;
            NombreCategoria = producto.NombreCategoria;
            CodigoBarras = producto.CodigoBarras;
            Nombre = producto.Nombre;
            Presentacion = producto.Presentacion;
            PrecioVenta = producto.PrecioVenta.ToString(CultureInfo.CurrentCulture);
            Activo = producto.Activo;

            _logger.LogInformation("Producto {Id} cargado: {Nombre}", producto.IdProducto, producto.Nombre);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error al consultar el producto {Id}", id);
            await MostrarErrorAsync("No se pudo consultar el producto.", ex);
        }
        finally
        {
            Ocupado = false;
        }
    }

    [RelayCommand(AllowConcurrentExecutions = false)]
    private async Task AgregarProducto()
    {
        if (!await ValidarFormulario())
        {
            return;
        }

        try
        {
            Ocupado = true;
            var producto = CrearProducto();

            await _productoServicio.AgregarProducto(producto);
            LimpiarFormulario();

            _logger.LogInformation("Producto {Nombre} creado.", producto.Nombre);
            await Shell.Current.DisplayAlertAsync("Éxito", "Producto guardado correctamente.", "OK");
            await Shell.Current.GoToAsync("..");
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error al guardar el producto.");
            await MostrarErrorAsync("No se pudo guardar el producto.", ex);
        }
        finally
        {
            Ocupado = false;
        }
    }

    [RelayCommand(AllowConcurrentExecutions = false)]
    private async Task EditarProducto()
    {
        if (IdProducto <= 0)
        {
            await Shell.Current.DisplayAlertAsync("Aviso", "Selecciona un producto de la lista.", "OK");
            return;
        }

        if (!await ValidarFormulario())
        {
            return;
        }

        try
        {
            Ocupado = true;
            var producto = CrearProducto();
            producto.IdProducto = IdProducto;

            await _productoServicio.EditarProducto(producto);

            _logger.LogInformation("Producto {Id} actualizado.", IdProducto);
            await Shell.Current.DisplayAlertAsync("Éxito", "Producto actualizado correctamente.", "OK");
            await Shell.Current.GoToAsync("..");
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error al actualizar el producto {Id}", IdProducto);
            await MostrarErrorAsync("No se pudo actualizar el producto.", ex);
        }
        finally
        {
            Ocupado = false;
        }
    }

    [RelayCommand(AllowConcurrentExecutions = false)]
    private async Task EliminarProducto()
    {
        if (IdProducto <= 0)
        {
            return;
        }

        var confirmar = await Shell.Current.DisplayAlertAsync(
            "Eliminar producto",
            "¿Deseas eliminar este producto? Esta acción no se puede deshacer.",
            "Eliminar",
            "Cancelar");

        if (!confirmar)
        {
            return;
        }

        try
        {
            Ocupado = true;
            await _productoServicio.EliminarProducto(IdProducto);

            _logger.LogInformation("Producto {Id} eliminado.", IdProducto);
            await Shell.Current.DisplayAlertAsync("Éxito", "Producto eliminado correctamente.", "OK");
            await Shell.Current.GoToAsync("..");
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error al eliminar el producto {Id}", IdProducto);
            await MostrarErrorAsync("No se pudo eliminar el producto.", ex);
        }
        finally
        {
            Ocupado = false;
        }
    }

    private ProductoDto CrearProducto() => new()
    {
        IdCategoria = IdCategoria,
        CodigoBarras = CodigoBarras.Trim(),
        Nombre = Nombre.Trim(),
        Presentacion = Presentacion.Trim(),
        PrecioVenta = ObtenerPrecioVenta(),
        Activo = Activo
    };

    private async Task<bool> ValidarFormulario()
    {
        ValidateAllProperties();
        if (!HasErrors)
        {
            return true;
        }

        var mensajes = string.Join("\n", GetErrors().Select(error => error.ErrorMessage));
        await Shell.Current.DisplayAlertAsync("Revisa el producto", mensajes, "OK");
        return false;
    }

    private static async Task MostrarErrorAsync(string titulo, Exception ex)
    {
        await Shell.Current.DisplayAlertAsync(titulo, ex.Message, "OK");
    }

    private void LimpiarFormulario()
    {
        IdCategoria = 0;
        NombreCategoria = string.Empty;
        CodigoBarras = string.Empty;
        Nombre = string.Empty;
        Presentacion = string.Empty;
        PrecioVenta = "0";
        Activo = true;
        CategoriaSeleccionada = null;
    }
}
