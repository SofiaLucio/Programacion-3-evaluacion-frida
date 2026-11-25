
using InventarioApi.Data;
using InventarioApi.DTOs.Productos;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace InventarioApi.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ProductosController : ControllerBase
{
    private readonly InventarioContext _context;

    public ProductosController(InventarioContext context)
    {
        _context = context;
    }

    // GET: api/productos
    [HttpGet]
    public async Task<ActionResult<IEnumerable<ProductoResponseDto>>> ObtenerProductos()
    {
        var productos = await _context.productos
            .AsNoTracking()
            .Select(p => new ProductoResponseDto
            {
                Id = p.id,
                Sku = p.sku,
                Nombre = p.nombre,
                Descripcion = p.descripcion,
                Precio = p.precio,
                Existencia = p.existencia,
                StockMinimo = p.stock_minimo,
                Activo = p.activo,
                CreadoEn = p.creado_en,
                ActualizadoEn = p.actualizado_en,

                Categoria = new()
                {
                    Id = p.categoria.id,
                    Nombre = p.categoria.nombre
                },

                Proveedor = p.proveedor == null
                    ? null
                    : new()
                    {
                        Id = p.proveedor.id,
                        Nombre = p.proveedor.nombre
                    }
            })
            .ToListAsync();

        return Ok(productos);
    }
}
