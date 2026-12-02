using System.Text.Json;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using FarmaciaMAUI.DTOs;
using FarmaciaMAUI.Services;

namespace FarmaciaMAUI.ViewModels;

// Cambia la contraseña del usuario autenticado validando primero la actual.
public partial class CambiarContrasenaViewModel(ICuentaServicio cuentaServicio) : ObservableObject
{
    [ObservableProperty] private string actual = string.Empty;
    [ObservableProperty] private string nueva = string.Empty;
    [ObservableProperty] private string confirmar = string.Empty;
    [ObservableProperty] private string mensaje = string.Empty;
    [ObservableProperty] private bool ocupado;

    // Limpia el mensaje anterior al volver a entrar a la pantalla.
    public void Preparar()
    {
        Mensaje = string.Empty;
    }

    [RelayCommand(AllowConcurrentExecutions = false)]
    private async Task Cambiar()
    {
        if (Ocupado)
        {
            return;
        }

        if (string.IsNullOrEmpty(Actual))
        {
            Mensaje = "Escribe tu contraseña actual.";
            return;
        }

        if (string.IsNullOrEmpty(Nueva))
        {
            Mensaje = "Escribe la nueva contraseña.";
            return;
        }

        if (Nueva.Length > 255)
        {
            Mensaje = "La nueva contraseña no puede superar los 255 caracteres.";
            return;
        }

        if (Nueva == Actual)
        {
            Mensaje = "La nueva contraseña debe ser diferente a la actual.";
            return;
        }

        if (Nueva != Confirmar)
        {
            Mensaje = "La confirmación no coincide con la nueva contraseña.";
            return;
        }

        Ocupado = true;
        Mensaje = string.Empty;

        try
        {
            await cuentaServicio.CambiarContrasena(new CambiarContrasenaDto
            {
                Actual = Actual,
                Nueva = Nueva
            });

            Actual = string.Empty;
            Nueva = string.Empty;
            Confirmar = string.Empty;
            Mensaje = "Contraseña actualizada correctamente.";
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
