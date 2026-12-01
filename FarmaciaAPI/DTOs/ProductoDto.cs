using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Threading.Tasks;
using FarmaciaAPI.Models;

namespace FarmaciaAPI.DTOs
{
    public sealed record ProductoDto
    {
        public int IdProducto { get; init; }

        public int IdCategoria { get; init; }

        public string NombreCategoria { get; init; } = string.Empty;

        public string CodigoBarras { get; init; } = string.Empty;

        public string Nombre { get; init; } = string.Empty;

        public string Presentacion { get; init; } = string.Empty;

        public decimal PrecioVenta { get; init; }

        public bool Activo { get; init; }
    }

    public sealed class ProductoUpsertDto
    {
        [Range(1, int.MaxValue,
            ErrorMessage = "Debes seleccionar una categoría.")]
        public int IdCategoria { get; set; }

        [Required(ErrorMessage = "El código de barras es obligatorio.")]
        [StringLength(50)]
        public string CodigoBarras { get; set; } = string.Empty;

        [Required(ErrorMessage = "El nombre es obligatorio.")]
        [StringLength(150)]
        public string Nombre { get; set; } = string.Empty;

        [Required(ErrorMessage = "La presentación es obligatoria.")]
        [StringLength(100)]
        public string Presentacion { get; set; } = string.Empty;

        [Range(typeof(decimal), "0", "99999999.99",
            ErrorMessage = "El precio debe ser válido.")]
        public decimal PrecioVenta { get; set; }

        public bool Activo { get; set; } = true;
    }
}