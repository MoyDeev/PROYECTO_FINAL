using System;
using System.Collections.Generic;

namespace FarmaciaAPI.Models;

public partial class DetalleVentaLote
{
    public int IdDetalleVentaLote { get; set; }

    public int IdDetalleVenta { get; set; }

    public int IdLote { get; set; }

    public int Cantidad { get; set; }

    public virtual DetalleVenta IdDetalleVentaNavigation { get; set; } = null!;

    public virtual Lote IdLoteNavigation { get; set; } = null!;
}
