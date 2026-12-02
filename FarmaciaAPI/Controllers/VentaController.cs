using System.Data;
using FarmaciaAPI.DTOs;
using FarmaciaAPI.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;

namespace FarmaciaAPI.Controllers;

[ApiController]
[Route("api/ventas")]
public class VentaController : ControllerBase
{
    private readonly FarmaciaDbContext _context;

    public VentaController(FarmaciaDbContext context)
    {
        _context = context;
    }

    [HttpGet]
    public async Task<ActionResult<List<VentaDto>>> ObtenerVentas(CancellationToken cancellationToken)
    {
        return Ok(await _context.Venta.AsNoTracking()
            .OrderByDescending(venta => venta.FechaVenta)
            .ThenByDescending(venta => venta.IdVenta)
            .Select(venta => new VentaDto
            {
                IdVenta = venta.IdVenta,
                NombreUsuario = venta.IdUsuarioNavigation.Nombre,
                FechaVenta = venta.FechaVenta,
                Total = venta.Total,
                Estado = venta.Estado
            })
            .ToListAsync(cancellationToken));
    }

    [HttpGet("{id:int}")]
    public async Task<ActionResult<VentaDto>> ObtenerVentaPorId(int id, CancellationToken cancellationToken)
    {
        var venta = await _context.Venta.AsNoTracking()
            .Where(venta => venta.IdVenta == id)
            .Select(venta => new VentaDto
            {
                IdVenta = venta.IdVenta,
                NombreUsuario = venta.IdUsuarioNavigation.Nombre,
                FechaVenta = venta.FechaVenta,
                Total = venta.Total,
                Estado = venta.Estado,
                Detalles = venta.DetalleVenta.OrderBy(detalle => detalle.IdDetalleVenta)
                    .Select(detalle => new DetalleVentaDto
                    {
                        NombreProducto = detalle.IdProductoNavigation.Nombre,
                        Cantidad = detalle.Cantidad,
                        PrecioUnitario = detalle.PrecioUnitario,
                        Subtotal = detalle.Subtotal ?? detalle.Cantidad * detalle.PrecioUnitario,
                        Lotes = detalle.DetalleVentaLote.OrderBy(lote => lote.IdDetalleVentaLote)
                            .Select(lote => new VentaLoteDto
                            {
                                NumeroLote = lote.IdLoteNavigation.NumeroLote,
                                Cantidad = lote.Cantidad
                            }).ToList()
                    }).ToList()
            })
            .SingleOrDefaultAsync(cancellationToken);

        if (venta is null)
        {
            return NotFound(new { mensaje = "No se encontró la venta." });
        }

        return Ok(venta);
    }

    [HttpPost]
    public async Task<ActionResult<VentaDto>> RegistrarVenta(RegistrarVentaDto dto, CancellationToken cancellationToken)
    {
        if (dto.Productos is null || dto.Productos.Count == 0 ||
            dto.Productos.Any(item => item is null || item.IdProducto <= 0 || item.Cantidad <= 0))
        {
            return BadRequest(new { mensaje = "Agrega productos con cantidades enteras mayores a cero." });
        }

        var cantidades = dto.Productos.GroupBy(item => item.IdProducto)
            .ToDictionary(grupo => grupo.Key, grupo => grupo.Sum(item => (long)item.Cantidad));

        if (cantidades.Values.Any(cantidad => cantidad > int.MaxValue))
        {
            return BadRequest(new { mensaje = "La cantidad solicitada por producto es demasiado grande." });
        }

        await using var transaccion = await _context.Database
            .BeginTransactionAsync(IsolationLevel.Serializable, cancellationToken);

        try
        {
            var usuario = await _context.Usuario.AsNoTracking()
                .SingleOrDefaultAsync(item => item.IdUsuario == dto.IdUsuario && item.Activo, cancellationToken);

            if (usuario is null)
            {
                return BadRequest(new { mensaje = "Selecciona un usuario activo para registrar la venta." });
            }

            var fechaVenta = DateTime.Now;
            var hoy = DateOnly.FromDateTime(fechaVenta);
            var idsProductos = cantidades.Keys.ToArray();
            var productos = await _context.Producto.AsNoTracking()
                .Where(producto => idsProductos.Contains(producto.IdProducto) && producto.Activo)
                .OrderBy(producto => producto.IdProducto)
                .ToListAsync(cancellationToken);

            if (productos.Count != cantidades.Count)
            {
                return BadRequest(new { mensaje = "Uno o más productos ya no están activos o no existen." });
            }

            var venta = new Venta
            {
                IdUsuario = usuario.IdUsuario,
                FechaVenta = fechaVenta,
                Estado = "Completada"
            };

            foreach (var producto in productos)
            {
                var faltan = (int)cantidades[producto.IdProducto];
                var detalle = new DetalleVenta
                {
                    IdProducto = producto.IdProducto,
                    Cantidad = faltan,
                    PrecioUnitario = producto.PrecioVenta
                };

                venta.Total += detalle.Cantidad * detalle.PrecioUnitario;
                if (detalle.PrecioUnitario < 0 || venta.Total > 9999999999.99m)
                {
                    return BadRequest(new { mensaje = "Revisa los precios y el importe de la venta." });
                }

                var lotes = await _context.Lote
                    .Where(lote => lote.IdProducto == producto.IdProducto &&
                        lote.FechaCaducidad >= hoy && lote.CantidadDisponible > 0)
                    .OrderBy(lote => lote.FechaCaducidad)
                    .ThenBy(lote => lote.IdLote)
                    .ToListAsync(cancellationToken);

                foreach (var lote in lotes)
                {
                    var cantidad = Math.Min(faltan, lote.CantidadDisponible);
                    lote.CantidadDisponible -= cantidad;
                    detalle.DetalleVentaLote.Add(new DetalleVentaLote
                    {
                        IdLote = lote.IdLote,
                        Cantidad = cantidad
                    });
                    faltan -= cantidad;

                    if (faltan == 0)
                    {
                        break;
                    }
                }

                if (faltan > 0)
                {
                    return Conflict(new { mensaje = $"Existencias vendibles insuficientes para {producto.Nombre}." });
                }

                venta.DetalleVenta.Add(detalle);
            }

            _context.Venta.Add(venta);
            await _context.SaveChangesAsync(cancellationToken);
            await transaccion.CommitAsync(cancellationToken);

            return CreatedAtAction(nameof(ObtenerVentaPorId), new { id = venta.IdVenta }, new VentaDto
            {
                IdVenta = venta.IdVenta,
                NombreUsuario = usuario.Nombre,
                FechaVenta = venta.FechaVenta,
                Total = venta.Total,
                Estado = venta.Estado
            });
        }
        catch (SqlException ex) when (ex.Number == 1205)
        {
            return Conflict(new { mensaje = "Otra operación modificó el inventario. Revisa las existencias e inténtalo de nuevo." });
        }
        catch (DbUpdateException ex) when (ex.InnerException is SqlException { Number: 1205 })
        {
            return Conflict(new { mensaje = "Otra operación modificó el inventario. Revisa las existencias e inténtalo de nuevo." });
        }
    }
}
