using FarmaciaMAUI.DTOs;

namespace FarmaciaMAUI.Services;

public interface IProductoServicio
{
    Task<List<ProductoDto>> ObtenerProductos();
    Task<ProductoDto?> ObtenerProductoPorId(int id);
    Task AgregarProducto(ProductoDto producto);
    Task EditarProducto(ProductoDto producto);
    Task EliminarProducto(int id);
}
