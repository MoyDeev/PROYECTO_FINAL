using FarmaciaAPI.Autorizacion;
using FarmaciaAPI.DTOs;
using FarmaciaAPI.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace FarmaciaAPI.Controllers;

[ApiController]
[Route("api/categorias")]
public class CategoriaController : ControllerBase
{
    private readonly FarmaciaDbContext _context;
    private readonly ILogger<CategoriaController> _logger;

    public CategoriaController(FarmaciaDbContext context, ILogger<CategoriaController> logger)
    {
        _context = context;
        _logger = logger;
    }

    // GET: api/categorias
    [HttpGet]
    public async Task<ActionResult<IEnumerable<CategoriaDto>>> ObtenerCategorias()
    {
        var categorias = await _context.Categoria
            .AsNoTracking()
            .OrderBy(c => c.NombreCategoria)
            .Select(c => new CategoriaDto(
                c.IdCategoria,
                c.NombreCategoria,
                c.Descripcion,
                c.Activo))
            .ToListAsync();

        return Ok(categorias);
    }

    // GET: api/categorias/5
    [HttpGet("{id:int}")]
    public async Task<ActionResult<CategoriaDto>> ObtenerCategoriaPorId(int id)
    {
        var categoria = await _context.Categoria
            .AsNoTracking()
            .Where(c => c.IdCategoria == id)
            .Select(c => new CategoriaDto(
                c.IdCategoria,
                c.NombreCategoria,
                c.Descripcion,
                c.Activo))
            .FirstOrDefaultAsync();

        if (categoria is null)
        {
            return NotFound(new { mensaje = $"No existe la categoría con id {id}." });
        }

        return Ok(categoria);
    }

    // POST: api/categorias
    [SoloAdministrador]
    [HttpPost]
    public async Task<IActionResult> AgregarCategoria([FromBody] CrearCategoriaDto dto)
    {
        if (!ValidarDatos(dto, out var nombre, out var descripcion, out var error))
        {
            return BadRequest(error);
        }

        if (await _context.Categoria.AnyAsync(c => c.NombreCategoria == nombre))
        {
            return Conflict(new { mensaje = $"Ya existe una categoría con el nombre '{nombre}'." });
        }

        var categoria = new Categoria
        {
            NombreCategoria = nombre,
            Descripcion = descripcion,
            Activo = dto.Activo
        };

        _context.Categoria.Add(categoria);

        try
        {
            await _context.SaveChangesAsync();
        }
        catch (DbUpdateException ex)
        {
            _logger.LogError(ex, "Error al guardar la categoría {Nombre}", nombre);
            return Conflict(new { mensaje = "No se pudo guardar la categoría. Inténtalo de nuevo." });
        }

        return CreatedAtAction(
            nameof(ObtenerCategoriaPorId),
            new { id = categoria.IdCategoria },
            CrearDto(categoria));
    }

    // PUT: api/categorias/5
    [SoloAdministrador]
    [HttpPut("{id:int}")]
    public async Task<IActionResult> EditarCategoria(int id, [FromBody] CrearCategoriaDto dto)
    {
        if (!ValidarDatos(dto, out var nombre, out var descripcion, out var error))
        {
            return BadRequest(error);
        }

        var categoria = await _context.Categoria.FindAsync(id);
        if (categoria is null)
        {
            return NotFound(new { mensaje = $"No existe la categoría con id {id}." });
        }

        if (await _context.Categoria.AnyAsync(c => c.NombreCategoria == nombre && c.IdCategoria != id))
        {
            return Conflict(new { mensaje = $"Ya existe una categoría con el nombre '{nombre}'." });
        }

        categoria.NombreCategoria = nombre;
        categoria.Descripcion = descripcion;
        categoria.Activo = dto.Activo;

        try
        {
            await _context.SaveChangesAsync();
        }
        catch (DbUpdateConcurrencyException ex)
        {
            _logger.LogWarning(ex, "Conflicto de concurrencia al editar la categoría {Id}", id);
            return Conflict(new { mensaje = "La categoría fue modificada por otro usuario. Recarga la lista." });
        }
        catch (DbUpdateException ex)
        {
            _logger.LogError(ex, "Error al editar la categoría {Id}", id);
            return Conflict(new { mensaje = "No se pudo actualizar la categoría. Inténtalo de nuevo." });
        }

        return Ok(CrearDto(categoria));
    }

    // DELETE: api/categorias/5
    [SoloAdministrador]
    [HttpDelete("{id:int}")]
    public async Task<IActionResult> EliminarCategoria(int id)
    {
        var categoria = await _context.Categoria.FindAsync(id);
        if (categoria is null)
        {
            return NotFound(new { mensaje = $"No existe la categoría con id {id}." });
        }

        // Evita que la FK de Producto produzca un 500 sin explicación.
        if (await _context.Producto.AnyAsync(p => p.IdCategoria == id))
        {
            return Conflict(new
            {
                mensaje = "No se puede eliminar la categoría porque tiene productos asociados. Desactívala en su lugar."
            });
        }

        _context.Categoria.Remove(categoria);

        try
        {
            await _context.SaveChangesAsync();
        }
        catch (DbUpdateException ex)
        {
            _logger.LogError(ex, "Error al eliminar la categoría {Id}", id);
            return Conflict(new { mensaje = "No se pudo eliminar la categoría. Inténtalo de nuevo." });
        }

        return NoContent();
    }

    private static bool ValidarDatos(
        CrearCategoriaDto dto,
        out string nombre,
        out string? descripcion,
        out object error)
    {
        if (!TryObtenerNombre(dto, out nombre, out error))
        {
            descripcion = null;
            return false;
        }

        descripcion = NormalizarDescripcion(dto.Descripcion);
        error = new { };
        return true;
    }

    private static bool TryObtenerNombre(CrearCategoriaDto dto, out string nombre, out object error)
    {
        nombre = dto.NombreCategoria?.Trim() ?? string.Empty;

        if (nombre.Length == 0)
        {
            error = new { mensaje = "El nombre de la categoría es obligatorio." };
            return false;
        }

        if (nombre.Length > 100)
        {
            error = new { mensaje = "El nombre no puede superar los 100 caracteres." };
            return false;
        }

        error = new { };
        return true;
    }

    private static string? NormalizarDescripcion(string? descripcion)
    {
        if (string.IsNullOrWhiteSpace(descripcion))
        {
            return null;
        }

        var normalizada = descripcion.Trim();
        return normalizada.Length > 200 ? normalizada[..200] : normalizada;
    }

    private static CategoriaDto CrearDto(Categoria categoria) =>
        new(
            categoria.IdCategoria,
            categoria.NombreCategoria,
            categoria.Descripcion,
            categoria.Activo);
}
