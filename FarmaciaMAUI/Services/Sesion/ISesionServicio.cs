using FarmaciaMAUI.DTOs;

namespace FarmaciaMAUI.Services;

public interface ISesionServicio
{
    Task<SesionDto> IniciarSesion(LoginDto credenciales);
}
