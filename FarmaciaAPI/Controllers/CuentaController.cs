using FarmaciaAPI.Autorizacion;
using FarmaciaAPI.DTOs;
using FarmaciaAPI.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace FarmaciaAPI.Controllers;

// Perfil del usuario autenticado: cada quien modifica solo sus propios datos.
[ApiController]
[Route("api/cuenta")]
public sealed class CuentaController(FarmaciaDbContext context) : ControllerBase
{
    [HttpGet]
    public async Task<ActionResult<CuentaDto>> ObtenerCuenta(CancellationToken cancellationToken)
    {
        var usuario = await ObtenerUsuarioAsync(cancellationToken);

        if (usuario is null)
        {
            return NoAutenticado();
        }

        return Ok(CrearDto(usuario));
    }

    // Actualiza nombre, nombre de usuario y correo; nunca el rol ni el estado.
    [HttpPut]
    public async Task<ActionResult<CuentaDto>> ActualizarCuenta(
        ActualizarCuentaDto dto,
        CancellationToken cancellationToken)
    {
        var usuario = await ObtenerUsuarioAsync(cancellationToken);

        if (usuario is null)
        {
            return NoAutenticado();
        }

        var nombre = dto.Nombre?.Trim() ?? string.Empty;
        var nombreUsuario = dto.NombreUsuario?.Trim() ?? string.Empty;
        var correo = dto.Correo?.Trim() ?? string.Empty;

        if (nombre.Length == 0)
        {
            return BadRequest(new { mensaje = "El nombre es obligatorio." });
        }

        if (nombreUsuario.Length == 0)
        {
            return BadRequest(new { mensaje = "El nombre de usuario es obligatorio." });
        }

        if (correo.Length == 0)
        {
            return BadRequest(new { mensaje = "El correo es obligatorio." });
        }

        if (await context.Usuario.AnyAsync(
                u => u.NombreUsuario == nombreUsuario && u.IdUsuario != usuario.IdUsuario,
                cancellationToken))
        {
            return Conflict(new
            {
                mensaje = $"Ya existe un usuario con el nombre de usuario '{nombreUsuario}'."
            });
        }

        if (await context.Usuario.AnyAsync(
                u => u.Correo == correo && u.IdUsuario != usuario.IdUsuario,
                cancellationToken))
        {
            return Conflict(new { mensaje = $"Ya existe un usuario con el correo '{correo}'." });
        }

        usuario.Nombre = nombre;
        usuario.NombreUsuario = nombreUsuario;
        usuario.Correo = correo;

        try
        {
            await context.SaveChangesAsync(cancellationToken);
        }
        catch (DbUpdateException)
        {
            return Conflict(new { mensaje = "No se pudo actualizar el perfil. Inténtalo de nuevo." });
        }

        return Ok(CrearDto(usuario));
    }

    // Cambia la contraseña verificando primero la actual.
    [HttpPut("contrasena")]
    public async Task<IActionResult> CambiarContrasena(
        CambiarContrasenaDto dto,
        CancellationToken cancellationToken)
    {
        var usuario = await ObtenerUsuarioAsync(cancellationToken);

        if (usuario is null)
        {
            return NoAutenticado();
        }

        var actual = dto.Actual ?? string.Empty;
        var nueva = dto.Nueva ?? string.Empty;

        if (actual.Length == 0)
        {
            return BadRequest(new { mensaje = "Escribe tu contraseña actual." });
        }

        if (nueva.Length == 0)
        {
            return BadRequest(new { mensaje = "Escribe la nueva contraseña." });
        }

        if (usuario.Password != actual)
        {
            return BadRequest(new { mensaje = "La contraseña actual no es correcta." });
        }

        if (nueva == actual)
        {
            return BadRequest(new { mensaje = "La nueva contraseña debe ser diferente a la actual." });
        }

        usuario.Password = nueva;

        try
        {
            await context.SaveChangesAsync(cancellationToken);
        }
        catch (DbUpdateException)
        {
            return Conflict(new { mensaje = "No se pudo cambiar la contraseña. Inténtalo de nuevo." });
        }

        return NoContent();
    }

    private async Task<Usuario?> ObtenerUsuarioAsync(CancellationToken cancellationToken)
    {
        var idUsuario = SesionCabecera.ObtenerIdUsuario(Request);

        if (idUsuario == 0)
        {
            return null;
        }

        return await context.Usuario
            .Include(u => u.IdRolNavigation)
            .FirstOrDefaultAsync(u => u.IdUsuario == idUsuario && u.Activo, cancellationToken);
    }

    private ObjectResult NoAutenticado() =>
        new(new { mensaje = "No se identificó al usuario de la sesión." })
        {
            StatusCode = StatusCodes.Status401Unauthorized
        };

    private static CuentaDto CrearDto(Usuario usuario) =>
        new(
            usuario.IdUsuario,
            usuario.IdRol,
            usuario.IdRolNavigation.NombreRol,
            usuario.Nombre,
            usuario.NombreUsuario,
            usuario.Correo,
            usuario.Activo,
            usuario.FechaRegistro);
}
