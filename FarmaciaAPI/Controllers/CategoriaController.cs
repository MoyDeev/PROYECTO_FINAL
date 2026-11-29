using FarmaciaAPI.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace FarmaciaAPI.Controllers;
[ApiController]
[Route("api/categorias")]
public class CategoriaController : ControllerBase
{
    private readonly FarmaciaDbContext _farmaciaDbContext;

    public CategoriaController(FarmaciaDbContext farmaciaDbContext)
    {
        _farmaciaDbContext = farmaciaDbContext;
    }
    //obtener lista de categorias
    [HttpGet]
    public async Task<IActionResult> ObtenerCategorias()
    {
        var categorias = await _farmaciaDbContext.Categoria.ToListAsync();
        return Ok(categorias);
    }

    [HttpGet("{id}")]
    public async Task<IActionResult> ObtenerCategoriaPorId(int id)
    {
        var categoria = await _farmaciaDbContext.Categoria.FindAsync(id);
        if (categoria == null)
        {
            return NotFound();
        }
        return Ok(categoria);
    }

    [HttpPost]
    public async Task<IActionResult> AgregarCategoria([FromBody] Categoria categoria)
    {
        _farmaciaDbContext.Categoria.Add(categoria);
        await _farmaciaDbContext.SaveChangesAsync();
        return Ok(categoria);
    }

    [HttpPut("{id}")]
    public async Task<IActionResult> EditarCategoria(int id, [FromBody] Categoria categoria)
    {
        var categoriaActual = await _farmaciaDbContext.Categoria.FindAsync(id);
        if (categoriaActual == null)
        {
            return NotFound();
        }
        
        categoriaActual.NombreCategoria =  categoria.NombreCategoria;
        categoriaActual.Descripcion = categoria.Descripcion;
        categoriaActual.Activo = categoria.Activo;

        await _farmaciaDbContext.SaveChangesAsync();
        return Ok(categoriaActual);
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> EliminarCategoria(int id)
    {
        var categoria = await _farmaciaDbContext.Categoria.FindAsync(id);
        if (categoria == null)
        {
            return NotFound();
        }

        _farmaciaDbContext.Categoria.Remove(categoria);
        await _farmaciaDbContext.SaveChangesAsync();
        return NoContent();
    }
}