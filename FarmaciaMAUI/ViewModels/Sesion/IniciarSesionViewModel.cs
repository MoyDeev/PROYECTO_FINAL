using System.Text.Json;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using FarmaciaMAUI.DTOs;
using FarmaciaMAUI.Services;

namespace FarmaciaMAUI.ViewModels;

public partial class IniciarSesionViewModel(
    ISesionServicio sesionServicio,
    SesionActual sesionActual) : ObservableObject
{
    [ObservableProperty] public partial string NombreUsuario { get; set; } = string.Empty;
    [ObservableProperty] public partial string Password { get; set; } = string.Empty;
    [ObservableProperty] public partial string Mensaje { get; set; } = string.Empty;
    [ObservableProperty] public partial bool Ocupado { get; set; }

    // Avisa a la página cuando las credenciales fueron aceptadas.
    public event EventHandler? SesionIniciada;

    [RelayCommand]
    private async Task Iniciar()
    {
        if (Ocupado)
        {
            return;
        }

        var nombreUsuario = NombreUsuario?.Trim() ?? string.Empty;

        if (nombreUsuario.Length == 0 || string.IsNullOrEmpty(Password))
        {
            Mensaje = "Escribe tu usuario y contraseña.";
            return;
        }

        Ocupado = true;
        Mensaje = string.Empty;

        try
        {
            var sesion = await sesionServicio.IniciarSesion(new LoginDto(nombreUsuario, Password));

            sesionActual.Establecer(sesion.IdUsuario, sesion.IdRol, sesion.NombreRol, sesion.Nombre, sesion.Correo);
            Password = string.Empty;
            SesionIniciada?.Invoke(this, EventArgs.Empty);
        }
        catch (HttpRequestException ex)
        {
            Mensaje = ex.Message;
        }
        catch (Exception ex) when (ex is TaskCanceledException or JsonException)
        {
            Mensaje = "No se pudo conectar con la API. Inténtalo de nuevo.";
        }
        finally
        {
            Ocupado = false;
        }
    }
}
