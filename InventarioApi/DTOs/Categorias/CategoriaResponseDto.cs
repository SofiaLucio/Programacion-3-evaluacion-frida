using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace InventarioApi.DTOs.Categorias;

public class CategoriaResponseDto
{
    public uint Id { get; set; }

    public string Nombre { get; set; } = string.Empty;
}
