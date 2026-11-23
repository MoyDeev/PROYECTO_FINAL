using System;
using System.Collections.Generic;

namespace FarmaciaAPI.Models;

public partial class Lote
{
    public int IdLote { get; set; }

    public int IdProducto { get; set; }

    public string NumeroLote { get; set; } = null!;

    public DateOnly FechaEntrada { get; set; }

    public DateOnly FechaCaducidad { get; set; }

    public int CantidadDisponible { get; set; }

    public virtual ICollection<DetalleVentaLote> DetalleVentaLote { get; set; } = new List<DetalleVentaLote>();

    public virtual Producto IdProductoNavigation { get; set; } = null!;
}
