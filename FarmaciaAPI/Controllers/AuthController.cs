using FarmaciaAPI.DTOs;
using FarmaciaAPI.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace FarmaciaAPI.Controllers;

[ApiController]
[Route("api/auth")]
public sealed class AuthController(FarmaciaDbContext context) : ControllerBase
{
    // Valida el nombre de usuario y la contraseña, y devuelve los datos de sesión.
    [HttpPost("login")]
    public async Task<ActionResult<SesionDto>> IniciarSesion(
        LoginDto dto,
        CancellationToken cancellationToken)
    {
        var nombreUsuario = dto.NombreUsuario?.Trim() ?? string.Empty;
        var contrasena = dto.Password ?? string.Empty;

        if (nombreUsuario.Length == 0 || contrasena.Length == 0)
        {
            return BadRequest(new { mensaje = "Escribe tu usuario y contraseña." });
        }

        var encontrado = await context.Usuario
            .AsNoTracking()
            .Include(u => u.IdRolNavigation)
            .FirstOrDefaultAsync(u => u.NombreUsuario == nombreUsuario, cancellationToken);

        if (encontrado is null || encontrado.Password != contrasena)
        {
            return Unauthorized(new { mensaje = "Usuario o contraseña incorrectos." });
        }

        if (!encontrado.Activo)
        {
            return StatusCode(StatusCodes.Status403Forbidden,
                new { mensaje = "El usuario está inactivo. Contacta al administrador." });
        }

        return Ok(new SesionDto(
            encontrado.IdUsuario,
            encontrado.IdRol,
            encontrado.IdRolNavigation.NombreRol,
            encontrado.Nombre,
            encontrado.Correo));
    }
}
