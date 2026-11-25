
using System.ComponentModel.DataAnnotations;

namespace InventarioApi.DTOs.Productos;

public class ProductoUpdateDto
{
    [Required(ErrorMessage = "El SKU es obligatorio.")]
    [StringLength(30)]
    public string Sku { get; set; } = string.Empty;

    [Required(ErrorMessage = "El nombre es obligatorio.")]
    [StringLength(120)]
    public string Nombre { get; set; } = string.Empty;

    [StringLength(500)]
    public string? Descripcion { get; set; }

    [Range(typeof(decimal), "0", "99999999.99")]
    public decimal Precio { get; set; }

    [Range(0, int.MaxValue)]
    public int Existencia { get; set; }

    [Range(0, int.MaxValue)]
    public int StockMinimo { get; set; }

    [Range(1, 4294967295d)]
    public uint CategoriaId { get; set; }

    public uint? ProveedorId { get; set; }

    public bool Activo { get; set; }
}
