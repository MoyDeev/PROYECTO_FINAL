using FarmaciaMAUI.DTOs;

namespace FarmaciaMAUI.Services;

public interface IRolServicio
{
    Task<List<RolDto>> ObtenerRoles();
    Task<RolDto?> ObtenerRolPorId(int id);
    Task AgregarRol(RolDto rol);
    Task EditarRol(RolDto rol);
    Task EliminarRol(int id);
}
