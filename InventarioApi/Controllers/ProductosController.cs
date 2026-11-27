
using InventarioApi.Data;
using InventarioApi.DTOs.Productos;
using InventarioApi.Models;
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
        var productos = await ConsultarProductos().ToListAsync();

        return Ok(productos);
    }

    // GET: api/productos/1
    [HttpGet("{id}")]
    public async Task<ActionResult<ProductoResponseDto>> ObtenerProductoPorId(uint id)
    {
        var producto = await ConsultarProductos()
            .FirstOrDefaultAsync(p => p.Id == id);

        if (producto == null)
            return NotFound(new { mensaje = "Producto no encontrado." });

        return Ok(producto);
    }

    // POST: api/productos
    [HttpPost]
    public async Task<ActionResult<ProductoResponseDto>> CrearProducto(
        [FromBody] ProductoCreateDto dto)
    {
        var sku = dto.Sku.Trim();

        var skuExiste = await _context.productos
            .AnyAsync(p => p.sku == sku);

        if (skuExiste)
            return Conflict(new { mensaje = "El SKU ya está registrado." });

        var categoriaExiste = await _context.categorias
            .AnyAsync(c => c.id == dto.CategoriaId);

        if (!categoriaExiste)
            return BadRequest(new { mensaje = "La categoría indicada no existe." });

        if (dto.ProveedorId.HasValue)
        {
            var proveedorExiste = await _context.proveedores
                .AnyAsync(p => p.id == dto.ProveedorId.Value);

            if (!proveedorExiste)
                return BadRequest(new { mensaje = "El proveedor indicado no existe." });
        }

        var nuevoProducto = new producto
        {
            sku = sku,
            nombre = dto.Nombre.Trim(),
            descripcion = dto.Descripcion?.Trim(),
            precio = dto.Precio,
            existencia = dto.Existencia,
            stock_minimo = dto.StockMinimo,
            categoria_id = dto.CategoriaId,
            proveedor_id = dto.ProveedorId,
            activo = dto.Activo
        };

        _context.productos.Add(nuevoProducto);

        await _context.SaveChangesAsync();

        var respuesta = await ConsultarProductos()
            .FirstAsync(p => p.Id == nuevoProducto.id);

        return CreatedAtAction(
            nameof(ObtenerProductoPorId),
            new { id = nuevoProducto.id },
            respuesta
        );
    }

    // PUT: api/productos/1
    [HttpPut("{id}")]
    public async Task<IActionResult> ActualizarProducto(
        uint id,
        [FromBody] ProductoUpdateDto dto)
    {
        var productoExistente = await _context.productos
            .FirstOrDefaultAsync(p => p.id == id);

        if (productoExistente == null)
            return NotFound(new { mensaje = "Producto no encontrado." });

        var sku = dto.Sku.Trim();

        var skuExiste = await _context.productos
            .AnyAsync(p => p.sku == sku && p.id != id);

        if (skuExiste)
            return Conflict(new { mensaje = "El SKU ya pertenece a otro producto." });

        var categoriaExiste = await _context.categorias
            .AnyAsync(c => c.id == dto.CategoriaId);

        if (!categoriaExiste)
            return BadRequest(new { mensaje = "La categoría indicada no existe." });

        if (dto.ProveedorId.HasValue)
        {
            var proveedorExiste = await _context.proveedores
                .AnyAsync(p => p.id == dto.ProveedorId.Value);

            if (!proveedorExiste)
                return BadRequest(new { mensaje = "El proveedor indicado no existe." });
        }

        productoExistente.sku = sku;
        productoExistente.nombre = dto.Nombre.Trim();
        productoExistente.descripcion = dto.Descripcion?.Trim();
        productoExistente.precio = dto.Precio;
        productoExistente.existencia = dto.Existencia;
        productoExistente.stock_minimo = dto.StockMinimo;
        productoExistente.categoria_id = dto.CategoriaId;
        productoExistente.proveedor_id = dto.ProveedorId;
        productoExistente.activo = dto.Activo;

        await _context.SaveChangesAsync();

        return Ok(new { mensaje = "Producto actualizado correctamente." });
    }

    // DELETE: api/productos/1
    [HttpDelete("{id}")]
    public async Task<IActionResult> EliminarProducto(uint id)
    {
        var productoExistente = await _context.productos
            .FirstOrDefaultAsync(p => p.id == id);

        if (productoExistente == null)
            return NotFound(new { mensaje = "Producto no encontrado." });

        _context.productos.Remove(productoExistente);

        await _context.SaveChangesAsync();

        return Ok(new { mensaje = "Producto eliminado correctamente." });
    }

    // Consulta reutilizable para devolver productos con sus relaciones
    private IQueryable<ProductoResponseDto> ConsultarProductos()
    {
        return _context.productos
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
            });
    }
}
