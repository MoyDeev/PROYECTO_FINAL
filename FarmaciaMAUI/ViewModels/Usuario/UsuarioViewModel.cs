using System.Collections.ObjectModel;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using FarmaciaMAUI.DTOs;
using FarmaciaMAUI.Services;
using Microsoft.Extensions.Logging;

namespace FarmaciaMAUI.ViewModels;

[QueryProperty(nameof(IdUsuario), "id")]
public partial class UsuarioViewModel : ObservableObject
{
    private readonly IUsuarioServicio _usuarioServicio;
    private readonly IRolServicio _rolServicio;
    private readonly ILogger<UsuarioViewModel> _logger;

    private List<RolDto> _roles = new();

    public ObservableCollection<UsuarioDto> ListaUsuarios { get; } = new();
    public ObservableCollection<string> Roles { get; } = new();

    public UsuarioViewModel(
        IUsuarioServicio usuarioServicio,
        IRolServicio rolServicio,
        ILogger<UsuarioViewModel> logger)
    {
        _usuarioServicio = usuarioServicio;
        _rolServicio = rolServicio;
        _logger = logger;
    }

    [ObservableProperty]
    private int idUsuario;

    [ObservableProperty]
    private int idRol;

    [ObservableProperty]
    private string nombreRol = string.Empty;

    [ObservableProperty]
    private string nombre = string.Empty;

    [ObservableProperty]
    private string nombreUsuario = string.Empty;

    [ObservableProperty]
    private string correo = string.Empty;

    [ObservableProperty]
    private string password = string.Empty;

    [ObservableProperty]
    private bool activo = true;

    [ObservableProperty]
    private DateTime fechaRegistro;

    [ObservableProperty]
    private string? rolSeleccionado;

    [ObservableProperty]
    private bool ocupado;

    public bool EsEdicion => IdUsuario > 0;

    partial void OnIdUsuarioChanged(int value)
    {
        OnPropertyChanged(nameof(EsEdicion));

        if (value > 0)
        {
            // La propia command captura y muestra cualquier error al usuario.
            _ = ObtenerUsuarioPorIdCommand.ExecuteAsync(value);
        }
    }

    partial void OnRolSeleccionadoChanged(string? value)
    {
        IdRol = _roles.FirstOrDefault(r => r.NombreRol == value)?.IdRol ?? 0;
    }

    // Cargar la lista completa de usuarios
    [RelayCommand(AllowConcurrentExecutions = false)]
    public async Task CargarUsuarios()
    {
        try
        {
            Ocupado = true;
            _logger.LogInformation("Consultando usuarios...");

            var usuariosApi = await _usuarioServicio.ObtenerUsuarios();

            ListaUsuarios.Clear();
            foreach (var usuario in usuariosApi)
            {
                ListaUsuarios.Add(usuario);
            }

            _logger.LogInformation("Se cargaron {Cantidad} usuarios.", ListaUsuarios.Count);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error al obtener los usuarios.");
            await MostrarErrorAsync("No se pudo cargar la lista de usuarios.", ex);
        }
        finally
        {
            Ocupado = false;
        }
    }

    // Cargar la lista de roles para el selector
    [RelayCommand(AllowConcurrentExecutions = false)]
    public async Task CargarRoles()
    {
        try
        {
            Ocupado = true;
            _roles = await _rolServicio.ObtenerRoles();

            // Conservar el rol actual por si el selector se reinicia al recargar la lista.
            var idRolActual = IdRol;

            Roles.Clear();
            foreach (var rol in _roles)
            {
                Roles.Add(rol.NombreRol);
            }

            RolSeleccionado = _roles
                .FirstOrDefault(r => r.IdRol == idRolActual)?.NombreRol;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error al obtener los roles para el selector.");
            await MostrarErrorAsync("No se pudo cargar los roles.", ex);
        }
        finally
        {
            Ocupado = false;
        }
    }

    // Cargar un usuario por su identificador
    [RelayCommand(AllowConcurrentExecutions = false)]
    private async Task ObtenerUsuarioPorId(int id)
    {
        try
        {
            Ocupado = true;
            var usuario = await _usuarioServicio.ObtenerUsuarioPorId(id);

            if (usuario is null)
            {
                await Shell.Current.DisplayAlertAsync(
                    "Aviso", $"No existe el usuario con id {id}.", "OK");
                return;
            }

            IdUsuario = usuario.IdUsuario;
            IdRol = usuario.IdRol;
            NombreRol = usuario.NombreRol;
            Nombre = usuario.Nombre;
            NombreUsuario = usuario.NombreUsuario ?? string.Empty;
            Correo = usuario.Correo;
            Activo = usuario.Activo;
            FechaRegistro = usuario.FechaRegistro;

            // Sincronizar el selector si los roles ya se cargaron.
            if (_roles.Count > 0)
            {
                RolSeleccionado = _roles.FirstOrDefault(r => r.IdRol == usuario.IdRol)?.NombreRol;
            }

            _logger.LogInformation("Usuario {Id} cargado: {Nombre}", usuario.IdUsuario, usuario.Nombre);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error al consultar el usuario {Id}", id);
            await MostrarErrorAsync("No se pudo consultar el usuario.", ex);
        }
        finally
        {
            Ocupado = false;
        }
    }

    // Guardar un usuario nuevo
    [RelayCommand(AllowConcurrentExecutions = false)]
    private async Task AgregarUsuario()
    {
        if (!await ValidarFormulario())
        {
            return;
        }

        try
        {
            Ocupado = true;
            var usuario = CrearUsuario();

            await _usuarioServicio.AgregarUsuario(usuario);
            LimpiarFormulario();

            _logger.LogInformation("Usuario {Nombre} creado.", usuario.Nombre);
            await Shell.Current.DisplayAlertAsync("Éxito", "Usuario guardado correctamente.", "OK");
            await Shell.Current.GoToAsync("..");
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error al guardar el usuario.");
            await MostrarErrorAsync("No se pudo guardar el usuario.", ex);
        }
        finally
        {
            Ocupado = false;
        }
    }

    // Actualizar un usuario existente
    [RelayCommand(AllowConcurrentExecutions = false)]
    private async Task EditarUsuario()
    {
        if (IdUsuario <= 0)
        {
            await Shell.Current.DisplayAlertAsync("Aviso", "Selecciona un usuario de la lista.", "OK");
            return;
        }

        if (!await ValidarFormulario())
        {
            return;
        }

        try
        {
            Ocupado = true;
            var usuario = CrearUsuario();
            usuario.IdUsuario = IdUsuario;

            await _usuarioServicio.EditarUsuario(usuario);

            _logger.LogInformation("Usuario {Id} actualizado.", IdUsuario);
            await Shell.Current.DisplayAlertAsync("Éxito", "Usuario actualizado correctamente.", "OK");
            await Shell.Current.GoToAsync("..");
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error al actualizar el usuario {Id}", IdUsuario);
            await MostrarErrorAsync("No se pudo actualizar el usuario.", ex);
        }
        finally
        {
            Ocupado = false;
        }
    }

    // Eliminar un usuario
    [RelayCommand(AllowConcurrentExecutions = false)]
    private async Task EliminarUsuario()
    {
        if (IdUsuario <= 0)
        {
            return;
        }

        var confirmar = await Shell.Current.DisplayAlertAsync(
            "Eliminar usuario",
            "¿Deseas eliminar este usuario? Esta acción no se puede deshacer.",
            "Eliminar",
            "Cancelar");

        if (!confirmar)
        {
            return;
        }

        try
        {
            Ocupado = true;
            await _usuarioServicio.EliminarUsuario(IdUsuario);

            _logger.LogInformation("Usuario {Id} eliminado.", IdUsuario);
            await Shell.Current.DisplayAlertAsync("Éxito", "Usuario eliminado correctamente.", "OK");
            await Shell.Current.GoToAsync("..");
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error al eliminar el usuario {Id}", IdUsuario);
            await MostrarErrorAsync("No se pudo eliminar el usuario.", ex);
        }
        finally
        {
            Ocupado = false;
        }
    }

    // Construir el usuario con los datos del formulario
    private UsuarioDto CrearUsuario() => new()
    {
        IdRol = IdRol,
        Nombre = Nombre.Trim(),
        NombreUsuario = NombreUsuario.Trim(),
        Correo = Correo.Trim(),
        Password = Password,
        Activo = Activo
    };

    // Validar los datos del formulario
    private async Task<bool> ValidarFormulario()
    {
        if (IdRol <= 0)
        {
            await Shell.Current.DisplayAlertAsync("Aviso", "Selecciona un rol.", "OK");
            return false;
        }

        if (string.IsNullOrWhiteSpace(Nombre))
        {
            await Shell.Current.DisplayAlertAsync("Aviso", "El nombre del usuario es obligatorio.", "OK");
            return false;
        }

        if (string.IsNullOrWhiteSpace(NombreUsuario))
        {
            await Shell.Current.DisplayAlertAsync("Aviso", "El nombre de usuario es obligatorio.", "OK");
            return false;
        }

        if (NombreUsuario.Trim().Length > 200)
        {
            await Shell.Current.DisplayAlertAsync("Aviso", "El nombre de usuario no puede superar los 200 caracteres.", "OK");
            return false;
        }

        if (string.IsNullOrWhiteSpace(Correo))
        {
            await Shell.Current.DisplayAlertAsync("Aviso", "El correo es obligatorio.", "OK");
            return false;
        }

        if (!EsEdicion && string.IsNullOrWhiteSpace(Password))
        {
            await Shell.Current.DisplayAlertAsync("Aviso", "La contraseña es obligatoria.", "OK");
            return false;
        }

        return true;
    }

    // Mostrar el mensaje de error al usuario
    private static async Task MostrarErrorAsync(string titulo, Exception ex)
    {
        await Shell.Current.DisplayAlertAsync(titulo, ex.Message, "OK");
    }

    // Limpiar los campos del formulario
    private void LimpiarFormulario()
    {
        IdRol = 0;
        NombreRol = string.Empty;
        Nombre = string.Empty;
        NombreUsuario = string.Empty;
        Correo = string.Empty;
        Password = string.Empty;
        Activo = true;
        FechaRegistro = default;
        RolSeleccionado = null;
    }
}
