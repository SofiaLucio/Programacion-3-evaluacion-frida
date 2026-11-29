# Sistema de Inventario – API REST

**Evaluación práctica | Programación III**

API REST desarrollada con C# y ASP.NET Core para consultar y administrar información de un sistema de inventario mediante Entity Framework Core, LINQ y una base de datos MySQL existente.

## Información del proyecto

| Dato | Información |
|---|---|
| Alumna | Frida Sofia Lucio Méndez |
| Materia | Programación III |
| Tipo de proyecto | API REST |
| Modalidad | Individual |
| Framework | ASP.NET Core Web API |
| Versión de .NET | 10.0 |
| Base de datos | MySQL 8.0.46 |
| ORM | Entity Framework Core 9 |
| Documentación | Swagger / OpenAPI |
| Control de versiones | Git y GitHub |

## 1. Objetivo

Desarrollar un backend que permita consultar y administrar la información de un inventario mediante una API REST, utilizando Entity Framework Core para el acceso a datos y LINQ para realizar consultas, filtros, ordenamientos y operaciones sobre la información.

El sistema tiene como entidad principal los productos y utiliza categorías y proveedores como entidades relacionadas.

## 2. Tecnologías utilizadas

- **C#:** lenguaje de programación.
- **.NET 10:** plataforma de desarrollo.
- **ASP.NET Core Web API 10:** construcción de servicios REST.
- **Entity Framework Core 9.0.23:** mapeo objeto-relacional.
- **Pomelo.EntityFrameworkCore.MySql 9.0.0:** proveedor de MySQL.
- **LINQ:** consultas y manipulación de datos.
- **MySQL 8.0.46:** sistema de gestión de base de datos.
- **Swashbuckle.AspNetCore 10.3.1:** documentación y pruebas de endpoints.
- **Git y GitHub:** control de versiones.
- **Tailscale:** acceso privado al servidor remoto de base de datos.

## 3. Arquitectura y estructura del proyecto

El proyecto utiliza una arquitectura basada en controladores, modelos, DTOs y Entity Framework Core.

```text
InventarioApi/
│
├── Controllers/
│   ├── DiagnosticoController.cs
│   ├── ProductosController.cs
│   ├── CategoriasController.cs
│   └── ProveedoresController.cs
│
├── Data/
│   └── InventarioContext.cs
│
├── Models/
│   ├── producto.cs
│   ├── categoria.cs
│   └── proveedore.cs
│
├── DTOs/
│   ├── Categorias/
│   │   └── CategoriaResponseDto.cs
│   ├── Productos/
│   │   ├── ProductoCreateDto.cs
│   │   ├── ProductoResponseDto.cs
│   │   └── ProductoUpdateDto.cs
│   └── Proveedores/
│       └── ProveedorResponseDto.cs
│
├── Models/
|
├── obj/
|
├── Properties/
│
├── Program.cs
├── appsettings.json
├── InventarioApi.csproj
└── .gitignore
```

### Responsabilidades principales

- **Controllers:** reciben las solicitudes HTTP y gestionan las respuestas de la API.
- **Data:** contiene el contexto de Entity Framework Core y la configuración de acceso a datos.
- **Models:** representa las entidades de la base de datos.
- **DTOs:** definen los datos que recibe y devuelve la API.
- **Program.cs:** configura los servicios, la conexión a MySQL y Swagger.

## 4. Base de datos

Se utiliza la base de datos existente `programacion_iii_inventario`, proporcionada para la evaluación.

No se realizan modificaciones a la estructura de la base de datos.

### Tablas utilizadas

| Tabla | Descripción |
|---|---|
| productos | Almacena la información de los productos. |
| categorias | Contiene las categorías disponibles. |
| proveedores | Almacena la información de los proveedores. |

### Estructura de relaciones

- Un producto pertenece obligatoriamente a una categoría.
- Un producto puede tener un proveedor asociado.
- Una categoría puede estar relacionada con múltiples productos.
- Un proveedor puede estar relacionado con múltiples productos.

### Campos principales de productos

- id
- sku
- nombre
- descripcion
- precio
- existencia
- stock_minimo
- categoria_id
- proveedor_id
- activo
- creado_en
- actualizado_en

## 5. Configuración del entorno

### Requisitos previos

- Windows, Linux o macOS.
- .NET SDK 10.0.
- MySQL 8.0 o superior.
- Acceso autorizado al servidor mediante Tailscale.
- Git.
- Visual Studio Code o Visual Studio.
- MySQL Workbench (recomendado).

### Clonar el repositorio

```bash
git clone https://github.com/SofiaLucio/Programacion-3-evaluacion-frida.git
```

Entrar al proyecto:

```bash
cd Programacion-3-evaluacion-frida/InventarioApi
```

### Restaurar dependencias

```bash
dotnet restore
```

### Configurar la conexión a MySQL

La aplicación utiliza .NET User Secrets para almacenar las credenciales de conexión sin exponerlas en el repositorio.

Inicializar User Secrets:

```bash
dotnet user-secrets init
```

Configurar la cadena de conexión:

```bash
dotnet user-secrets set "ConnectionStrings:Inventario" "Server=IP_DEL_SERVIDOR;Port=PUERTO;Database=programacion_iii_inventario;User ID=USUARIO;Password=CONTRASEÑA;"
```

Los valores de IP, puerto, usuario y contraseña deberán ser proporcionados por el administrador del servidor.

La computadora deberá tener acceso autorizado a la red Tailscale y al puerto MySQL correspondiente.

### Ejecutar la aplicación

En PowerShell:

```powershell
$env:ASPNETCORE_ENVIRONMENT = "Development"
dotnet run
```

La dirección y el puerto de ejecución se muestran en la terminal.

En el entorno local utilizado durante las pruebas:

```text
http://localhost:5122
```

## 6. Documentación y pruebas con Swagger

Swagger se utiliza para documentar, ejecutar y comprobar los endpoints de la API.

Una vez iniciada la aplicación, acceder a:

```text
http://localhost:5122/swagger
```

El puerto puede variar según la configuración de ejecución.

### Diagnóstico de conexión

| Método | Endpoint | Descripción |
|---|---|---|
| GET | /api/Diagnostico/base-datos | Comprueba la conexión con MySQL. |

Respuesta comprobada:

```json
{
  "estado": "Correcto",
  "mensaje": "Conexión con MySQL establecida.",
  "baseDatos": "programacion_iii_inventario"
}
```

### Productos

| Método | Endpoint | Funcionalidad |
|---|---|---|
| GET | /api/Productos | Consultar productos con filtros, ordenamiento y paginación. |
| GET | /api/Productos/{id} | Consultar producto por identificador. |
| GET | /api/Productos/stock-bajo | Consultar productos con bajo inventario. |
| POST | /api/Productos | Registrar un producto. |
| PUT | /api/Productos/{id} | Actualizar un producto. |
| DELETE | /api/Productos/{id} | Eliminar un producto. |

### Categorías

| Método | Endpoint | Funcionalidad |
|---|---|---|
| GET | /api/Categorias | Consultar todas las categorías. |
| GET | /api/Categorias/{id} | Consultar categoría por identificador. |

### Proveedores

| Método | Endpoint | Funcionalidad |
|---|---|---|
| GET | /api/Proveedores | Consultar todos los proveedores. |
| GET | /api/Proveedores/{id} | Consultar proveedor por identificador. |

## 7. Filtros, ordenamiento y paginación

El endpoint de consulta de productos permite utilizar los siguientes parámetros:

| Parámetro | Descripción |
|---|---|
| nombre | Filtra por nombre del producto. |
| categoriaId | Filtra por identificador de categoría. |
| proveedorId | Filtra por identificador de proveedor. |
| activo | Filtra productos activos o inactivos. |
| precioMin | Establece el precio mínimo. |
| precioMax | Establece el precio máximo. |
| ordenarPor | Campo por el cual se ordenan los resultados. |
| direccion | Dirección ascendente (`asc`) o descendente (`desc`). |
| pagina | Número de página solicitada. |
| registrosPorPagina | Cantidad de productos por página. |

### Ejemplo de consulta combinada

```http
GET /api/Productos?categoriaId=8&activo=true&precioMin=200&precioMax=800&ordenarPor=precio&direccion=asc&pagina=1&registrosPorPagina=10
```

La respuesta incluye:

- Página actual.
- Registros por página.
- Total de registros encontrados.
- Total de páginas.
- Lista de productos resultantes.

## 8. Productos con bajo inventario

El endpoint:

```http
GET /api/Productos/stock-bajo
```

Permite consultar los productos activos cuya existencia es menor o igual al stock mínimo establecido.

La consulta utiliza LINQ mediante las condiciones:

```csharp
p.Activo == true && p.Existencia <= p.StockMinimo
```

La respuesta devuelve los productos que cumplen ambas condiciones, incluyendo la información de sus categorías y proveedores relacionados.

## 9. Reglas de negocio y validaciones

El sistema contempla las siguientes reglas:

- El SKU será obligatorio y único.
- El nombre y el precio serán obligatorios.
- El precio no podrá ser negativo.
- La existencia y el stock mínimo no podrán ser negativos.
- Todo producto deberá pertenecer a una categoría existente.
- El proveedor será opcional, pero deberá existir cuando se proporcione.
- Las categorías y los proveedores funcionan como catálogos de consulta.
- Las respuestas muestran los nombres de las categorías y proveedores relacionados.
- Se implementan filtros, ordenamiento y paginación.
- Se utilizan DTOs para recibir y devolver información.
- Las consultas a la base de datos se realizan de forma asíncrona.

### Validaciones HTTP comprobadas

| Situación | Código HTTP |
|---|---|
| Solicitud correcta | 200 OK |
| Registro creado | 201 Created |
| Registro no encontrado | 404 Not Found |
| Datos o parámetros inválidos | 400 Bad Request |
| SKU duplicado | 409 Conflict |

## 10. Consultas LINQ

Se utiliza LINQ para implementar operaciones de consulta y manipulación de información.

Entre las operaciones utilizadas se encuentran:

- `Where`: aplicar filtros.
- `Select`: proyectar información hacia DTOs.
- `OrderBy` y `OrderByDescending`: ordenar resultados.
- `FirstOrDefaultAsync`: buscar registros.
- `AnyAsync`: comprobar existencia de registros.
- `CountAsync`: contar registros.
- `Skip` y `Take`: implementar paginación.
- `ToListAsync`: ejecutar consultas y obtener resultados.

Las consultas se ejecutan mediante Entity Framework Core.

## 11. Pruebas realizadas

Se realizaron pruebas desde Swagger para comprobar el funcionamiento de los endpoints y las consultas.

### Pruebas de consulta

- Consulta general de productos.
- Consulta de producto por identificador.
- Filtro por nombre.
- Filtro por categoría.
- Filtro por proveedor.
- Filtro por estado.
- Filtro por precio mínimo y máximo.
- Combinación de múltiples filtros.
- Ordenamiento ascendente.
- Ordenamiento descendente.
- Paginación de resultados.
- Combinación de filtros, ordenamiento y paginación.
- Consulta de productos con bajo inventario.
- Consulta de categorías y proveedores.
- Diagnóstico de conexión con MySQL.

### Pruebas de validaciones

- Página igual a cero.
- Cantidad de registros por página superior al límite permitido.
- Precio mínimo negativo.
- Rango de precios invertido.
- Campo de ordenamiento no permitido.
- Dirección de ordenamiento inválida.

Las pruebas de parámetros inválidos devolvieron respuestas HTTP 400, mientras que las consultas correctas devolvieron HTTP 200.

## 12. Plan de desarrollo

| Etapa | Actividad | Estado |
|---|---|---|
| 1 | Revisar base de datos y establecer conexión. | Completada |
| 2 | Crear proyecto ASP.NET Core Web API. | Completada |
| 3 | Configurar Entity Framework Core y Database First. | Completada |
| 4 | Generar entidades y DbContext. | Completada |
| 5 | Configurar Swagger y diagnóstico de conexión. | Completada |
| 6 | Implementar DTOs y consultas generales. | Completada |
| 7 | Desarrollar CRUD de productos. | Completada |
| 8 | Implementar consultas de categorías y proveedores. | Completada |
| 9 | Incorporar filtros, ordenamiento y paginación con LINQ. | Completada |
| 10 | Realizar pruebas y documentar resultados. | En revisión final |

## 13. Decisiones técnicas y dificultades encontradas

### Conexión al servidor remoto

Se utilizó Tailscale para establecer comunicación privada con el servidor MySQL proporcionado para la evaluación.

Se realizaron pruebas de conectividad y verificación del puerto MySQL antes de configurar la aplicación.

### Generación de entidades

Se utilizó el enfoque Database First de Entity Framework Core para generar las entidades y el contexto a partir de la estructura existente de MySQL.

### Protección de credenciales

Se implementó .NET User Secrets para evitar almacenar contraseñas y cadenas de conexión reales en el repositorio.

### Consultas y filtros

Durante el desarrollo se presentó un problema de traducción de consultas LINQ a SQL al filtrar después de proyectar los resultados a DTOs.

Se corrigió realizando los filtros, el ordenamiento y la paginación directamente sobre las entidades de Entity Framework Core, dejando la proyección a DTO para el final de la consulta.

### Configuración de dependencias

Se revisaron y actualizaron las dependencias de NuGet para mantener una configuración compatible con el proyecto y corregir advertencias de seguridad detectadas.

## 14. Control de versiones

El desarrollo se administra mediante Git y GitHub.

Repositorio:

https://github.com/SofiaLucio/Programacion-3-evaluacion-frida

Rama de trabajo:

`feature/inventario-api`

Se utilizan commits descriptivos para registrar los cambios realizados y mantener un historial del desarrollo.

La versión final se integrará en la rama `main` mediante Pull Request.

## 15. Video explicativo y demostración

**Enlace al video:** 

https://1drv.ms/v/c/c1d74f3abd5dc861/IQCg-ze2MCeUSba0zGAXeMI7AXhAEuYgeQTtaBoo-TwJI0g

El video incluirá:

- Explicación de la arquitectura del proyecto.
- Configuración de Entity Framework Core.
- Funcionamiento de los controladores y DTOs.
- Demostración de los endpoints desde Swagger.
- Explicación de consultas LINQ.
- Pruebas de filtros, ordenamiento y paginación.
- Pruebas de validaciones y respuestas HTTP.
- Configuración segura de la conexión a MySQL.

## 16. Uso de herramientas de inteligencia artificial

Se utilizó ChatGPT como herramienta de apoyo durante el desarrollo para resolver dudas técnicas, analizar errores, revisar configuraciones y apoyar la documentación.

Las decisiones de implementación, pruebas y comprensión del código forman parte del trabajo desarrollado por la estudiante.

---

**Proyecto académico – Programación III**

Frida Sofia Lucio Méndez  
Evaluación práctica individual.
