using FarmaciaMAUI.DTOs;

namespace FarmaciaMAUI.Services;

public class CategoriaServicio(HttpClient cliente)
    : ServicioCatalogo<CategoriaDto>(cliente, "categorias"), ICategoriaServicio
{
    public Task<List<CategoriaDto>> ObtenerCategorias() => ObtenerListaAsync();
    public Task<CategoriaDto?> ObtenerCategoriaPorId(int id) => ObtenerPorIdAsync(id);
    public Task AgregarCategoria(CategoriaDto categoria) => CrearAsync(categoria);
    public Task EditarCategoria(CategoriaDto categoria) => ActualizarAsync(categoria.IdCategoria, categoria);
    public Task EliminarCategoria(int id) => EliminarAsync(id);
}
