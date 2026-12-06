CREATE DATABASE BDVEHICULOS2026;
GO
USE BDVEHICULOS2026;
GO

CREATE TABLE Vehiculos
(
    Id INT IDENTITY(1,1) PRIMARY KEY,
    Placa VARCHAR(10) NOT NULL,
    Marca VARCHAR(60) NOT NULL,
    Modelo VARCHAR(60) NOT NULL,
    Anio INT NOT NULL,
    Precio DECIMAL(10,2) NOT NULL,
    Estado VARCHAR(20) NOT NULL
);
GO


-- =============================================
-- 1. LISTAR VEHICULOS
-- =============================================
CREATE OR ALTER PROCEDURE dbo.usp_ListarVehiculos
AS
BEGIN
    SET NOCOUNT ON;

    SELECT
        Id,
        Placa,
        Marca,
        Modelo,
        Anio,
        Precio,
        Estado
    FROM dbo.Vehiculos
    ORDER BY Id;
END;
GO


-- =============================================
-- 2. REGISTRAR VEHICULO
-- =============================================
CREATE OR ALTER PROCEDURE dbo.usp_RegistrarVehiculo
    @Placa VARCHAR(10),
    @Marca VARCHAR(60),
    @Modelo VARCHAR(60),
    @Anio INT,
    @Precio DECIMAL(10,2),
    @Estado VARCHAR(20)
AS
BEGIN
    SET NOCOUNT ON;

    -- Validar campos obligatorios
    IF @Placa IS NULL OR LTRIM(RTRIM(@Placa)) = ''
       OR @Marca IS NULL OR LTRIM(RTRIM(@Marca)) = ''
       OR @Modelo IS NULL OR LTRIM(RTRIM(@Modelo)) = ''
       OR @Anio IS NULL
       OR @Precio IS NULL
       OR @Estado IS NULL OR LTRIM(RTRIM(@Estado)) = ''
    BEGIN
        THROW 50001, 'Todos los campos son obligatorios.', 1;
    END;

    -- Validar año
    IF @Anio < 1886 OR @Anio > YEAR(GETDATE()) + 1
    BEGIN
        THROW 50002, 'El año del vehículo no es válido.', 1;
    END;

    -- Validar precio
    IF @Precio <= 0
    BEGIN
        THROW 50003, 'El precio debe ser mayor que cero.', 1;
    END;

    -- Validar estado
    IF @Estado NOT IN ('Disponible', 'Reservado', 'Mantenimiento')
    BEGIN
        THROW 50004, 'El estado del vehículo no es válido.', 1;
    END;

    INSERT INTO dbo.Vehiculos
    (
        Placa,
        Marca,
        Modelo,
        Anio,
        Precio,
        Estado
    )
    VALUES
    (
        @Placa,
        @Marca,
        @Modelo,
        @Anio,
        @Precio,
        @Estado
    );

    SELECT CAST(SCOPE_IDENTITY() AS INT) AS Id;
END;
GO


-- =============================================
-- 3. ACTUALIZAR VEHICULO
-- =============================================
CREATE OR ALTER PROCEDURE dbo.usp_ActualizarVehiculo
    @Id INT,
    @Placa VARCHAR(10),
    @Marca VARCHAR(60),
    @Modelo VARCHAR(60),
    @Anio INT,
    @Precio DECIMAL(10,2),
    @Estado VARCHAR(20)
AS
BEGIN
    SET NOCOUNT ON;

    -- Validar identificador
    IF @Id IS NULL OR @Id <= 0
    BEGIN
        THROW 50005, 'El identificador del vehículo no es válido.', 1;
    END;

    -- Verificar existencia
    IF NOT EXISTS (
        SELECT 1
        FROM dbo.Vehiculos
        WHERE Id = @Id
    )
    BEGIN
        THROW 50006, 'El vehículo no existe.', 1;
    END;

    -- Validar campos obligatorios
    IF @Placa IS NULL OR LTRIM(RTRIM(@Placa)) = ''
       OR @Marca IS NULL OR LTRIM(RTRIM(@Marca)) = ''
       OR @Modelo IS NULL OR LTRIM(RTRIM(@Modelo)) = ''
       OR @Anio IS NULL
       OR @Precio IS NULL
       OR @Estado IS NULL OR LTRIM(RTRIM(@Estado)) = ''
    BEGIN
        THROW 50007, 'Todos los campos son obligatorios.', 1;
    END;

    -- Validar año
    IF @Anio < 1886 OR @Anio > YEAR(GETDATE()) + 1
    BEGIN
        THROW 50008, 'El año del vehículo no es válido.', 1;
    END;

    -- Validar precio
    IF @Precio <= 0
    BEGIN
        THROW 50009, 'El precio debe ser mayor que cero.', 1;
    END;

    -- Validar estado
    IF @Estado NOT IN ('Disponible', 'Reservado', 'Mantenimiento')
    BEGIN
        THROW 50010, 'El estado del vehículo no es válido.', 1;
    END;

    UPDATE dbo.Vehiculos
    SET
        Placa = @Placa,
        Marca = @Marca,
        Modelo = @Modelo,
        Anio = @Anio,
        Precio = @Precio,
        Estado = @Estado
    WHERE Id = @Id;

    SELECT 'Vehículo actualizado correctamente.' AS Mensaje;
END;
GO


-- =============================================
-- 4. ELIMINAR VEHICULO
-- =============================================
CREATE OR ALTER PROCEDURE dbo.usp_EliminarVehiculo
    @Id INT
AS
BEGIN
    SET NOCOUNT ON;

    -- Validar identificador
    IF @Id IS NULL OR @Id <= 0
    BEGIN
        THROW 50011, 'El identificador del vehículo no es válido.', 1;
    END;

    -- Verificar existencia
    IF NOT EXISTS (
        SELECT 1
        FROM dbo.Vehiculos
        WHERE Id = @Id
    )
    BEGIN
        THROW 50012, 'El vehículo no existe.', 1;
    END;

    DELETE FROM dbo.Vehiculos
    WHERE Id = @Id;

    SELECT 'Vehículo eliminado correctamente.' AS Mensaje;
END;
GO


-- =============================================
-- 5. BUSCAR VEHICULOS POR MARCA Y MODELO
-- =============================================
CREATE OR ALTER PROCEDURE dbo.usp_BuscarVehiculos
    @Marca VARCHAR(60) = NULL,
    @Modelo VARCHAR(60) = NULL
AS
BEGIN
    SET NOCOUNT ON;

    SELECT
        Id,
        Placa,
        Marca,
        Modelo,
        Anio,
        Precio,
        Estado
    FROM dbo.Vehiculos
    WHERE
        (@Marca IS NULL OR Marca LIKE '%' + @Marca + '%')
        AND
        (@Modelo IS NULL OR Modelo LIKE '%' + @Modelo + '%')
    ORDER BY Id;
END;
GO

-- =============================================
-- 6. CONSULTAR DETALLE DE VEHICULO
-- =============================================
CREATE OR ALTER PROCEDURE dbo.usp_DetalleVehiculo
    @Id INT
AS
BEGIN
    SET NOCOUNT ON;

    IF @Id IS NULL OR @Id <= 0
    BEGIN
        THROW 50013, 'El identificador del vehículo no es válido.', 1;
    END;

    IF NOT EXISTS (
        SELECT 1
        FROM dbo.Vehiculos
        WHERE Id = @Id
    )
    BEGIN
        THROW 50014, 'El vehículo no existe.', 1;
    END;

    SELECT
        Id,
        Placa,
        Marca,
        Modelo,
        Anio,
        Precio,
        Estado
    FROM dbo.Vehiculos
    WHERE Id = @Id;
END;
GO

-- =============================================
-- 7. RESERVAR VEHICULO
-- =============================================
CREATE OR ALTER PROCEDURE dbo.usp_ReservarVehiculo
    @Id INT
AS
BEGIN
    SET NOCOUNT ON;

    IF @Id IS NULL OR @Id <= 0
    BEGIN
        THROW 50015, 'El identificador del vehículo no es válido.', 1;
    END;

    IF NOT EXISTS (
        SELECT 1
        FROM dbo.Vehiculos
        WHERE Id = @Id
    )
    BEGIN
        THROW 50016, 'El vehículo no existe.', 1;
    END;

    IF NOT EXISTS (
        SELECT 1
        FROM dbo.Vehiculos
        WHERE Id = @Id AND Estado = 'Disponible'
    )
    BEGIN
        THROW 50017, 'El vehículo no está disponible para reservar.', 1;
    END;

    UPDATE dbo.Vehiculos
    SET Estado = 'Reservado'
    WHERE Id = @Id;

    SELECT 'Vehículo reservado correctamente.' AS Mensaje;
END;
GO

-- =============================================
-- 8. FINALIZAR RESERVA
-- =============================================
CREATE OR ALTER PROCEDURE dbo.usp_FinalizarReserva
    @Id INT
AS
BEGIN
    SET NOCOUNT ON;

    IF @Id IS NULL OR @Id <= 0
    BEGIN
        THROW 50018, 'El identificador del vehículo no es válido.', 1;
    END;

    IF NOT EXISTS (
        SELECT 1
        FROM dbo.Vehiculos
        WHERE Id = @Id
    )
    BEGIN
        THROW 50019, 'El vehículo no existe.', 1;
    END;

    IF NOT EXISTS (
        SELECT 1
        FROM dbo.Vehiculos
        WHERE Id = @Id AND Estado = 'Reservado'
    )
    BEGIN
        THROW 50020, 'El vehículo no tiene una reserva activa.', 1;
    END;

    UPDATE dbo.Vehiculos
    SET Estado = 'Disponible'
    WHERE Id = @Id;

    SELECT 'Reserva finalizada correctamente.' AS Mensaje;
END;
GO
