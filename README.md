
# DSW1 - Evaluación T2

## Desarrollo de Servicios Web I

Proyecto desarrollado para la evaluación T2 del curso Desarrollo de Servicios Web I de Cibertec.

## Descripción

Sistema de gestión de vehículos desarrollado mediante ASP.NET Core Web API, con conexión a SQL Server utilizando ADO.NET y procedimientos almacenados.

El proyecto permite realizar operaciones CRUD de vehículos y gestionar el proceso de reservas.

## Tecnologías utilizadas

- C#
- ASP.NET Core Web API
- .NET 10
- SQL Server
- ADO.NET
- Microsoft.Data.SqlClient
- Bruno

## Funcionalidades

### Pregunta 1: Mantenimiento CRUD

- Listar vehículos.
- Registrar vehículos.
- Actualizar vehículos.
- Eliminar vehículos.
- Validar campos obligatorios, año, precio y estado.

### Pregunta 2: Gestión de reservas

- Buscar vehículos por marca y modelo.
- Consultar detalle de vehículos.
- Validar disponibilidad.
- Reservar vehículos.
- Finalizar reservas.

## Estructura del proyecto

- `Backend`: código fuente de ASP.NET Core Web API.
- `Bruno`: colección de solicitudes para probar los endpoints.
- `Database`: script SQL para crear la base de datos, tabla y procedimientos almacenados.

## Base de datos

Nombre: `BDVEHICULOS2026`

La configuración de conexión se encuentra en `appsettings.json`.

## Ejecución

1. Ejecutar el script SQL ubicado en `Database`.
2. Abrir la solución del proyecto desde Visual Studio.
3. Configurar la cadena de conexión a SQL Server.
4. Ejecutar el proyecto ASP.NET Core Web API.
5. Importar la colección de Bruno para probar los endpoints.
