using FarmaciaAPI.Autorizacion;
using FarmaciaAPI.DTOs;
using FarmaciaAPI.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace FarmaciaAPI.Controllers;

// La gestión de usuarios es exclusiva del administrador.
[ApiController]
[Route("api/usuarios")]
[SoloAdministrador]
public class UsuarioController : ControllerBase
{
    private readonly FarmaciaDbContext _context;
    private readonly ILogger<UsuarioController> _logger;

    public UsuarioController(FarmaciaDbContext context, ILogger<UsuarioController> logger)
    {
        _context = context;
        _logger = logger;
    }

    // Obtener la lista completa de usuarios
    [HttpGet]
    public async Task<ActionResult<IEnumerable<UsuarioDto>>> ObtenerUsuarios()
    {
        var usuarios = await _context.Usuario
            .AsNoTracking()
            .OrderBy(u => u.Nombre)
            .Select(u => new UsuarioDto(
                u.IdUsuario,
                u.IdRol,
                u.IdRolNavigation.NombreRol,
                u.Nombre,
                u.NombreUsuario,
                u.Correo,
                u.Activo,
                u.FechaRegistro))
            .ToListAsync();

        return Ok(usuarios);
    }

    // Obtener un usuario por su identificador
    [HttpGet("{id:int}")]
    public async Task<ActionResult<UsuarioDto>> ObtenerUsuarioPorId(int id)
    {
        var usuario = await _context.Usuario
            .AsNoTracking()
            .Where(u => u.IdUsuario == id)
            .Select(u => new UsuarioDto(
                u.IdUsuario,
                u.IdRol,
                u.IdRolNavigation.NombreRol,
                u.Nombre,
                u.NombreUsuario,
                u.Correo,
                u.Activo,
                u.FechaRegistro))
            .FirstOrDefaultAsync();

        if (usuario is null)
        {
            return NotFound(new { mensaje = $"No existe el usuario con id {id}." });
        }

        return Ok(usuario);
    }

    // Crear un usuario
    [HttpPost]
    public async Task<IActionResult> AgregarUsuario([FromBody] CrearUsuarioDto dto)
    {
        if (!ValidarDatos(
                dto.Nombre,
                dto.NombreUsuario,
                dto.Correo,
                dto.Password,
                requiereContrasena: true,
                out var nombre,
                out var nombreUsuario,
                out var correo,
                out var contrasena,
                out var error))
        {
            return BadRequest(error);
        }

        var rol = await _context.Role
            .AsNoTracking()
            .FirstOrDefaultAsync(r => r.IdRol == dto.IdRol);

        if (rol is null)
        {
            return BadRequest(new { mensaje = "El rol seleccionado no existe." });
        }

        if (await _context.Usuario.AnyAsync(u => u.NombreUsuario == nombreUsuario))
        {
            return Conflict(new { mensaje = $"Ya existe un usuario con el nombre de usuario '{nombreUsuario}'." });
        }

        if (await _context.Usuario.AnyAsync(u => u.Correo == correo))
        {
            return Conflict(new { mensaje = $"Ya existe un usuario con el correo '{correo}'." });
        }

        var usuario = new Usuario
        {
            IdRol = dto.IdRol,
            Nombre = nombre,
            NombreUsuario = nombreUsuario,
            Correo = correo,
            Password = contrasena,
            Activo = dto.Activo
        };

        _context.Usuario.Add(usuario);

        try
        {
            await _context.SaveChangesAsync();
        }
        catch (DbUpdateException ex)
        {
            _logger.LogError(ex, "Error al guardar el usuario {Correo}", correo);
            return Conflict(new { mensaje = "No se pudo guardar el usuario. Inténtalo de nuevo." });
        }

        var resultado = CrearDto(usuario, rol.NombreRol);

        return CreatedAtAction(nameof(ObtenerUsuarioPorId), new { id = usuario.IdUsuario }, resultado);
    }

    // Actualizar un usuario existente; la contraseña solo se cambia desde "Mi cuenta".
    [HttpPut("{id:int}")]
    public async Task<IActionResult> EditarUsuario(int id, [FromBody] ActualizarUsuarioDto dto)
    {
        if (!ValidarDatos(
                dto.Nombre,
                dto.NombreUsuario,
                dto.Correo,
                contrasenaEntrada: null,
                requiereContrasena: false,
                out var nombre,
                out var nombreUsuario,
                out var correo,
                out _,
                out var error))
        {
            return BadRequest(error);
        }

        var usuario = await _context.Usuario.FindAsync(id);
        if (usuario is null)
        {
            return NotFound(new { mensaje = $"No existe el usuario con id {id}." });
        }

        var rol = await _context.Role
            .AsNoTracking()
            .FirstOrDefaultAsync(r => r.IdRol == dto.IdRol);

        if (rol is null)
        {
            return BadRequest(new { mensaje = "El rol seleccionado no existe." });
        }

        if (await _context.Usuario.AnyAsync(u => u.NombreUsuario == nombreUsuario && u.IdUsuario != id))
        {
            return Conflict(new { mensaje = $"Ya existe un usuario con el nombre de usuario '{nombreUsuario}'." });
        }

        if (await _context.Usuario.AnyAsync(u => u.Correo == correo && u.IdUsuario != id))
        {
            return Conflict(new { mensaje = $"Ya existe un usuario con el correo '{correo}'." });
        }

        usuario.IdRol = dto.IdRol;
        usuario.Nombre = nombre;
        usuario.NombreUsuario = nombreUsuario;
        usuario.Correo = correo;
        usuario.Activo = dto.Activo;

        try
        {
            await _context.SaveChangesAsync();
        }
        catch (DbUpdateConcurrencyException ex)
        {
            _logger.LogWarning(ex, "Conflicto de concurrencia al editar el usuario {Id}", id);
            return Conflict(new { mensaje = "El usuario fue modificado por otro usuario. Recarga la lista." });
        }
        catch (DbUpdateException ex)
        {
            _logger.LogError(ex, "Error al editar el usuario {Id}", id);
            return Conflict(new { mensaje = "No se pudo actualizar el usuario. Inténtalo de nuevo." });
        }

        return Ok(CrearDto(usuario, rol.NombreRol));
    }

    // Eliminar un usuario
    [HttpDelete("{id:int}")]
    public async Task<IActionResult> EliminarUsuario(int id)
    {
        var usuario = await _context.Usuario.FindAsync(id);
        if (usuario is null)
        {
            return NotFound(new { mensaje = $"No existe el usuario con id {id}." });
        }

        if (await _context.Venta.AnyAsync(v => v.IdUsuario == id))
        {
            return Conflict(new
            {
                mensaje = "No se puede eliminar el usuario porque tiene ventas asociadas. Desactívalo en su lugar."
            });
        }

        _context.Usuario.Remove(usuario);

        try
        {
            await _context.SaveChangesAsync();
        }
        catch (DbUpdateException ex)
        {
            _logger.LogError(ex, "Error al eliminar el usuario {Id}", id);
            return Conflict(new { mensaje = "No se pudo eliminar el usuario. Inténtalo de nuevo." });
        }

        return NoContent();
    }

    private static bool ValidarDatos(
        string? nombreEntrada,
        string? nombreUsuarioEntrada,
        string? correoEntrada,
        string? contrasenaEntrada,
        bool requiereContrasena,
        out string nombre,
        out string nombreUsuario,
        out string correo,
        out string contrasena,
        out object error)
    {
        nombre = nombreEntrada?.Trim() ?? string.Empty;
        nombreUsuario = nombreUsuarioEntrada?.Trim() ?? string.Empty;
        correo = correoEntrada?.Trim() ?? string.Empty;
        contrasena = contrasenaEntrada ?? string.Empty;

        if (nombre.Length == 0)
        {
            error = new { mensaje = "El nombre del usuario es obligatorio." };
            return false;
        }

        if (nombre.Length > 100)
        {
            error = new { mensaje = "El nombre no puede superar los 100 caracteres." };
            return false;
        }

        if (nombreUsuario.Length == 0)
        {
            error = new { mensaje = "El nombre de usuario es obligatorio." };
            return false;
        }

        if (nombreUsuario.Length > 200)
        {
            error = new { mensaje = "El nombre de usuario no puede superar los 200 caracteres." };
            return false;
        }

        if (correo.Length == 0)
        {
            error = new { mensaje = "El correo es obligatorio." };
            return false;
        }

        if (correo.Length > 150)
        {
            error = new { mensaje = "El correo no puede superar los 150 caracteres." };
            return false;
        }

        if (requiereContrasena)
        {
            if (contrasena.Length == 0)
            {
                error = new { mensaje = "La contraseña es obligatoria." };
                return false;
            }

            if (contrasena.Length > 255)
            {
                error = new { mensaje = "La contraseña no puede superar los 255 caracteres." };
                return false;
            }
        }

        error = new { };
        return true;
    }

    private static UsuarioDto CrearDto(Usuario usuario, string nombreRol) =>
        new(
            usuario.IdUsuario,
            usuario.IdRol,
            nombreRol,
            usuario.Nombre,
            usuario.NombreUsuario,
            usuario.Correo,
            usuario.Activo,
            usuario.FechaRegistro);
}
