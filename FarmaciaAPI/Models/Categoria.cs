using System;
using System.Collections.Generic;

namespace FarmaciaAPI.Models;

public partial class Categoria
{
    public int IdCategoria { get; set; }

    public string NombreCategoria { get; set; } = null!;

    public string? Descripcion { get; set; }

    public bool Activo { get; set; }

    public virtual ICollection<Producto> Producto { get; set; } = new List<Producto>();
}
