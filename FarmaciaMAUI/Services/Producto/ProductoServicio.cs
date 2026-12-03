using FarmaciaMAUI.DTOs;

namespace FarmaciaMAUI.Services;

public class ProductoServicio(HttpClient cliente)
    : ServicioCatalogo<ProductoDto>(cliente, "productos"), IProductoServicio
{
    public Task<List<ProductoDto>> ObtenerProductos(CancellationToken cancellationToken = default) =>
        ObtenerListaAsync(cancellationToken);
    public Task<ProductoDto?> ObtenerProductoPorId(int id) => ObtenerPorIdAsync(id);
    public Task AgregarProducto(ProductoDto producto) => CrearAsync(producto);
    public Task EditarProducto(ProductoDto producto) => ActualizarAsync(producto.IdProducto, producto);
    public Task EliminarProducto(int id) => EliminarAsync(id);
}
