using System;
using System.Collections.Generic;

namespace InventarioApi.Models;

public partial class producto
{
    public uint id { get; set; }

    public string sku { get; set; } = null!;

    public string nombre { get; set; } = null!;

    public string? descripcion { get; set; }

    public decimal precio { get; set; }

    public int existencia { get; set; }

    public int stock_minimo { get; set; }

    public uint categoria_id { get; set; }

    public uint? proveedor_id { get; set; }

    public bool? activo { get; set; }

    public DateTime creado_en { get; set; }

    public DateTime actualizado_en { get; set; }

    public virtual categoria categoria { get; set; } = null!;

    public virtual proveedore? proveedor { get; set; }
}
