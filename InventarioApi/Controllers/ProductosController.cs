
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
    // Filtros, ordenamiento y paginación mediante LINQ
    [HttpGet]
    public async Task<IActionResult> ObtenerProductos(
        [FromQuery] string? nombre,
        [FromQuery] uint? categoriaId,
        [FromQuery] uint? proveedorId,
        [FromQuery] bool? activo,
        [FromQuery] decimal? precioMin,
        [FromQuery] decimal? precioMax,
        [FromQuery] string ordenarPor = "id",
        [FromQuery] string direccion = "asc",
        [FromQuery] int pagina = 1,
        [FromQuery] int registrosPorPagina = 10)
    {
        // Validar paginación
        if (pagina < 1 || registrosPorPagina < 1 ||
            registrosPorPagina > 100)
        {
            return BadRequest(new
            {
                mensaje = "La página debe ser mayor a 0 y los registros por página deben estar entre 1 y 100."
            });
        }

        // Validar precios
        if (precioMin < 0 || precioMax < 0 ||
            (precioMin.HasValue && precioMax.HasValue &&
             precioMin.Value > precioMax.Value))
        {
            return BadRequest(new
            {
                mensaje = "El rango de precios indicado no es válido."
            });
        }

        // IMPORTANTE:
        // Trabajamos directamente con las entidades de MySQL.
        // No proyectamos a DTO hasta después de filtrar y paginar.
        var consulta = _context.productos.AsNoTracking();

        // Filtro por nombre
        if (!string.IsNullOrWhiteSpace(nombre))
        {
            consulta = consulta.Where(p =>
                p.nombre.Contains(nombre.Trim()));
        }

        // Filtro por categoría
        if (categoriaId.HasValue)
        {
            consulta = consulta.Where(p =>
                p.categoria_id == categoriaId.Value);
        }

        // Filtro por proveedor
        if (proveedorId.HasValue)
        {
            consulta = consulta.Where(p =>
                p.proveedor_id == proveedorId.Value);
        }

        // Filtro por estado
        if (activo.HasValue)
        {
            consulta = consulta.Where(p =>
                p.activo == activo.Value);
        }

        // Filtro por precio mínimo
        if (precioMin.HasValue)
        {
            consulta = consulta.Where(p =>
                p.precio >= precioMin.Value);
        }

        // Filtro por precio máximo
        if (precioMax.HasValue)
        {
            consulta = consulta.Where(p =>
                p.precio <= precioMax.Value);
        }

        // Contar resultados después de aplicar los filtros
        var totalRegistros = await consulta.CountAsync();

        // Validar ordenamiento
        var orden = ordenarPor.Trim().ToLower();
        var sentido = direccion.Trim().ToLower();

        var camposPermitidos = new[]
        {
            "id", "nombre", "precio",
            "existencia", "sku", "creadoen"
        };

        if (!camposPermitidos.Contains(orden))
        {
            return BadRequest(new
            {
                mensaje = "Campo de ordenamiento no válido."
            });
        }

        if (sentido != "asc" && sentido != "desc")
        {
            return BadRequest(new
            {
                mensaje = "La dirección debe ser 'asc' o 'desc'."
            });
        }

        // Ordenamiento directamente sobre las entidades
        var consultaOrdenada = (orden, sentido) switch
        {
            ("nombre", "asc") => consulta.OrderBy(p => p.nombre),
            ("nombre", "desc") => consulta.OrderByDescending(p => p.nombre),

            ("precio", "asc") => consulta.OrderBy(p => p.precio),
            ("precio", "desc") => consulta.OrderByDescending(p => p.precio),

            ("existencia", "asc") => consulta.OrderBy(p => p.existencia),
            ("existencia", "desc") => consulta.OrderByDescending(p => p.existencia),

            ("sku", "asc") => consulta.OrderBy(p => p.sku),
            ("sku", "desc") => consulta.OrderByDescending(p => p.sku),

            ("creadoen", "asc") => consulta.OrderBy(p => p.creado_en),
            ("creadoen", "desc") => consulta.OrderByDescending(p => p.creado_en),

            ("id", "desc") => consulta.OrderByDescending(p => p.id),
            _ => consulta.OrderBy(p => p.id)
        };

        // Aplicar paginación y después convertir a DTO
        var productos = await consultaOrdenada
            .Skip((pagina - 1) * registrosPorPagina)
            .Take(registrosPorPagina)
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

        // Respuesta paginada
        return Ok(new
        {
            pagina,
            registrosPorPagina,
            totalRegistros,
            totalPaginas = (int)Math.Ceiling(
                totalRegistros / (double)registrosPorPagina),
            datos = productos
        });
    }

// GET: api/productos/stock-bajo
// Consulta productos activos cuya existencia es menor o igual al stock mínimo

    [HttpGet("stock-bajo")]
    public async Task<IActionResult> ObtenerProductosStockBajo()
    {
    // Consultar productos activos cuya existencia es menor o igual al stock mínimo
        var productos = await ConsultarProductos()
            .Where(p => p.Activo == true && p.Existencia <= p.StockMinimo)
            .ToListAsync();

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
