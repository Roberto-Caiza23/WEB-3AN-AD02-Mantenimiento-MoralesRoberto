IF DB_ID('VehiculoDB') IS NULL
    CREATE DATABASE VehiculoDB;
GO

USE VehiculoDB;
GO

IF OBJECT_ID('dbo.Vehiculos') IS NULL
BEGIN
    CREATE TABLE dbo.Vehiculos (
        Id          INT IDENTITY(1,1) PRIMARY KEY,
        Placa       NVARCHAR(10)  NOT NULL UNIQUE,
        Marca       NVARCHAR(100) NOT NULL,
        Modelo      NVARCHAR(100) NOT NULL,
        Anio        INT           NOT NULL,
        Kilometraje INT           NOT NULL
    );
END
GO
