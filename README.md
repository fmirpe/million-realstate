# RealEstate API

API en .NET 8 para gestión de propiedades inmobiliarias, basada en el modelo ER suministrado en la prueba técnica.

## Tecnologías

- ASP.NET Core Web API (.NET 8)
- Entity Framework Core (SQL Server)
- NUnit (pruebas unitarias)

## Requerimientos cubiertos

- Crear propiedad (Create Property Building)
- Agregar imagen a una propiedad
- Cambiar precio de una propiedad
- Actualizar datos de una propiedad
- Listar propiedades con filtros básicos (nombre, año, rango de precio, propietario)

## Estructura del proyecto

- `RealEstate.Api`: Web API, controllers, DTOs, configuración Swagger.
- `RealEstate.Infrastructure`: entidades (`Owner`, `Property`, `PropertyImage`, `PropertyTrace`) y `RealEstateDbContext`.
- `RealEstate.Tests`: pruebas unitarias de `PropertiesController` con EF Core InMemory y NUnit.

## Base de datos

1. Crear la base de datos `RealEstateDb` en SQL Server.
2. Ejecutar el script SQL de tablas incluido en `db/RealEstate.sql` (modelo ER de la prueba).
3. Configurar la cadena de conexión en `RealEstate.Api/appsettings.json`:

"ConnectionStrings": {
	"DefaultConnection": "Server=157.180.93.114;Database=RealEstateDb;User Id=TU_USUARIO;Password=TU_PASSWORD;TrustServerCertificate=True;"
}


## Ejecutar la API

Desde la raíz de la solución:

dotnet restore
dotnet build
dotnet run --project RealEstate.Api


La documentación Swagger queda disponible en:

- `https://localhost:5001/swagger` (HTTPS)
- `http://localhost:5000/swagger` (HTTP, según configuración)

## Endpoints principales

- `POST /api/properties`  
  Crea una nueva propiedad asociada a un `Owner` existente.

- `POST /api/properties/{id}/images`  
  Agrega una imagen a la propiedad indicada.

- `PUT /api/properties/{id}/price`  
  Actualiza el precio de una propiedad.

- `PUT /api/properties/{id}`  
  Actualiza los datos generales de la propiedad.

- `GET /api/properties`  
  Lista propiedades con filtros opcionales por nombre, año, rango de precio e IdOwner.

## Pruebas unitarias

Las pruebas usan NUnit y EF Core InMemory.

Ejecutar desde la raíz:

dotnet test


Se incluyen tests de ejemplo para:

- Cambio de precio (`ChangePrice`) validando actualización correcta y manejo de Id inválido.
- Filtro por rango de precio en `GetProperties`.

## Decisiones de diseño

Se utilizó ASP.NET Core Web API con .NET 8 y Entity Framework Core sobre SQL Server para cumplir con el stack solicitado, manteniendo una arquitectura sencilla: un proyecto para la API, otro para acceso a datos y uno para pruebas. 

El modelo de datos respeta el diagrama entregado (Owner, Property, PropertyImage, PropertyTrace), configurando las relaciones mediante RealEstateDbContext sin modificar la estructura de tablas.

Para la API se definieron DTOs de entrada y salida en lugar de exponer directamente las entidades de EF Core, evitando ciclos de serialización y acoplamiento fuerte entre la capa de presentación y la de datos. 

La lógica se encapsula principalmente en el PropertiesController, que implementa los casos de uso requeridos: creación de propiedades, gestión de imágenes, actualización de precio, actualización general y listado con filtros.

Las pruebas unitarias se implementaron con NUnit utilizando el proveedor InMemory de EF Core, lo que permite verificar la lógica de negocio (como el cambio de precio y la aplicación de filtros) sin depender de una instancia real de SQL Server, facilitando la ejecución automatizada mediante dotnet test.