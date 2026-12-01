using FarmaciaMAUI.DTOs;

namespace FarmaciaMAUI.Services;

public interface ICategoriaServicio
{
    Task<List<CategoriaDto>> ObtenerCategorias();
    Task<CategoriaDto?> ObtenerCategoriaPorId(int id);
    Task AgregarCategoria(CategoriaDto categoria);
    Task EditarCategoria(CategoriaDto categoria);
    Task EliminarCategoria(int id);
}
