using System.ComponentModel.DataAnnotations;
using CommunityToolkit.Mvvm.ComponentModel;

namespace FarmaciaMAUI.ViewModels;

public abstract class FormularioCategoriaViewModel : ObservableValidator
{
    private string _nombreCategoria = string.Empty;
    private string _descripcion = string.Empty;

    [Required(ErrorMessage = "El nombre de la categoría es obligatorio.")]
    [StringLength(100, ErrorMessage = "El nombre de la categoría admite hasta 100 caracteres.")]
    public string NombreCategoria
    {
        get => _nombreCategoria;
        set => SetProperty(ref _nombreCategoria, value ?? string.Empty, validate: true);
    }

    [StringLength(200, ErrorMessage = "La descripción admite hasta 200 caracteres.")]
    public string Descripcion
    {
        get => _descripcion;
        set => SetProperty(ref _descripcion, value ?? string.Empty, validate: true);
    }
}
