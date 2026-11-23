using System;
using System.Collections.Generic;

namespace FarmaciaAPI.Models;

public partial class Producto
{
    public int IdProducto { get; set; }

    public int IdCategoria { get; set; }

    public string CodigoBarras { get; set; } = null!;

    public string Nombre { get; set; } = null!;

    public string Presentacion { get; set; } = null!;

    public decimal PrecioVenta { get; set; }

    public bool Activo { get; set; }

    public virtual ICollection<DetalleVenta> DetalleVenta { get; set; } = new List<DetalleVenta>();

    public virtual Categoria IdCategoriaNavigation { get; set; } = null!;

    public virtual ICollection<Lote> Lote { get; set; } = new List<Lote>();
}
