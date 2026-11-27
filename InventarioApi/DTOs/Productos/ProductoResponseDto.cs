using InventarioApi.DTOs.Categorias;
using InventarioApi.DTOs.Proveedores;

namespace InventarioApi.DTOs.Productos;

public class ProductoResponseDto
{
    public uint Id { get; set; }

    public string Sku { get; set; } = string.Empty;

    public string Nombre { get; set; } = string.Empty;

    public string? Descripcion { get; set; }

    public decimal Precio { get; set; }

    public int Existencia { get; set; }

    public int StockMinimo { get; set; }

    public bool? Activo { get; set; }

    public DateTime CreadoEn { get; set; }

    public DateTime ActualizadoEn { get; set; }

    public CategoriaResponseDto Categoria { get; set; } = null!;

    public ProveedorResponseDto? Proveedor { get; set; }
}
