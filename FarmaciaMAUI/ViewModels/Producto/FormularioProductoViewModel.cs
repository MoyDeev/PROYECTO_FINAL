using System.ComponentModel.DataAnnotations;
using System.Globalization;
using CommunityToolkit.Mvvm.ComponentModel;

namespace FarmaciaMAUI.ViewModels;

public abstract class FormularioProductoViewModel : ObservableValidator
{
    private const decimal PrecioMaximo = 99_999_999.99m;
    private const NumberStyles FormatoPrecio = NumberStyles.AllowLeadingSign | NumberStyles.AllowDecimalPoint;

    private int _idCategoria;
    private string _codigoBarras = string.Empty;
    private string _nombre = string.Empty;
    private string _presentacion = string.Empty;
    private string _precioVenta = "0";

    [Range(1, int.MaxValue, ErrorMessage = "Selecciona una categoría.")]
    public int IdCategoria
    {
        get => _idCategoria;
        set => SetProperty(ref _idCategoria, value, validate: true);
    }

    [Required(ErrorMessage = "El código de barras es obligatorio.")]
    [StringLength(50, ErrorMessage = "El código de barras admite hasta 50 caracteres.")]
    public string CodigoBarras
    {
        get => _codigoBarras;
        set => SetProperty(ref _codigoBarras, value ?? string.Empty, validate: true);
    }

    [Required(ErrorMessage = "El nombre del producto es obligatorio.")]
    [StringLength(150, ErrorMessage = "El nombre del producto admite hasta 150 caracteres.")]
    public string Nombre
    {
        get => _nombre;
        set => SetProperty(ref _nombre, value ?? string.Empty, validate: true);
    }

    [Required(ErrorMessage = "La presentación es obligatoria.")]
    [StringLength(100, ErrorMessage = "La presentación admite hasta 100 caracteres.")]
    public string Presentacion
    {
        get => _presentacion;
        set => SetProperty(ref _presentacion, value ?? string.Empty, validate: true);
    }

    [CustomValidation(typeof(FormularioProductoViewModel), nameof(ValidarPrecioVenta))]
    public string PrecioVenta
    {
        get => _precioVenta;
        set => SetProperty(ref _precioVenta, value ?? string.Empty, validate: true);
    }

    protected decimal ObtenerPrecioVenta() =>
        decimal.Parse(PrecioVenta.Trim(), FormatoPrecio, CultureInfo.CurrentCulture);

    public static ValidationResult? ValidarPrecioVenta(string? valor)
    {
        var cultura = CultureInfo.CurrentCulture;
        if (decimal.TryParse(valor?.Trim(), FormatoPrecio, cultura, out var precio) && precio is >= 0 and <= PrecioMaximo)
        {
            return ValidationResult.Success;
        }

        return new ValidationResult($"Escribe un precio válido entre 0 y {PrecioMaximo.ToString("F2", cultura)}.");
    }
}
