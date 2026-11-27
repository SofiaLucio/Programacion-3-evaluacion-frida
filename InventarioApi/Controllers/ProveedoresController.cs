
using InventarioApi.Data;
using InventarioApi.DTOs.Proveedores;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace InventarioApi.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ProveedoresController : ControllerBase
{
    private readonly InventarioContext _context;

    public ProveedoresController(InventarioContext context)
    {
        _context = context;
    }

    // GET: api/proveedores
    [HttpGet]
    public async Task<ActionResult<IEnumerable<ProveedorResponseDto>>> ObtenerProveedores()
    {
        var proveedores = await _context.proveedores
            .AsNoTracking()
            .Select(p => new ProveedorResponseDto
            {
                Id = p.id,
                Nombre = p.nombre
            })
            .ToListAsync();

        return Ok(proveedores);
    }

    // GET: api/proveedores/1
    [HttpGet("{id}")]
    public async Task<ActionResult<ProveedorResponseDto>> ObtenerProveedorPorId(uint id)
    {
        var proveedor = await _context.proveedores
            .AsNoTracking()
            .Where(p => p.id == id)
            .Select(p => new ProveedorResponseDto
            {
                Id = p.id,
                Nombre = p.nombre
            })
            .FirstOrDefaultAsync();

        if (proveedor == null)
        {
            return NotFound(new
            {
                mensaje = "Proveedor no encontrado."
            });
        }

        return Ok(proveedor);
    }
}
