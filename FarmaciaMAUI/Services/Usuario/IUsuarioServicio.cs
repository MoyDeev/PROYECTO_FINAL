using FarmaciaMAUI.DTOs;

namespace FarmaciaMAUI.Services;

public interface IUsuarioServicio
{
    Task<List<UsuarioDto>> ObtenerUsuarios();
    Task<UsuarioDto?> ObtenerUsuarioPorId(int id);
    Task AgregarUsuario(UsuarioDto usuario);
    Task EditarUsuario(UsuarioDto usuario);
    Task EliminarUsuario(int id);
}
