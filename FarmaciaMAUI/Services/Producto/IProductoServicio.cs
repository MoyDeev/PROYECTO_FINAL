using FarmaciaMAUI.DTOs;

namespace FarmaciaMAUI.Services;

public interface IProductoServicio
{
    Task<List<ProductoDto>> ObtenerProductos(CancellationToken cancellationToken = default);
    Task<ProductoDto?> ObtenerProductoPorId(int id);
    Task AgregarProducto(ProductoDto producto);
    Task EditarProducto(ProductoDto producto);
    Task EliminarProducto(int id);
}
