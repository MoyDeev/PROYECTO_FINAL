using FarmaciaAPI.Autorizacion;
using FarmaciaAPI.DTOs;
using FarmaciaAPI.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace FarmaciaAPI.Controllers;

[ApiController]
[Route("api/productos")]
public class ProductoController : ControllerBase
{
    private readonly FarmaciaDbContext _context;
    private readonly ILogger<ProductoController> _logger;

    public ProductoController(FarmaciaDbContext context, ILogger<ProductoController> logger)
    {
        _context = context;
        _logger = logger;
    }

    // Obtener la lista completa de productos
    [HttpGet]
    public async Task<ActionResult<IEnumerable<ProductoDto>>> ObtenerProductos(CancellationToken cancellationToken)
    {
        var productos = await _context.Producto
            .AsNoTracking()
            .OrderBy(p => p.Nombre)
            .Select(p => new ProductoDto
            {
                IdProducto = p.IdProducto,
                IdCategoria = p.IdCategoria,
                NombreCategoria = p.IdCategoriaNavigation.NombreCategoria,
                CodigoBarras = p.CodigoBarras,
                Nombre = p.Nombre,
                Presentacion = p.Presentacion,
                PrecioVenta = p.PrecioVenta,
                Activo = p.Activo
            })
            .ToListAsync(cancellationToken);

        return Ok(productos);
    }

    // Obtener un producto por su identificador
    [HttpGet("{id:int}")]
    public async Task<ActionResult<ProductoDto>> ObtenerProductoPorId(int id)
    {
        var producto = await _context.Producto
            .AsNoTracking()
            .Where(p => p.IdProducto == id)
            .Select(p => new ProductoDto
            {
                IdProducto = p.IdProducto,
                IdCategoria = p.IdCategoria,
                NombreCategoria = p.IdCategoriaNavigation.NombreCategoria,
                CodigoBarras = p.CodigoBarras,
                Nombre = p.Nombre,
                Presentacion = p.Presentacion,
                PrecioVenta = p.PrecioVenta,
                Activo = p.Activo
            })
            .FirstOrDefaultAsync();

        if (producto is null)
        {
            return NotFound(new { mensaje = $"No existe el producto con id {id}." });
        }

        return Ok(producto);
    }

    // Crear un producto
    [SoloAdministrador]
    [HttpPost]
    public async Task<IActionResult> AgregarProducto([FromBody] ProductoUpsertDto dto)
    {
        if (!ValidarDatos(dto, out var codigoBarras, out var nombre, out var presentacion, out var error))
        {
            return BadRequest(error);
        }

        var categoria = await _context.Categoria
            .AsNoTracking()
            .FirstOrDefaultAsync(c => c.IdCategoria == dto.IdCategoria);

        if (categoria is null)
        {
            return BadRequest(new { mensaje = "La categoría seleccionada no existe." });
        }

        if (await _context.Producto.AnyAsync(p => p.CodigoBarras == codigoBarras))
        {
            return Conflict(new { mensaje = $"Ya existe un producto con el código de barras '{codigoBarras}'." });
        }

        var producto = new Producto
        {
            IdCategoria = dto.IdCategoria,
            CodigoBarras = codigoBarras,
            Nombre = nombre,
            Presentacion = presentacion,
            PrecioVenta = dto.PrecioVenta,
            Activo = dto.Activo
        };

        _context.Producto.Add(producto);

        try
        {
            await _context.SaveChangesAsync();
        }
        catch (DbUpdateException ex)
        {
            _logger.LogError(ex, "Error al guardar el producto {Nombre}", nombre);
            return Conflict(new { mensaje = "No se pudo guardar el producto. Inténtalo de nuevo." });
        }

        var resultado = CrearDto(producto, categoria.NombreCategoria);

        return CreatedAtAction(nameof(ObtenerProductoPorId), new { id = producto.IdProducto }, resultado);
    }

    // Actualizar un producto existente
    [SoloAdministrador]
    [HttpPut("{id:int}")]
    public async Task<IActionResult> EditarProducto(int id, [FromBody] ProductoUpsertDto dto)
    {
        if (!ValidarDatos(dto, out var codigoBarras, out var nombre, out var presentacion, out var error))
        {
            return BadRequest(error);
        }

        var producto = await _context.Producto.FindAsync(id);
        if (producto is null)
        {
            return NotFound(new { mensaje = $"No existe el producto con id {id}." });
        }

        var categoria = await _context.Categoria
            .AsNoTracking()
            .FirstOrDefaultAsync(c => c.IdCategoria == dto.IdCategoria);

        if (categoria is null)
        {
            return BadRequest(new { mensaje = "La categoría seleccionada no existe." });
        }

        if (await _context.Producto.AnyAsync(p => p.CodigoBarras == codigoBarras && p.IdProducto != id))
        {
            return Conflict(new { mensaje = $"Ya existe un producto con el código de barras '{codigoBarras}'." });
        }

        producto.IdCategoria = dto.IdCategoria;
        producto.CodigoBarras = codigoBarras;
        producto.Nombre = nombre;
        producto.Presentacion = presentacion;
        producto.PrecioVenta = dto.PrecioVenta;
        producto.Activo = dto.Activo;

        try
        {
            await _context.SaveChangesAsync();
        }
        catch (DbUpdateConcurrencyException ex)
        {
            _logger.LogWarning(ex, "Conflicto de concurrencia al editar el producto {Id}", id);
            return Conflict(new { mensaje = "El producto fue modificado por otro usuario. Recarga la lista." });
        }
        catch (DbUpdateException ex)
        {
            _logger.LogError(ex, "Error al editar el producto {Id}", id);
            return Conflict(new { mensaje = "No se pudo actualizar el producto. Inténtalo de nuevo." });
        }

        return Ok(CrearDto(producto, categoria.NombreCategoria));
    }

    // Eliminar un producto
    [SoloAdministrador]
    [HttpDelete("{id:int}")]
    public async Task<IActionResult> EliminarProducto(int id)
    {
        var producto = await _context.Producto.FindAsync(id);
        if (producto is null)
        {
            return NotFound(new { mensaje = $"No existe el producto con id {id}." });
        }

        if (await _context.Lote.AnyAsync(l => l.IdProducto == id))
        {
            return Conflict(new
            {
                mensaje = "No se puede eliminar el producto porque tiene lotes asociados. Desactívalo en su lugar."
            });
        }

        if (await _context.DetalleVenta.AnyAsync(d => d.IdProducto == id))
        {
            return Conflict(new
            {
                mensaje = "No se puede eliminar el producto porque tiene ventas asociadas. Desactívalo en su lugar."
            });
        }

        _context.Producto.Remove(producto);

        try
        {
            await _context.SaveChangesAsync();
        }
        catch (DbUpdateException ex)
        {
            _logger.LogError(ex, "Error al eliminar el producto {Id}", id);
            return Conflict(new { mensaje = "No se pudo eliminar el producto. Inténtalo de nuevo." });
        }

        return NoContent();
    }

    private static bool ValidarDatos(
        ProductoUpsertDto dto,
        out string codigoBarras,
        out string nombre,
        out string presentacion,
        out object error)
    {
        codigoBarras = dto.CodigoBarras?.Trim() ?? string.Empty;
        nombre = dto.Nombre?.Trim() ?? string.Empty;
        presentacion = dto.Presentacion?.Trim() ?? string.Empty;

        if (codigoBarras.Length == 0)
        {
            error = new { mensaje = "El código de barras es obligatorio." };
            return false;
        }

        if (codigoBarras.Length > 50)
        {
            error = new { mensaje = "El código de barras no puede superar los 50 caracteres." };
            return false;
        }

        if (nombre.Length == 0)
        {
            error = new { mensaje = "El nombre del producto es obligatorio." };
            return false;
        }

        if (nombre.Length > 150)
        {
            error = new { mensaje = "El nombre no puede superar los 150 caracteres." };
            return false;
        }

        if (presentacion.Length == 0)
        {
            error = new { mensaje = "La presentación es obligatoria." };
            return false;
        }

        if (presentacion.Length > 100)
        {
            error = new { mensaje = "La presentación no puede superar los 100 caracteres." };
            return false;
        }

        error = new { };
        return true;
    }

    private static ProductoDto CrearDto(Producto producto, string nombreCategoria) =>
        new()
        {
            IdProducto = producto.IdProducto,
            IdCategoria = producto.IdCategoria,
            NombreCategoria = nombreCategoria,
            CodigoBarras = producto.CodigoBarras,
            Nombre = producto.Nombre,
            Presentacion = producto.Presentacion,
            PrecioVenta = producto.PrecioVenta,
            Activo = producto.Activo
        };
}
