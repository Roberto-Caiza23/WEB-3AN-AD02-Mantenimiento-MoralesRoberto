# AD02 - CRUD de Mantenimientos de Vehículos

Programación Web 1 - IST Cordillera - Carrera de Desarrollo de Software

Aplicación ASP.NET Core MVC con arquitectura de tres capas y SQL Server (ADO.NET) para gestionar
vehículos y sus mantenimientos (registrar, listar, editar, eliminar y cambiar de estado).

## Requisitos

- Visual Studio 2022 o superior con la carga de trabajo **ASP.NET y desarrollo web**
- .NET SDK compatible con el proyecto (ver `TargetFramework` en `Vehiculo3CapasAN.csproj`)
- SQL Server Express y SQL Server Management Studio (SSMS)

## Instalación y ejecución

1. Clonar el repositorio y abrir `VehiculoAN.sln` en Visual Studio.
2. Abrir `BaseDatos/AD02_Mantenimientos.sql` en SSMS y ejecutarlo. Crea la base `VehiculoDB`,
   las tablas `Vehiculos`, `TiposMantenimiento` y `Mantenimientos`, sus relaciones y los datos
   iniciales (5 vehículos y 6 tipos de mantenimiento).
3. En `appsettings.json`, ajustar el servidor en la cadena de conexión `ConexionVehiculo`
   (por ejemplo `Server=.\\SQLEXPRESS`). Se usa autenticación de Windows, sin usuario ni contraseña.
4. Compilar (`Ctrl + Shift + B`) y ejecutar con el perfil `https`.

## Estructura (tres capas)

| Capa | Carpeta | Contenido |
|---|---|---|
| Presentación | `Controllers`, `Views`, `wwwroot` | Controladores, vistas `.cshtml`, CSS y JavaScript |
| Negocio | `Negocio` | `VehiculoServicio`, `MantenimientoServicio`: reglas y validaciones |
| Datos | `Datos` | Repositorios con ADO.NET (`Microsoft.Data.SqlClient`) y consultas parametrizadas |
| Modelos | `Models` | `Vehiculo`, `TipoMantenimiento`, `Mantenimiento` |

La inyección de dependencias se registra en `Program.cs`.

## Base de datos

- `Vehiculos` (Id, Placa única, Marca, Modelo, Anio, Kilometraje)
- `TiposMantenimiento` (Id, Nombre único, Descripcion)
- `Mantenimientos` (Id, IdVehiculo FK, IdTipoMantenimiento FK, Fecha, Hora, Kilometraje, Estado, Observaciones)

Un vehículo y un tipo de mantenimiento pueden tener varios mantenimientos (relación 1:N).

## Funcionalidades

- Los combobox de **Vehículo** (placa) y **Tipo de mantenimiento** (nombre) se cargan desde SQL Server.
- El **Estado** (Pendiente, En proceso, Completado) se maneja con radio buttons; el botón
  "Avanzar estado" lo cambia desde el listado.
- Validaciones en servidor: campos obligatorios, fecha y hora, kilometraje no negativo, estado válido
  y existencia de las claves foráneas. Si hay errores se repueblan los catálogos.
- Confirmación antes de eliminar. No se puede eliminar un vehículo que tenga mantenimientos.

## Casos de prueba

| N.º | Prueba | Resultado esperado |
|---|---|---|
| 1 | Agregar un tipo en SQL y recargar | El combobox muestra el nuevo tipo |
| 2 | Registrar un mantenimiento válido | Se guarda y aparece en el listado |
| 3 | Enviar datos inválidos o FK inexistente | No guarda y muestra el error |
| 4 | Editar un mantenimiento | Carga datos y combos; persiste los cambios |
| 5 | Eliminar y confirmar | Desaparece del listado y de la BD |
| 6 | Reiniciar la aplicación | Los registros siguen disponibles |

## Autor

Roberto Morales - Tercero "A" Nocturno 
