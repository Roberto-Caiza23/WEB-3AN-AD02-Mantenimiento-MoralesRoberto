/* ==========================================================
   AD02 - Mantenimiento automotriz
   Crea la base de datos, tablas, relaciones y datos iniciales.
   Se puede ejecutar varias veces sin duplicar datos.
   ========================================================== */

IF DB_ID('VehiculoDB') IS NULL
    CREATE DATABASE VehiculoDB;
GO

USE VehiculoDB;
GO

/* ---------- Tablas ---------- */

IF OBJECT_ID('dbo.Vehiculos', 'U') IS NULL
BEGIN
    CREATE TABLE dbo.Vehiculos (
        Id          INT IDENTITY(1,1) CONSTRAINT PK_Vehiculos PRIMARY KEY,
        Placa       NVARCHAR(10)  NOT NULL CONSTRAINT UQ_Vehiculos_Placa UNIQUE,
        Marca       NVARCHAR(100) NOT NULL,
        Modelo      NVARCHAR(100) NOT NULL,
        Anio        INT           NOT NULL,
        Kilometraje INT           NOT NULL CONSTRAINT CK_Vehiculos_Km CHECK (Kilometraje >= 0)
    );
END
GO

IF OBJECT_ID('dbo.TiposMantenimiento', 'U') IS NULL
BEGIN
    CREATE TABLE dbo.TiposMantenimiento (
        Id          INT IDENTITY(1,1) CONSTRAINT PK_TiposMantenimiento PRIMARY KEY,
        Nombre      NVARCHAR(100) NOT NULL CONSTRAINT UQ_TiposMantenimiento_Nombre UNIQUE,
        Descripcion NVARCHAR(250) NULL
    );
END
GO

IF OBJECT_ID('dbo.Mantenimientos', 'U') IS NULL
BEGIN
    CREATE TABLE dbo.Mantenimientos (
        Id                  INT IDENTITY(1,1) CONSTRAINT PK_Mantenimientos PRIMARY KEY,
        IdVehiculo          INT          NOT NULL,
        IdTipoMantenimiento INT          NOT NULL,
        Fecha               DATE         NOT NULL,
        Hora                TIME(0)      NOT NULL,
        Kilometraje         INT          NOT NULL,
        Estado              NVARCHAR(20) NOT NULL CONSTRAINT DF_Mantenimientos_Estado DEFAULT 'Pendiente',
        Observaciones       NVARCHAR(500) NULL,
        CONSTRAINT FK_Mantenimientos_Vehiculos
            FOREIGN KEY (IdVehiculo) REFERENCES dbo.Vehiculos(Id),
        CONSTRAINT FK_Mantenimientos_Tipos
            FOREIGN KEY (IdTipoMantenimiento) REFERENCES dbo.TiposMantenimiento(Id),
        CONSTRAINT CK_Mantenimientos_Km CHECK (Kilometraje >= 0),
        CONSTRAINT CK_Mantenimientos_Estado CHECK (Estado IN ('Pendiente', 'En proceso', 'Completado'))
    );
END
GO

/* ---------- Datos iniciales ---------- */

INSERT INTO dbo.Vehiculos (Placa, Marca, Modelo, Anio, Kilometraje)
SELECT v.Placa, v.Marca, v.Modelo, v.Anio, v.Kilometraje
FROM (VALUES
    ('PBA-1234', 'Toyota',    'Corolla', 2018, 65000),
    ('PCD-5678', 'Chevrolet', 'Sail',    2020, 42000),
    ('PEF-9012', 'Kia',       'Rio',     2019, 58000),
    ('PGH-3456', 'Hyundai',   'Tucson',  2021, 31000),
    ('PIJ-7890', 'Nissan',    'Sentra',  2017, 90000)
) AS v (Placa, Marca, Modelo, Anio, Kilometraje)
WHERE NOT EXISTS (SELECT 1 FROM dbo.Vehiculos x WHERE x.Placa = v.Placa);
GO

INSERT INTO dbo.TiposMantenimiento (Nombre, Descripcion)
SELECT t.Nombre, t.Descripcion
FROM (VALUES
    ('Cambio de aceite',        'Cambio de aceite de motor y filtro'),
    ('Revisión de frenos',      'Inspección y cambio de pastillas o discos'),
    ('Alineación y balanceo',   'Ajuste de dirección y balanceo de llantas'),
    ('Revisión general',        'Chequeo completo de niveles, luces y suspensión'),
    ('Cambio de batería',       'Prueba y reemplazo de batería'),
    ('Cambio de llantas',       'Reemplazo y rotación de neumáticos')
) AS t (Nombre, Descripcion)
WHERE NOT EXISTS (SELECT 1 FROM dbo.TiposMantenimiento x WHERE x.Nombre = t.Nombre);
GO

/* ---------- Verificación ---------- */
SELECT * FROM dbo.Vehiculos;
SELECT * FROM dbo.TiposMantenimiento;
SELECT * FROM dbo.Mantenimientos;
GO
