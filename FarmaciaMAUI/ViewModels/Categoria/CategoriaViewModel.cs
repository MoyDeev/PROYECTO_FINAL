using System.Collections.ObjectModel;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using FarmaciaMAUI.DTOs;
using FarmaciaMAUI.Pages;
using FarmaciaMAUI.Services;
using Microsoft.Extensions.Logging;
namespace FarmaciaMAUI.ViewModels;

[QueryProperty(nameof(IdCategoria), "id")]
public partial class CategoriaViewModel : ObservableObject
{
    private readonly ILogger<CategoriaViewModel> _logger;

    public ObservableCollection<CategoriaDto> ListaCategorias
    { get; } = new();
    
    private readonly ICategoriaServicio _categoriaServicio;

    public CategoriaViewModel(ICategoriaServicio categoriaServicio, ILogger<CategoriaViewModel> logger)
    {
        _categoriaServicio = categoriaServicio;
        _logger = logger;
    }
    
    // variables para crear una categoria
    [ObservableProperty]
    private string nombreCategoria = string.Empty;

    [ObservableProperty]
    private string descripcion = string.Empty;

    [ObservableProperty]
    private bool activo = true;

    [ObservableProperty] 
    private int idCategoria;
    
    partial void OnIdCategoriaChanged(int value)
    {
        if (value > 0)
        {
            _ = ObtenerCategoriaPorIdCommand.ExecuteAsync(value);
        }
    }
    
    [RelayCommand]
    public async Task CargarCategorias()
    {
        try
        {
            _logger.LogInformation(
                "Iniciando consulta de categorías...");

            var categoriasApi =
                await _categoriaServicio.ObtenerCategorias();

            if (categoriasApi == null)
            {
                _logger.LogWarning(
                    "La API devolvió una lista nula.");

                return;
            }

            _logger.LogInformation(
                "La API devolvió {Cantidad} categorías.",
                categoriasApi.Count);

            ListaCategorias.Clear();

            foreach (var categoria in categoriasApi)
            {
                ListaCategorias.Add(categoria);
            }

            _logger.LogInformation(
                "Categorías cargadas en pantalla: {Cantidad}",
                ListaCategorias.Count);
        }
        catch (Exception ex)
        {
            _logger.LogError(
                ex,
                "Error al obtener las categorías.");
        }
    }

    [RelayCommand]
    private async Task ObtenerCategoriaPorId(int id)
    {
        try
        {
            var categoriaApi = await _categoriaServicio.ObtenerCategoriaPorId(id);
            if (categoriaApi == null)
            {
                await Shell.Current.DisplayAlert("Aviso", $"La API devolvió null para el ID {id}", "OK");
                return;
            }
            
            
            NombreCategoria = categoriaApi.NombreCategoria;
            Descripcion = categoriaApi.Descripcion ?? string.Empty;
            Activo = categoriaApi.Activo;
            
            _logger.LogWarning(
                $"Nombre de la categoria: {categoriaApi.NombreCategoria}");
        }
        catch (Exception ex)
        {
            await Shell.Current.DisplayAlert("Error al consultar", ex.Message, "OK");
        }
    }
    
    [RelayCommand]
    private async Task AgregarCategoria()
    {
        try
        {
            if (string.IsNullOrWhiteSpace(NombreCategoria))
            {
                _logger.LogWarning(
                    "El nombre de la categoría está vacío.");

                return;
            }

            var categoria = new CategoriaDto
            {
                NombreCategoria = NombreCategoria.Trim(),
                Descripcion = Descripcion.Trim(),
                Activo = Activo
            };

            await _categoriaServicio.AgregarCategoria(categoria);

            _logger.LogInformation(
                "Categoría guardada correctamente.");

            // await Shell.Current.GoToAsync(nameof(ListaCategoriasPage));

            await Shell.Current.GoToAsync("..");
            //
            // NombreCategoria = string.Empty;
            // Descripcion = string.Empty;
            // Activo = true;
        }
        catch (Exception ex)
        {
            _logger.LogError(
                ex,
                "Error al guardar la categoría.");
        }
    }

    
    
}