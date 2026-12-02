using FarmaciaAPI.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using Microsoft.EntityFrameworkCore;

namespace FarmaciaAPI.Autorizacion;

// Nombre de la cabecera que envía la app con el usuario de la sesión actual.
public static class SesionCabecera
{
    public const string Nombre = "X-Usuario-Id";

    // Lee el identificador de usuario que envía la app; 0 si no viene o es inválido.
    public static int ObtenerIdUsuario(HttpRequest request) =>
        int.TryParse(request.Headers[Nombre].ToString(), out var idUsuario) && idUsuario > 0
            ? idUsuario
            : 0;
}

// Restringe una acción o controlador a los usuarios con rol Administrador.
[AttributeUsage(AttributeTargets.Class | AttributeTargets.Method)]
public sealed class SoloAdministradorAttribute : TypeFilterAttribute
{
    public SoloAdministradorAttribute() : base(typeof(SoloAdministradorFilter))
    {
    }
}

public sealed class SoloAdministradorFilter(FarmaciaDbContext context) : IAsyncActionFilter
{
    private const string RolAdministrador = "Administrador";

    public async Task OnActionExecutionAsync(
        ActionExecutingContext filterContext,
        ActionExecutionDelegate next)
    {
        var idUsuario = SesionCabecera.ObtenerIdUsuario(filterContext.HttpContext.Request);

        if (idUsuario == 0)
        {
            filterContext.Result = new ObjectResult(
                new { mensaje = "No se identificó al usuario de la sesión." })
            {
                StatusCode = StatusCodes.Status401Unauthorized
            };
            return;
        }

        var nombreRol = await context.Usuario
            .AsNoTracking()
            .Where(u => u.IdUsuario == idUsuario && u.Activo)
            .Select(u => u.IdRolNavigation.NombreRol)
            .FirstOrDefaultAsync(filterContext.HttpContext.RequestAborted);

        if (nombreRol is null)
        {
            filterContext.Result = new ObjectResult(
                new { mensaje = "El usuario de la sesión no existe o está inactivo." })
            {
                StatusCode = StatusCodes.Status401Unauthorized
            };
            return;
        }

        if (!string.Equals(nombreRol, RolAdministrador, StringComparison.OrdinalIgnoreCase))
        {
            filterContext.Result = new ObjectResult(
                new { mensaje = "Solo el administrador puede realizar esta acción." })
            {
                StatusCode = StatusCodes.Status403Forbidden
            };
            return;
        }

        await next();
    }
}
