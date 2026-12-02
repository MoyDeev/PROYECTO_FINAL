using System.Data;
using FarmaciaAPI.DTOs;
using FarmaciaAPI.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;

namespace FarmaciaAPI.Controllers;

[ApiController]
[Route("api/ventas")]
public sealed class VentaController(FarmaciaDbContext context) : ControllerBase
{
    // Devuelve los productos activos con existencia vendible (lotes no vencidos).
    [HttpGet("productos")]
    public async Task<ActionResult<List<ProductoVentaDto>>> ObtenerProductos(CancellationToken cancellationToken)
    {
        var hoy = DateOnly.FromDateTime(DateTime.Today);

        var productos = await context.Producto
            .AsNoTracking()
            .Where(p => p.Activo)
            .OrderBy(p => p.Nombre)
            .Select(p => new ProductoVentaDto(
                p.IdProducto,
                p.CodigoBarras,
                p.Nombre,
                p.Presentacion,
                p.PrecioVenta,
                p.Lote
                    .Where(l => l.FechaCaducidad >= hoy && l.CantidadDisponible > 0)
                    .Sum(l => (int?)l.CantidadDisponible) ?? 0))
            .ToListAsync(cancellationToken);

        return Ok(productos);
    }

    // Historial de ventas ordenado de la más reciente a la más antigua.
    [HttpGet]
    public async Task<ActionResult<List<VentaResumenDto>>> ObtenerVentas(CancellationToken cancellationToken)
    {
        return Ok(await context.Venta
            .AsNoTracking()
            .OrderByDescending(v => v.FechaVenta)
            .ThenByDescending(v => v.IdVenta)
            .Select(v => new VentaResumenDto(
                v.IdVenta,
                v.IdUsuarioNavigation.Nombre,
                v.FechaVenta,
                v.Total,
                v.Estado))
            .ToListAsync(cancellationToken));
    }

    // Detalle de una venta con sus productos y lotes descontados.
    [HttpGet("{id:int}")]
    public async Task<ActionResult<VentaDto>> ObtenerVentaPorId(int id, CancellationToken cancellationToken)
    {
        var venta = await context.Venta
            .AsNoTracking()
            .Where(v => v.IdVenta == id)
            .Select(v => new VentaDto(
                v.IdVenta,
                v.IdUsuarioNavigation.Nombre,
                v.FechaVenta,
                v.Total,
                v.Estado,
                v.DetalleVenta
                    .OrderBy(d => d.IdDetalleVenta)
                    .Select(d => new DetalleVentaDto(
                        d.IdProducto,
                        d.IdProductoNavigation.Nombre,
                        d.Cantidad,
                        d.PrecioUnitario,
                        d.Subtotal ?? d.Cantidad * d.PrecioUnitario,
                        d.DetalleVentaLote
                            .OrderBy(l => l.IdDetalleVentaLote)
                            .Select(l => new VentaLoteDto(
                                l.IdLoteNavigation.NumeroLote,
                                l.Cantidad))
                            .ToList()))
                    .ToList()))
            .SingleOrDefaultAsync(cancellationToken);

        if (venta is null)
        {
            return NotFound(new { mensaje = "No se encontró la venta." });
        }

        return Ok(venta);
    }

    // Registra una venta, descuenta inventario por FEFO y guarda el desglose por lote.
    [HttpPost]
    public async Task<ActionResult<VentaDto>> RegistrarVenta(
        RegistrarVentaDto dto,
        CancellationToken cancellationToken)
    {
        if (dto.IdUsuario <= 0)
        {
            return BadRequest(new { mensaje = "El usuario de la venta no es válido." });
        }

        if (dto.Detalles is null || dto.Detalles.Count == 0)
        {
            return BadRequest(new { mensaje = "Agrega al menos un producto a la venta." });
        }

        // Agrupa líneas repetidas para validar una sola cantidad por producto.
        var lineas = new Dictionary<int, int>();
        foreach (var detalle in dto.Detalles)
        {
            if (detalle.IdProducto <= 0)
            {
                return BadRequest(new { mensaje = "Hay un producto inválido en la venta." });
            }

            if (detalle.Cantidad <= 0)
            {
                return BadRequest(new { mensaje = "La cantidad de cada producto debe ser mayor a cero." });
            }

            var total = lineas.GetValueOrDefault(detalle.IdProducto) + (long)detalle.Cantidad;
            if (total > int.MaxValue)
            {
                return BadRequest(new { mensaje = "La cantidad solicitada por producto es demasiado grande." });
            }

            lineas[detalle.IdProducto] = (int)total;
        }

        await using var transaccion = await context.Database
            .BeginTransactionAsync(IsolationLevel.Serializable, cancellationToken);

        try
        {
            var usuario = await context.Usuario
                .AsNoTracking()
                .FirstOrDefaultAsync(u => u.IdUsuario == dto.IdUsuario, cancellationToken);

            if (usuario is null || !usuario.Activo)
            {
                return BadRequest(new { mensaje = "El usuario de la venta no es válido o está inactivo." });
            }

            var idsProductos = lineas.Keys.ToList();
            var productos = await context.Producto
                .Where(p => idsProductos.Contains(p.IdProducto))
                .ToDictionaryAsync(p => p.IdProducto, cancellationToken);

            if (productos.Count != idsProductos.Count)
            {
                return BadRequest(new { mensaje = "Uno o más productos de la venta no existen." });
            }

            foreach (var (idProducto, _) in lineas)
            {
                if (!productos[idProducto].Activo)
                {
                    return BadRequest(new
                    {
                        mensaje = $"El producto '{productos[idProducto].Nombre}' está inactivo."
                    });
                }
            }

            var hoy = DateOnly.FromDateTime(DateTime.Today);

            // Carga lotes vendibles y los ordena por FEFO: primero el que caduca antes.
            var lotes = await context.Lote
                .Where(l => idsProductos.Contains(l.IdProducto)
                    && l.CantidadDisponible > 0
                    && l.FechaCaducidad >= hoy)
                .OrderBy(l => l.IdProducto)
                .ThenBy(l => l.FechaCaducidad)
                .ThenBy(l => l.FechaEntrada)
                .ThenBy(l => l.IdLote)
                .ToListAsync(cancellationToken);

            var lotesPorProducto = lotes
                .GroupBy(l => l.IdProducto)
                .ToDictionary(g => g.Key, g => g.ToList());

            // Valida existencia antes de modificar cualquier lote.
            foreach (var (idProducto, cantidadSolicitada) in lineas)
            {
                var disponible = lotesPorProducto.TryGetValue(idProducto, out var lotesProducto)
                    ? lotesProducto.Sum(l => l.CantidadDisponible)
                    : 0;

                if (cantidadSolicitada > disponible)
                {
                    return BadRequest(new
                    {
                        mensaje = $"No hay existencia suficiente de '{productos[idProducto].Nombre}'. Disponible: {disponible}."
                    });
                }
            }

            var venta = new Venta
            {
                IdUsuario = dto.IdUsuario,
                FechaVenta = DateTime.Now,
                Total = 0m,
                Estado = "Completada"
            };

            context.Venta.Add(venta);
            await context.SaveChangesAsync(cancellationToken);

            var detallesSalida = new List<DetalleVentaDto>();

            foreach (var (idProducto, cantidadSolicitada) in lineas.OrderBy(l => productos[l.Key].Nombre))
            {
                var producto = productos[idProducto];
                var detalle = new DetalleVenta
                {
                    IdVenta = venta.IdVenta,
                    IdProducto = idProducto,
                    Cantidad = cantidadSolicitada,
                    PrecioUnitario = producto.PrecioVenta
                };

                context.DetalleVenta.Add(detalle);
                await context.SaveChangesAsync(cancellationToken);

                var pendiente = cantidadSolicitada;
                var lotesSalida = new List<VentaLoteDto>();

                foreach (var lote in lotesPorProducto[idProducto])
                {
                    if (pendiente == 0)
                    {
                        break;
                    }

                    var tomado = Math.Min(pendiente, lote.CantidadDisponible);
                    lote.CantidadDisponible -= tomado;
                    pendiente -= tomado;

                    context.DetalleVentaLote.Add(new DetalleVentaLote
                    {
                        IdDetalleVenta = detalle.IdDetalleVenta,
                        IdLote = lote.IdLote,
                        Cantidad = tomado
                    });

                    lotesSalida.Add(new VentaLoteDto(lote.NumeroLote, tomado));
                }

                var subtotal = cantidadSolicitada * producto.PrecioVenta;
                if (subtotal < 0 || venta.Total + subtotal > 9999999999.99m)
                {
                    return BadRequest(new { mensaje = "Revisa los precios y el importe de la venta." });
                }

                venta.Total += subtotal;
                detallesSalida.Add(new DetalleVentaDto(
                    idProducto,
                    producto.Nombre,
                    cantidadSolicitada,
                    producto.PrecioVenta,
                    subtotal,
                    lotesSalida));
            }

            await context.SaveChangesAsync(cancellationToken);
            await transaccion.CommitAsync(cancellationToken);

            return CreatedAtAction(nameof(ObtenerVentaPorId), new { id = venta.IdVenta }, new VentaDto(
                venta.IdVenta,
                usuario.Nombre,
                venta.FechaVenta,
                venta.Total,
                venta.Estado,
                detallesSalida));
        }
        catch (SqlException ex) when (ex.Number == 1205)
        {
            return Conflict(new
            {
                mensaje = "Otra operación modificó el inventario. Revisa las existencias e inténtalo de nuevo."
            });
        }
        catch (DbUpdateException ex) when (ex.InnerException is SqlException { Number: 1205 })
        {
            return Conflict(new
            {
                mensaje = "Otra operación modificó el inventario. Revisa las existencias e inténtalo de nuevo."
            });
        }
    }
}
