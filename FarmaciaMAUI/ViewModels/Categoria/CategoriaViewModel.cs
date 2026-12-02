using System.Collections.ObjectModel;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using FarmaciaMAUI.DTOs;
using FarmaciaMAUI.Services;
using Microsoft.Extensions.Logging;

namespace FarmaciaMAUI.ViewModels;

[QueryProperty(nameof(IdCategoria), "id")]
public partial class CategoriaViewModel : ObservableObject
{
    private readonly ICategoriaServicio _categoriaServicio;
    private readonly ILogger<CategoriaViewModel> _logger;

    public ObservableCollection<CategoriaDto> ListaCategorias { get; } = new();

    public CategoriaViewModel(
        ICategoriaServicio categoriaServicio,
        SesionActual sesionActual,
        ILogger<CategoriaViewModel> logger)
    {
        _categoriaServicio = categoriaServicio;
        _logger = logger;
        EsAdministrador = sesionActual.EsAdministrador;
    }

    // Solo el administrador puede crear, editar o eliminar.
    public bool EsAdministrador { get; }

    [ObservableProperty]
    private string nombreCategoria = string.Empty;

    [ObservableProperty]
    private string descripcion = string.Empty;

    [ObservableProperty]
    private bool activo = true;

    [ObservableProperty]
    private int idCategoria;

    [ObservableProperty]
    private bool ocupado;

    public bool EsEdicion => IdCategoria > 0;

    partial void OnIdCategoriaChanged(int value)
    {
        OnPropertyChanged(nameof(EsEdicion));

        if (value > 0)
        {
            // La propia command captura y muestra cualquier error al usuario.
            _ = ObtenerCategoriaPorIdCommand.ExecuteAsync(value);
        }
    }

    [RelayCommand(AllowConcurrentExecutions = false)]
    public async Task CargarCategorias()
    {
        try
        {
            Ocupado = true;
            _logger.LogInformation("Consultando categorías...");

            var categoriasApi = await _categoriaServicio.ObtenerCategorias();

            ListaCategorias.Clear();
            foreach (var categoria in categoriasApi)
            {
                ListaCategorias.Add(categoria);
            }

            _logger.LogInformation("Se cargaron {Cantidad} categorías.", ListaCategorias.Count);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error al obtener las categorías.");
            await MostrarErrorAsync("No se pudo cargar la lista de categorías.", ex);
        }
        finally
        {
            Ocupado = false;
        }
    }

    [RelayCommand(AllowConcurrentExecutions = false)]
    private async Task ObtenerCategoriaPorId(int id)
    {
        try
        {
            Ocupado = true;
            var categoria = await _categoriaServicio.ObtenerCategoriaPorId(id);

            if (categoria is null)
            {
                await Shell.Current.DisplayAlertAsync(
                    "Aviso", $"No existe la categoría con id {id}.", "OK");
                return;
            }

            IdCategoria = categoria.IdCategoria;
            NombreCategoria = categoria.NombreCategoria;
            Descripcion = categoria.Descripcion ?? string.Empty;
            Activo = categoria.Activo;

            _logger.LogInformation("Categoría {Id} cargada: {Nombre}", categoria.IdCategoria, categoria.NombreCategoria);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error al consultar la categoría {Id}", id);
            await MostrarErrorAsync("No se pudo consultar la categoría.", ex);
        }
        finally
        {
            Ocupado = false;
        }
    }

    [RelayCommand(AllowConcurrentExecutions = false)]
    private async Task AgregarCategoria()
    {
        if (!await ValidarFormulario())
        {
            return;
        }

        try
        {
            Ocupado = true;
            var categoria = new CategoriaDto
            {
                NombreCategoria = NombreCategoria.Trim(),
                Descripcion = string.IsNullOrWhiteSpace(Descripcion) ? null : Descripcion.Trim(),
                Activo = Activo
            };

            await _categoriaServicio.AgregarCategoria(categoria);
            LimpiarFormulario();

            _logger.LogInformation("Categoría {Nombre} creada.", categoria.NombreCategoria);
            await Shell.Current.DisplayAlertAsync("Éxito", "Categoría guardada correctamente.", "OK");
            await Shell.Current.GoToAsync("..");
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error al guardar la categoría.");
            await MostrarErrorAsync("No se pudo guardar la categoría.", ex);
        }
        finally
        {
            Ocupado = false;
        }
    }

    [RelayCommand(AllowConcurrentExecutions = false)]
    private async Task EditarCategoria()
    {
        if (IdCategoria <= 0)
        {
            await Shell.Current.DisplayAlertAsync("Aviso", "Selecciona una categoría de la lista.", "OK");
            return;
        }

        if (!await ValidarFormulario())
        {
            return;
        }

        try
        {
            Ocupado = true;
            var categoria = new CategoriaDto
            {
                IdCategoria = IdCategoria,
                NombreCategoria = NombreCategoria.Trim(),
                Descripcion = string.IsNullOrWhiteSpace(Descripcion) ? null : Descripcion.Trim(),
                Activo = Activo
            };

            await _categoriaServicio.EditarCategoria(categoria);

            _logger.LogInformation("Categoría {Id} actualizada.", IdCategoria);
            await Shell.Current.DisplayAlertAsync("Éxito", "Categoría actualizada correctamente.", "OK");
            await Shell.Current.GoToAsync("..");
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error al actualizar la categoría {Id}", IdCategoria);
            await MostrarErrorAsync("No se pudo actualizar la categoría.", ex);
        }
        finally
        {
            Ocupado = false;
        }
    }

    [RelayCommand(AllowConcurrentExecutions = false)]
    private async Task EliminarCategoria()
    {
        if (IdCategoria <= 0)
        {
            return;
        }

        var confirmar = await Shell.Current.DisplayAlertAsync(
            "Eliminar categoría",
            "¿Deseas eliminar esta categoría? Esta acción no se puede deshacer.",
            "Eliminar",
            "Cancelar");

        if (!confirmar)
        {
            return;
        }

        try
        {
            Ocupado = true;
            await _categoriaServicio.EliminarCategoria(IdCategoria);

            _logger.LogInformation("Categoría {Id} eliminada.", IdCategoria);
            await Shell.Current.DisplayAlertAsync("Éxito", "Categoría eliminada correctamente.", "OK");
            await Shell.Current.GoToAsync("..");
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error al eliminar la categoría {Id}", IdCategoria);
            await MostrarErrorAsync("No se pudo eliminar la categoría.", ex);
        }
        finally
        {
            Ocupado = false;
        }
    }

    private async Task<bool> ValidarFormulario()
    {
        if (!string.IsNullOrWhiteSpace(NombreCategoria))
        {
            return true;
        }

        await Shell.Current.DisplayAlertAsync("Aviso", "El nombre de la categoría es obligatorio.", "OK");
        return false;
    }

    private static async Task MostrarErrorAsync(string titulo, Exception ex)
    {
        await Shell.Current.DisplayAlertAsync(titulo, ex.Message, "OK");
    }

    private void LimpiarFormulario()
    {
        NombreCategoria = string.Empty;
        Descripcion = string.Empty;
        Activo = true;
    }
}
