using System.Collections.ObjectModel;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using FarmaciaMAUI.DTOs;
using FarmaciaMAUI.Services;
using Microsoft.Extensions.Logging;

namespace FarmaciaMAUI.ViewModels;

[QueryProperty(nameof(IdRol), "id")]
public partial class RolViewModel : ObservableObject
{
    private readonly IRolServicio _rolServicio;
    private readonly ILogger<RolViewModel> _logger;

    public ObservableCollection<RolDto> ListaRoles { get; } = new();

    public RolViewModel(IRolServicio rolServicio, ILogger<RolViewModel> logger)
    {
        _rolServicio = rolServicio;
        _logger = logger;
    }

    [ObservableProperty]
    private string nombreRol = string.Empty;

    [ObservableProperty]
    private int idRol;

    [ObservableProperty]
    private bool ocupado;

    public bool EsEdicion => IdRol > 0;

    partial void OnIdRolChanged(int value)
    {
        OnPropertyChanged(nameof(EsEdicion));

        if (value > 0)
        {
            // La propia command captura y muestra cualquier error al usuario.
            _ = ObtenerRolPorIdCommand.ExecuteAsync(value);
        }
    }

    // Cargar la lista completa de roles
    [RelayCommand(AllowConcurrentExecutions = false)]
    public async Task CargarRoles()
    {
        try
        {
            Ocupado = true;
            _logger.LogInformation("Consultando roles...");

            var rolesApi = await _rolServicio.ObtenerRoles();

            ListaRoles.Clear();
            foreach (var rol in rolesApi)
            {
                ListaRoles.Add(rol);
            }

            _logger.LogInformation("Se cargaron {Cantidad} roles.", ListaRoles.Count);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error al obtener los roles.");
            await MostrarErrorAsync("No se pudo cargar la lista de roles.", ex);
        }
        finally
        {
            Ocupado = false;
        }
    }

    // Cargar un rol por su identificador
    [RelayCommand(AllowConcurrentExecutions = false)]
    private async Task ObtenerRolPorId(int id)
    {
        try
        {
            Ocupado = true;
            var rol = await _rolServicio.ObtenerRolPorId(id);

            if (rol is null)
            {
                await Shell.Current.DisplayAlertAsync(
                    "Aviso", $"No existe el rol con id {id}.", "OK");
                return;
            }

            IdRol = rol.IdRol;
            NombreRol = rol.NombreRol;

            _logger.LogInformation("Rol {Id} cargado: {Nombre}", rol.IdRol, rol.NombreRol);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error al consultar el rol {Id}", id);
            await MostrarErrorAsync("No se pudo consultar el rol.", ex);
        }
        finally
        {
            Ocupado = false;
        }
    }

    // Guardar un rol nuevo
    [RelayCommand(AllowConcurrentExecutions = false)]
    private async Task AgregarRol()
    {
        if (!await ValidarFormulario())
        {
            return;
        }

        try
        {
            Ocupado = true;
            var rol = new RolDto
            {
                NombreRol = NombreRol.Trim()
            };

            await _rolServicio.AgregarRol(rol);
            LimpiarFormulario();

            _logger.LogInformation("Rol {Nombre} creado.", rol.NombreRol);
            await Shell.Current.DisplayAlertAsync("Éxito", "Rol guardado correctamente.", "OK");
            await Shell.Current.GoToAsync("..");
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error al guardar el rol.");
            await MostrarErrorAsync("No se pudo guardar el rol.", ex);
        }
        finally
        {
            Ocupado = false;
        }
    }

    // Actualizar un rol existente
    [RelayCommand(AllowConcurrentExecutions = false)]
    private async Task EditarRol()
    {
        if (IdRol <= 0)
        {
            await Shell.Current.DisplayAlertAsync("Aviso", "Selecciona un rol de la lista.", "OK");
            return;
        }

        if (!await ValidarFormulario())
        {
            return;
        }

        try
        {
            Ocupado = true;
            var rol = new RolDto
            {
                IdRol = IdRol,
                NombreRol = NombreRol.Trim()
            };

            await _rolServicio.EditarRol(rol);

            _logger.LogInformation("Rol {Id} actualizado.", IdRol);
            await Shell.Current.DisplayAlertAsync("Éxito", "Rol actualizado correctamente.", "OK");
            await Shell.Current.GoToAsync("..");
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error al actualizar el rol {Id}", IdRol);
            await MostrarErrorAsync("No se pudo actualizar el rol.", ex);
        }
        finally
        {
            Ocupado = false;
        }
    }

    // Eliminar un rol
    [RelayCommand(AllowConcurrentExecutions = false)]
    private async Task EliminarRol()
    {
        if (IdRol <= 0)
        {
            return;
        }

        var confirmar = await Shell.Current.DisplayAlertAsync(
            "Eliminar rol",
            "¿Deseas eliminar este rol? Esta acción no se puede deshacer.",
            "Eliminar",
            "Cancelar");

        if (!confirmar)
        {
            return;
        }

        try
        {
            Ocupado = true;
            await _rolServicio.EliminarRol(IdRol);

            _logger.LogInformation("Rol {Id} eliminado.", IdRol);
            await Shell.Current.DisplayAlertAsync("Éxito", "Rol eliminado correctamente.", "OK");
            await Shell.Current.GoToAsync("..");
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error al eliminar el rol {Id}", IdRol);
            await MostrarErrorAsync("No se pudo eliminar el rol.", ex);
        }
        finally
        {
            Ocupado = false;
        }
    }

    // Validar los datos del formulario
    private async Task<bool> ValidarFormulario()
    {
        if (!string.IsNullOrWhiteSpace(NombreRol))
        {
            return true;
        }

        await Shell.Current.DisplayAlertAsync("Aviso", "El nombre del rol es obligatorio.", "OK");
        return false;
    }

    // Mostrar el mensaje de error al usuario
    private static async Task MostrarErrorAsync(string titulo, Exception ex)
    {
        await Shell.Current.DisplayAlertAsync(titulo, ex.Message, "OK");
    }

    // Limpiar los campos del formulario
    private void LimpiarFormulario()
    {
        NombreRol = string.Empty;
    }
}
