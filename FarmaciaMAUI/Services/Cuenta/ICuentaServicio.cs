using FarmaciaMAUI.DTOs;

namespace FarmaciaMAUI.Services;

public interface ICuentaServicio
{
    Task<CuentaDto> ObtenerCuenta();
    Task<CuentaDto> ActualizarCuenta(ActualizarCuentaDto cuenta);
    Task CambiarContrasena(CambiarContrasenaDto contrasena);
}
