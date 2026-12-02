using System.Text.Json;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using FarmaciaMAUI.DTOs;
using FarmaciaMAUI.Services;

namespace FarmaciaMAUI.ViewModels;

// Permite a cada usuario consultar y editar sus propios datos.
public partial class MiCuentaViewModel(
    ICuentaServicio cuentaServicio,
    SesionActual sesionActual) : ObservableObject
{
    [ObservableProperty] private string nombre = string.Empty;
    [ObservableProperty] private string nombreUsuario = string.Empty;
    [ObservableProperty] private string correo = string.Empty;
    [ObservableProperty] private string nombreRol = string.Empty;
    [ObservableProperty] private string fechaRegistro = string.Empty;
    [ObservableProperty] private bool activo;
    [ObservableProperty] private string mensaje = string.Empty;
    [ObservableProperty] private bool ocupado;

    // Cargar el perfil del usuario autenticado.
    [RelayCommand(AllowConcurrentExecutions = false)]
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
            var cuenta = await cuentaServicio.ObtenerCuenta();
            Nombre = cuenta.Nombre;
            NombreUsuario = cuenta.NombreUsuario ?? string.Empty;
            Correo = cuenta.Correo;
            NombreRol = cuenta.NombreRol;
            FechaRegistro = cuenta.FechaRegistro.ToString("dd/MM/yyyy HH:mm");
            Activo = cuenta.Activo;
        }
        catch (Exception ex) when (ex is HttpRequestException or TaskCanceledException or JsonException)
        {
            Mensaje = $"No se pudo cargar tu cuenta. {ex.Message}";
        }
        finally
        {
            Ocupado = false;
        }
    }

    // Guardar los cambios del perfil propio.
    [RelayCommand(AllowConcurrentExecutions = false)]
    private async Task Guardar()
    {
        if (Ocupado)
        {
            return;
        }

        var nuevoNombre = Nombre?.Trim() ?? string.Empty;
        var nuevoUsuario = NombreUsuario?.Trim() ?? string.Empty;
        var nuevoCorreo = Correo?.Trim() ?? string.Empty;

        if (nuevoNombre.Length == 0)
        {
            Mensaje = "El nombre es obligatorio.";
            return;
        }

        if (nuevoUsuario.Length == 0)
        {
            Mensaje = "El nombre de usuario es obligatorio.";
            return;
        }

        if (nuevoUsuario.Length > 200)
        {
            Mensaje = "El nombre de usuario no puede superar los 200 caracteres.";
            return;
        }

        if (nuevoCorreo.Length == 0)
        {
            Mensaje = "El correo es obligatorio.";
            return;
        }

        Ocupado = true;
        Mensaje = string.Empty;

        try
        {
            var cuenta = await cuentaServicio.ActualizarCuenta(new ActualizarCuentaDto
            {
                Nombre = nuevoNombre,
                NombreUsuario = nuevoUsuario,
                Correo = nuevoCorreo
            });

            Nombre = cuenta.Nombre;
            NombreUsuario = cuenta.NombreUsuario ?? string.Empty;
            Correo = cuenta.Correo;
            NombreRol = cuenta.NombreRol;
            sesionActual.ActualizarDatos(cuenta.Nombre, cuenta.Correo);
            Mensaje = "Datos actualizados correctamente.";
        }
        catch (Exception ex) when (ex is HttpRequestException or TaskCanceledException or JsonException)
        {
            Mensaje = ex.Message;
        }
        finally
        {
            Ocupado = false;
        }
    }
}
