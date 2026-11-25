
using System.ComponentModel.DataAnnotations;

namespace InventarioApi.DTOs.Productos;

public class ProductoCreateDto
{
    [Required(ErrorMessage = "El SKU es obligatorio.")]
    [StringLength(30, ErrorMessage = "El SKU no puede superar los 30 caracteres.")]
    public string Sku { get; set; } = string.Empty;

    [Required(ErrorMessage = "El nombre es obligatorio.")]
    [StringLength(120, ErrorMessage = "El nombre no puede superar los 120 caracteres.")]
    public string Nombre { get; set; } = string.Empty;

    [StringLength(500, ErrorMessage = "La descripción no puede superar los 500 caracteres.")]
    public string? Descripcion { get; set; }

    [Range(typeof(decimal), "0", "99999999.99",
        ErrorMessage = "El precio debe ser mayor o igual a cero.")]
    public decimal Precio { get; set; }

    [Range(0, int.MaxValue,
        ErrorMessage = "La existencia no puede ser negativa.")]
    public int Existencia { get; set; }

    [Range(0, int.MaxValue,
        ErrorMessage = "El stock mínimo no puede ser negativo.")]
    public int StockMinimo { get; set; }

    [Range(1, 4294967295d,
        ErrorMessage = "Debe seleccionar una categoría válida.")]
    public uint CategoriaId { get; set; }

    public uint? ProveedorId { get; set; }

    public bool Activo { get; set; } = true;
}
