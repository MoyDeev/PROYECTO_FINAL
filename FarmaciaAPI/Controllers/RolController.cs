using FarmaciaAPI.Autorizacion;
using FarmaciaAPI.DTOs;
using FarmaciaAPI.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace FarmaciaAPI.Controllers;

// La consulta y gestión de roles es exclusiva del administrador.
[ApiController]
[Route("api/roles")]
[SoloAdministrador]
public class RolController : ControllerBase
{
    private readonly FarmaciaDbContext _context;
    private readonly ILogger<RolController> _logger;

    public RolController(FarmaciaDbContext context, ILogger<RolController> logger)
    {
        _context = context;
        _logger = logger;
    }

    // Obtener la lista completa de roles
    [HttpGet]
    public async Task<ActionResult<IEnumerable<RolDto>>> ObtenerRoles()
    {
        var roles = await _context.Role
            .AsNoTracking()
            .OrderBy(r => r.NombreRol)
            .Select(r => new RolDto(r.IdRol, r.NombreRol))
            .ToListAsync();

        return Ok(roles);
    }

    // Obtener un rol por su identificador
    [HttpGet("{id:int}")]
    public async Task<ActionResult<RolDto>> ObtenerRolPorId(int id)
    {
        var rol = await _context.Role
            .AsNoTracking()
            .Where(r => r.IdRol == id)
            .Select(r => new RolDto(r.IdRol, r.NombreRol))
            .FirstOrDefaultAsync();

        if (rol is null)
        {
            return NotFound(new { mensaje = $"No existe el rol con id {id}." });
        }

        return Ok(rol);
    }

    // Crear un rol
    [HttpPost]
    public async Task<IActionResult> AgregarRol([FromBody] CrearRolDto dto)
    {
        if (!ValidarDatos(dto, out var nombre, out var error))
        {
            return BadRequest(error);
        }

        if (await _context.Role.AnyAsync(r => r.NombreRol == nombre))
        {
            return Conflict(new { mensaje = $"Ya existe un rol con el nombre '{nombre}'." });
        }

        var rol = new Role { NombreRol = nombre };

        _context.Role.Add(rol);

        try
        {
            await _context.SaveChangesAsync();
        }
        catch (DbUpdateException ex)
        {
            _logger.LogError(ex, "Error al guardar el rol {Nombre}", nombre);
            return Conflict(new { mensaje = "No se pudo guardar el rol. Inténtalo de nuevo." });
        }

        return CreatedAtAction(nameof(ObtenerRolPorId), new { id = rol.IdRol }, CrearDto(rol));
    }

    // Actualizar un rol existente
    [HttpPut("{id:int}")]
    public async Task<IActionResult> EditarRol(int id, [FromBody] CrearRolDto dto)
    {
        if (!ValidarDatos(dto, out var nombre, out var error))
        {
            return BadRequest(error);
        }

        var rol = await _context.Role.FindAsync(id);
        if (rol is null)
        {
            return NotFound(new { mensaje = $"No existe el rol con id {id}." });
        }

        if (await _context.Role.AnyAsync(r => r.NombreRol == nombre && r.IdRol != id))
        {
            return Conflict(new { mensaje = $"Ya existe un rol con el nombre '{nombre}'." });
        }

        rol.NombreRol = nombre;

        try
        {
            await _context.SaveChangesAsync();
        }
        catch (DbUpdateConcurrencyException ex)
        {
            _logger.LogWarning(ex, "Conflicto de concurrencia al editar el rol {Id}", id);
            return Conflict(new { mensaje = "El rol fue modificado por otro usuario. Recarga la lista." });
        }
        catch (DbUpdateException ex)
        {
            _logger.LogError(ex, "Error al editar el rol {Id}", id);
            return Conflict(new { mensaje = "No se pudo actualizar el rol. Inténtalo de nuevo." });
        }

        return Ok(CrearDto(rol));
    }

    // Eliminar un rol
    [HttpDelete("{id:int}")]
    public async Task<IActionResult> EliminarRol(int id)
    {
        var rol = await _context.Role.FindAsync(id);
        if (rol is null)
        {
            return NotFound(new { mensaje = $"No existe el rol con id {id}." });
        }

        if (await _context.Usuario.AnyAsync(u => u.IdRol == id))
        {
            return Conflict(new
            {
                mensaje = "No se puede eliminar el rol porque tiene usuarios asociados. Desactívalos en su lugar."
            });
        }

        _context.Role.Remove(rol);

        try
        {
            await _context.SaveChangesAsync();
        }
        catch (DbUpdateException ex)
        {
            _logger.LogError(ex, "Error al eliminar el rol {Id}", id);
            return Conflict(new { mensaje = "No se pudo eliminar el rol. Inténtalo de nuevo." });
        }

        return NoContent();
    }

    private static bool ValidarDatos(CrearRolDto dto, out string nombre, out object error)
    {
        nombre = dto.NombreRol?.Trim() ?? string.Empty;

        if (nombre.Length == 0)
        {
            error = new { mensaje = "El nombre del rol es obligatorio." };
            return false;
        }

        if (nombre.Length > 50)
        {
            error = new { mensaje = "El nombre del rol no puede superar los 50 caracteres." };
            return false;
        }

        error = new { };
        return true;
    }

    private static RolDto CrearDto(Role rol) => new(rol.IdRol, rol.NombreRol);
}
