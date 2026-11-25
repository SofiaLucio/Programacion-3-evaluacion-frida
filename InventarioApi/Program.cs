
using InventarioApi.Data;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// 1. Configuración de controladores
builder.Services.AddControllers();

// 2. Obtener la cadena de conexión desde User Secrets
var connectionString = builder.Configuration
    .GetConnectionString("Inventario")
    ?? throw new InvalidOperationException(
        "No se encontró la cadena de conexión Inventario."
    );

// 3. Registrar Entity Framework y MySQL
builder.Services.AddDbContext<InventarioContext>(options =>
    options.UseMySql(
        connectionString,
        new MySqlServerVersion(new Version(8, 0, 46))
    )
);

// 4. Configuración de Swagger
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

// 5. Documentación de la API
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();
app.UseAuthorization();
app.MapControllers();

app.Run();
