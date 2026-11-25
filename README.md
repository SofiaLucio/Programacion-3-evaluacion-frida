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
| ORM | Entity Framework Core |
| Documentación | Swagger / OpenAPI |
| Control de versiones | Git y GitHub |

## 1. Objetivo

Desarrollar un backend que permita consultar y administrar la información de un inventario mediante una API REST, utilizando Entity Framework Core para el acceso a datos y LINQ para realizar consultas, filtros, ordenamientos y operaciones sobre la información.

El sistema tendrá como entidad principal los productos y utilizará categorías y proveedores como entidades relacionadas.

## 2. Tecnologías utilizadas

- **C#:** lenguaje de programación.
- **.NET 10:** plataforma de desarrollo.
- **ASP.NET Core Web API:** construcción de servicios REST.
- **Entity Framework Core 9:** mapeo objeto-relacional.
- **Pomelo.EntityFrameworkCore.MySql:** proveedor de MySQL para Entity Framework Core.
- **LINQ:** consultas y manipulación de datos.
- **MySQL 8.0.46:** sistema de gestión de base de datos.
- **Swagger / OpenAPI:** documentación y pruebas de endpoints.
- **Git y GitHub:** control de versiones.
- **Tailscale:** acceso privado al servidor remoto de base de datos.

## 3. Arquitectura y estructura del proyecto

El proyecto utiliza una arquitectura basada en controladores y Entity Framework Core.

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
│   └── (En desarrollo)
│
├── Properties/
│
├── Program.cs
├── appsettings.json
├── InventarioApi.csproj
└── .gitignore
```

*Nota: la estructura se actualizará conforme se implementen los controladores, DTOs y demás componentes.*

### Responsabilidades principales

- **Controllers:** reciben las solicitudes HTTP y gestionan las respuestas de la API.
- **Data:** contiene el contexto de Entity Framework Core y la configuración de acceso a datos.
- **Models:** representa las entidades de la base de datos.
- **DTOs:** permitirán definir los datos que recibe y devuelve la API.
- **Program.cs:** configura los servicios, la conexión a MySQL y Swagger.

## 4. Base de datos

Se utiliza la base de datos existente `programacion_iii_inventario`, proporcionada para la evaluación.

No se realizarán modificaciones a la estructura de la base de datos.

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
git clone URL_DEL_REPOSITORIO
```

Entrar al proyecto:

```bash
cd programacion-3-evaluacion-frida/InventarioApi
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

La dirección local de la aplicación se mostrará en la terminal.

## 6. Documentación y pruebas con Swagger

Swagger se utiliza para documentar, ejecutar y comprobar los endpoints de la API.

Una vez iniciada la aplicación, acceder a:

```text
http://localhost:5000/swagger
```

La dirección y el puerto pueden variar según la configuración de ejecución.

### Endpoint implementado actualmente

| Método | Endpoint | Descripción |
|---|---|---|
| GET | /api/Diagnostico/base-datos | Comprueba la conexión con MySQL. |

### Ejemplo de respuesta

```json
{
  "estado": "Correcto",
  "mensaje": "Conexión con MySQL establecida.",
  "baseDatos": "programacion_iii_inventario"
}
```

## 7. Endpoints funcionales por desarrollar

### Productos

| Método | Endpoint | Funcionalidad |
|---|---|---|
| GET | /api/productos | Consultar productos con filtros y paginación. |
| GET | /api/productos/{id} | Consultar producto por identificador. |
| GET | /api/productos/stock-bajo | Consultar productos con bajo inventario. |
| POST | /api/productos | Registrar un producto. |
| PUT | /api/productos/{id} | Actualizar un producto. |
| DELETE | /api/productos/{id} | Eliminar un producto. |

### Categorías

| Método | Endpoint | Funcionalidad |
|---|---|---|
| GET | /api/categorias | Consultar todas las categorías. |
| GET | /api/categorias/{id} | Consultar categoría por identificador. |

### Proveedores

| Método | Endpoint | Funcionalidad |
|---|---|---|
| GET | /api/proveedores | Consultar todos los proveedores. |
| GET | /api/proveedores/{id} | Consultar proveedor por identificador. |

*Estos endpoints representan el alcance solicitado en la evaluación; se documentarán como implementados una vez que estén desarrollados y probados.*

## 8. Reglas de negocio y validaciones

El sistema deberá cumplir las siguientes reglas:

- El SKU será obligatorio y único.
- El nombre y el precio serán obligatorios.
- El precio no podrá ser negativo.
- La existencia y el stock mínimo no podrán ser negativos.
- Todo producto deberá pertenecer a una categoría existente.
- El proveedor será opcional, pero deberá existir cuando se proporcione.
- Las categorías y los proveedores funcionarán como catálogos de consulta.
- Las respuestas mostrarán los nombres de las categorías y proveedores relacionados.
- Se implementarán filtros, ordenamiento y paginación.
- Se utilizarán DTOs para recibir y devolver información.
- Las consultas a la base de datos se realizarán de forma asíncrona.

## 9. Consultas LINQ

Se utilizará LINQ para implementar operaciones de consulta y manipulación de información.

Entre las operaciones previstas se encuentran:

- `Where`: aplicar filtros.
- `Select`: proyectar información hacia DTOs.
- `OrderBy` y `OrderByDescending`: ordenar resultados.
- `FirstOrDefaultAsync`: buscar registros.
- `AnyAsync`: comprobar existencia de registros.
- `Skip` y `Take`: implementar paginación.

Las consultas se ejecutarán mediante Entity Framework Core.

## 10. Plan de desarrollo

| Etapa | Actividad | Estado |
|---|---|---|
| 1 | Revisar base de datos y establecer conexión. | Completada |
| 2 | Crear proyecto ASP.NET Core Web API. | Completada |
| 3 | Configurar Entity Framework Core y Database First. | Completada |
| 4 | Generar entidades y DbContext. | Completada |
| 5 | Configurar Swagger y diagnóstico de conexión. | Completada |
| 6 | Implementar DTOs y consultas generales. | Pendiente |
| 7 | Desarrollar CRUD de productos. | Pendiente |
| 8 | Implementar catálogos de categorías y proveedores. | Pendiente |
| 9 | Incorporar filtros, ordenamiento y paginación con LINQ. | Pendiente |
| 10 | Realizar pruebas y documentar resultados. | Pendiente |

## 11. Decisiones técnicas y dificultades encontradas

### Conexión al servidor remoto

Se utilizó Tailscale para establecer comunicación privada con el servidor MySQL proporcionado para la evaluación.

Se realizaron pruebas de conectividad y verificación del puerto MySQL antes de configurar la aplicación.

### Generación de entidades

Se utilizó el enfoque Database First de Entity Framework Core para generar automáticamente las entidades y el contexto a partir de la estructura existente de MySQL.

### Protección de credenciales

Se implementó .NET User Secrets para evitar almacenar contraseñas y cadenas de conexión reales en el repositorio.

### Configuración de dependencias

Se revisaron y actualizaron las dependencias de NuGet para mantener una configuración compatible con el proyecto y corregir advertencias de seguridad detectadas.

## 12. Control de versiones

El desarrollo se administra mediante Git y GitHub.

Se utiliza una rama de trabajo para incorporar progresivamente las funcionalidades del proyecto, mediante commits descriptivos y Pull Requests.

La versión final y ejecutable se integrará en la rama `main`.

## 13. Video explicativo y demostración

**Enlace al video:** 

[Agregar aquí el enlace al video de demostración]

El video incluirá:

- Explicación de la arquitectura del proyecto.
- Configuración de Entity Framework Core.
- Funcionamiento de los controladores y DTOs.
- Demostración de los endpoints desde Swagger.
- Explicación de consultas LINQ.
- Pruebas de validaciones y respuestas HTTP.
- Configuración segura de la conexión a MySQL.

## 14. Uso de herramientas de inteligencia artificial

Se utilizó ChatGPT como herramienta de apoyo durante el desarrollo para resolver dudas técnicas, analizar errores, revisar configuraciones y apoyar la documentación.

Las decisiones de implementación, pruebas y comprensión del código forman parte del trabajo desarrollado por la estudiante.

---

**Proyecto académico – Programación III**

Frida Sofia Lucio Méndez  
Evaluación práctica individual.