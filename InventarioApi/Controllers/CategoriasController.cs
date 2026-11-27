
using InventarioApi.Data;
using InventarioApi.DTOs.Categorias;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace InventarioApi.Controllers;

[ApiController]
[Route("api/[controller]")]
public class CategoriasController : ControllerBase
{
    private readonly InventarioContext _context;

    public CategoriasController(InventarioContext context)
    {
        _context = context;
    }

    // GET: api/categorias
    [HttpGet]
    public async Task<ActionResult<IEnumerable<CategoriaResponseDto>>> ObtenerCategorias()
    {
        var categorias = await _context.categorias
            .AsNoTracking()
            .Select(c => new CategoriaResponseDto
            {
                Id = c.id,
                Nombre = c.nombre
            })
            .ToListAsync();

        return Ok(categorias);
    }

    // GET: api/categorias/1
    [HttpGet("{id}")]
    public async Task<ActionResult<CategoriaResponseDto>> ObtenerCategoriaPorId(uint id)
    {
        var categoria = await _context.categorias
            .AsNoTracking()
            .Where(c => c.id == id)
            .Select(c => new CategoriaResponseDto
            {
                Id = c.id,
                Nombre = c.nombre
            })
            .FirstOrDefaultAsync();

        if (categoria == null)
        {
            return NotFound(new
            {
                mensaje = "Categoría no encontrada."
            });
        }

        return Ok(categoria);
    }
}
