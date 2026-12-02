using FarmaciaAPI.Autorizacion;
using FarmaciaAPI.DTOs;
using FarmaciaAPI.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;

namespace FarmaciaAPI.Controllers;

[ApiController]
[Route("api/lotes")]
public sealed class LoteController(FarmaciaDbContext context) : ControllerBase
{
    [HttpGet]
    public async Task<ActionResult<List<LoteDto>>> ObtenerLotes(int? idProducto, CancellationToken cancellationToken)
    {
        var hoy = DateOnly.FromDateTime(DateTime.Today);
        var consulta = context.Lote.AsNoTracking();

        if (idProducto.HasValue)
        {
            consulta = consulta.Where(lote => lote.IdProducto == idProducto.Value);
        }

        return Ok(await consulta
            .OrderBy(lote => lote.IdProductoNavigation.Nombre)
            .ThenBy(lote => lote.FechaCaducidad)
            .ThenBy(lote => lote.IdLote)
            .Select(lote => new LoteDto(
                lote.IdLote,
                lote.IdProducto,
                lote.IdProductoNavigation.Nombre,
                lote.IdProductoNavigation.CodigoBarras,
                lote.IdProductoNavigation.Activo,
                lote.NumeroLote,
                lote.FechaEntrada,
                lote.FechaCaducidad,
                lote.CantidadDisponible,
                lote.FechaCaducidad < hoy))
            .ToListAsync(cancellationToken));
    }

    [SoloAdministrador]
    [HttpPost]
    public async Task<ActionResult<LoteDto>> RegistrarLote(RegistrarLoteDto dto, CancellationToken cancellationToken)
    {
        var numero = dto.NumeroLote?.Trim() ?? string.Empty;
        var hoy = DateOnly.FromDateTime(DateTime.Today);

        if (numero.Length is 0 or > 50)
        {
            return BadRequest(new { mensaje = "El número de lote debe tener entre 1 y 50 caracteres." });
        }

        if (dto.CantidadDisponible <= 0)
        {
            return BadRequest(new { mensaje = "La cantidad de entrada debe ser mayor a cero." });
        }

        if (dto.FechaEntrada == default || dto.FechaEntrada > hoy)
        {
            return BadRequest(new { mensaje = "Indica una fecha de entrada válida que no sea futura." });
        }

        if (dto.FechaCaducidad < dto.FechaEntrada || dto.FechaCaducidad < hoy)
        {
            return BadRequest(new { mensaje = "La caducidad debe ser igual o posterior a la entrada y al día de hoy." });
        }

        var producto = await context.Producto.AsNoTracking()
            .SingleOrDefaultAsync(producto => producto.IdProducto == dto.IdProducto, cancellationToken);

        if (producto is null || !producto.Activo)
        {
            return BadRequest(new { mensaje = "Selecciona un producto activo." });
        }

        var lote = new Lote
        {
            IdProducto = producto.IdProducto,
            NumeroLote = numero,
            FechaEntrada = dto.FechaEntrada,
            FechaCaducidad = dto.FechaCaducidad,
            CantidadDisponible = dto.CantidadDisponible
        };

        context.Lote.Add(lote);

        try
        {
            await context.SaveChangesAsync(cancellationToken);
        }
        catch (DbUpdateException ex) when (ex.InnerException is SqlException { Number: 2601 or 2627 })
        {
            return Conflict(new { mensaje = "Ese número de lote ya existe para el producto seleccionado." });
        }
        catch (DbUpdateException ex) when (ex.InnerException is SqlException { Number: 547 })
        {
            return Conflict(new { mensaje = "El producto cambió durante el registro. Actualiza el inventario e inténtalo de nuevo." });
        }

        return CreatedAtAction(nameof(ObtenerLotes), new { idProducto = lote.IdProducto },
            new LoteDto(lote.IdLote, lote.IdProducto, producto.Nombre, producto.CodigoBarras,
                producto.Activo, lote.NumeroLote, lote.FechaEntrada, lote.FechaCaducidad,
                lote.CantidadDisponible, false));
    }
}
