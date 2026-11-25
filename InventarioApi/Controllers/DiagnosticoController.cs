
using InventarioApi.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace InventarioApi.Controllers;

[ApiController]
[Route("api/[controller]")]
public class DiagnosticoController : ControllerBase
{
    private readonly InventarioContext _context;

    public DiagnosticoController(InventarioContext context)
    {
        _context = context;
    }

    [HttpGet("base-datos")]
    public async Task<IActionResult> VerificarBaseDatos()
    {
        try
        {
            bool conectado = await _context.Database.CanConnectAsync();

            if (!conectado)
            {
                return StatusCode(503, new
                {
                    estado = "Error",
                    mensaje = "No se pudo conectar a MySQL."
                });
            }

            return Ok(new
            {
                estado = "Correcto",
                mensaje = "Conexión con MySQL establecida.",
                baseDatos = "programacion_iii_inventario"
            });
        }
        catch (Exception)
        {
            return StatusCode(503, new
            {
                estado = "Error",
                mensaje = "No se pudo verificar la conexión con MySQL."
            });
        }
    }
}
