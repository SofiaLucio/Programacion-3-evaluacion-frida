using System;
using System.Collections.Generic;

namespace InventarioApi.Models;

public partial class proveedore
{
    public uint id { get; set; }

    public string nombre { get; set; } = null!;

    public string correo { get; set; } = null!;

    public string? telefono { get; set; }

    public bool? activo { get; set; }

    public DateTime creado_en { get; set; }

    public DateTime actualizado_en { get; set; }

    public virtual ICollection<producto> productos { get; set; } = new List<producto>();
}
