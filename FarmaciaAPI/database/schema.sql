/* =====================================================================
   Esquema de farmacia_maui_db
   Corresponde a FarmaciaAPI.Models.FarmaciaDbContext (scaffolded DB-first).

   Ejecutar una vez:
       sqlcmd -b -S localhost,1433 -U <usuario> -P <password> -i database/schema.sql
   O desde SQL Server Management Studio / Azure Data Studio.

   El script es idempotente: se puede volver a ejecutar sin borrar datos.
   ===================================================================== */

SET ANSI_NULLS ON;
SET QUOTED_IDENTIFIER ON;
GO

IF DB_ID(N'farmacia_maui_db') IS NULL
BEGIN
    CREATE DATABASE [farmacia_maui_db];
END
GO

USE [farmacia_maui_db];
GO

/* ------------------------------ Catálogos ----------------------------- */

IF OBJECT_ID(N'dbo.Categoria', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.Categoria
    (
        IdCategoria     INT IDENTITY(1,1) NOT NULL
            CONSTRAINT PK__Categori__A3C02A10FBFB33DE PRIMARY KEY CLUSTERED,
        NombreCategoria NVARCHAR(100) NOT NULL,
        Descripcion     NVARCHAR(200) NULL,
        Activo          BIT NOT NULL
            CONSTRAINT DF_Categoria_Activo DEFAULT ((1))
    );
END
GO

IF OBJECT_ID(N'dbo.Role', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.Role
    (
        IdRol      INT IDENTITY(1,1) NOT NULL
            CONSTRAINT PK__Role__2A49584CDC4CA551 PRIMARY KEY CLUSTERED,
        NombreRol  NVARCHAR(50) NOT NULL
    );
END
GO

IF OBJECT_ID(N'dbo.Usuario', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.Usuario
    (
        IdUsuario      INT IDENTITY(1,1) NOT NULL
            CONSTRAINT PK__Usuario__5B65BF9767C811C6 PRIMARY KEY CLUSTERED,
        IdRol          INT NOT NULL,
        Nombre         NVARCHAR(100) NOT NULL,
        NombreUsuario  NVARCHAR(200) NULL,
        Correo         NVARCHAR(150) NOT NULL,
        [Password]     NVARCHAR(255) NOT NULL,
        Activo         BIT NOT NULL
            CONSTRAINT DF_Usuario_Activo DEFAULT ((1)),
        FechaRegistro  DATETIME2 NOT NULL
            CONSTRAINT DF_Usuario_FechaRegistro DEFAULT (SYSDATETIME()),
        CONSTRAINT FK_Usuarios_Roles FOREIGN KEY (IdRol) REFERENCES dbo.Role (IdRol)
    );
END
GO

IF COL_LENGTH(N'dbo.Usuario', N'NombreUsuario') IS NULL
    ALTER TABLE dbo.Usuario ADD NombreUsuario NVARCHAR(200) NULL;
GO

IF OBJECT_ID(N'dbo.Producto', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.Producto
    (
        IdProducto    INT IDENTITY(1,1) NOT NULL
            CONSTRAINT PK__Producto__0988921085B3BC46 PRIMARY KEY CLUSTERED,
        IdCategoria   INT NOT NULL,
        CodigoBarras  NVARCHAR(50) NOT NULL,
        Nombre        NVARCHAR(150) NOT NULL,
        Presentacion  NVARCHAR(100) NOT NULL,
        PrecioVenta   DECIMAL(10,2) NOT NULL,
        Activo        BIT NOT NULL
            CONSTRAINT DF_Producto_Activo DEFAULT ((1)),
        CONSTRAINT FK_Productos_Categorias FOREIGN KEY (IdCategoria) REFERENCES dbo.Categoria (IdCategoria)
    );
END
GO

IF OBJECT_ID(N'dbo.Lote', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.Lote
    (
        IdLote             INT IDENTITY(1,1) NOT NULL
            CONSTRAINT PK__Lote__38C4EE900FD2FF4E PRIMARY KEY CLUSTERED,
        IdProducto         INT NOT NULL,
        NumeroLote         NVARCHAR(50) NOT NULL,
        FechaEntrada       DATE NOT NULL
            CONSTRAINT DF_Lote_FechaEntrada DEFAULT (CONVERT(DATE, GETDATE())),
        FechaCaducidad     DATE NOT NULL,
        CantidadDisponible INT NOT NULL,
        CONSTRAINT FK_Lotes_Productos FOREIGN KEY (IdProducto) REFERENCES dbo.Producto (IdProducto)
    );
END
GO

IF OBJECT_ID(N'dbo.Venta', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.Venta
    (
        IdVenta     INT IDENTITY(1,1) NOT NULL
            CONSTRAINT PK__Venta__BC1240BDCDF609FC PRIMARY KEY CLUSTERED,
        IdUsuario   INT NOT NULL,
        FechaVenta  DATETIME2 NOT NULL
            CONSTRAINT DF_Venta_FechaVenta DEFAULT (SYSDATETIME()),
        Total       DECIMAL(12,2) NOT NULL,
        Estado      NVARCHAR(20) NOT NULL
            CONSTRAINT DF_Venta_Estado DEFAULT (N'Completada'),
        CONSTRAINT FK_Ventas_Usuarios FOREIGN KEY (IdUsuario) REFERENCES dbo.Usuario (IdUsuario)
    );
END
GO

IF OBJECT_ID(N'dbo.DetalleVenta', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.DetalleVenta
    (
        IdDetalleVenta INT IDENTITY(1,1) NOT NULL
            CONSTRAINT PK__DetalleV__AAA5CEC29E731CA7 PRIMARY KEY CLUSTERED,
        IdVenta        INT NOT NULL,
        IdProducto     INT NOT NULL,
        Cantidad       INT NOT NULL,
        PrecioUnitario DECIMAL(10,2) NOT NULL,
        Subtotal       AS (CONVERT(DECIMAL(12,2), Cantidad * PrecioUnitario)) PERSISTED,
        CONSTRAINT FK_DetalleVenta_Ventas FOREIGN KEY (IdVenta) REFERENCES dbo.Venta (IdVenta),
        CONSTRAINT FK_DetalleVenta_Producto FOREIGN KEY (IdProducto) REFERENCES dbo.Producto (IdProducto)
    );
END
GO

IF OBJECT_ID(N'dbo.DetalleVentaLote', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.DetalleVentaLote
    (
        IdDetalleVentaLote INT IDENTITY(1,1) NOT NULL
            CONSTRAINT PK__DetalleV__BD1F25B0C9B30218 PRIMARY KEY CLUSTERED,
        IdDetalleVenta     INT NOT NULL,
        IdLote             INT NOT NULL,
        Cantidad           INT NOT NULL,
        CONSTRAINT FK_DetalleVentaLote_Detalle FOREIGN KEY (IdDetalleVenta) REFERENCES dbo.DetalleVenta (IdDetalleVenta),
        CONSTRAINT FK_DetalleVentaLote_Lotes FOREIGN KEY (IdLote) REFERENCES dbo.Lote (IdLote)
    );
END
GO

/* ------------------------------- Índices ------------------------------ */

IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name = N'UQ__Categori__A21FBE9FF8F41605' AND object_id = OBJECT_ID(N'dbo.Categoria'))
    CREATE UNIQUE NONCLUSTERED INDEX UQ__Categori__A21FBE9FF8F41605 ON dbo.Categoria (NombreCategoria);
GO

IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name = N'UQ__Role__4F0B537F996E71A7' AND object_id = OBJECT_ID(N'dbo.Role'))
    CREATE UNIQUE NONCLUSTERED INDEX UQ__Role__4F0B537F996E71A7 ON dbo.Role (NombreRol);
GO

IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name = N'UQ__Usuario__60695A19AE0AD7FE' AND object_id = OBJECT_ID(N'dbo.Usuario'))
    CREATE UNIQUE NONCLUSTERED INDEX UQ__Usuario__60695A19AE0AD7FE ON dbo.Usuario (Correo);
GO

IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name = N'UQ__Producto__F61589C8BC823B0D' AND object_id = OBJECT_ID(N'dbo.Producto'))
    CREATE UNIQUE NONCLUSTERED INDEX UQ__Producto__F61589C8BC823B0D ON dbo.Producto (CodigoBarras);
GO

IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name = N'UQ_Lotes_Producto_Numero' AND object_id = OBJECT_ID(N'dbo.Lote'))
    CREATE UNIQUE NONCLUSTERED INDEX UQ_Lotes_Producto_Numero ON dbo.Lote (IdProducto, NumeroLote);
GO

IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name = N'UQ_DetalleVentaLote' AND object_id = OBJECT_ID(N'dbo.DetalleVentaLote'))
    CREATE UNIQUE NONCLUSTERED INDEX UQ_DetalleVentaLote ON dbo.DetalleVentaLote (IdDetalleVenta, IdLote);
GO

/* --------------------------- Datos iniciales -------------------------- */

IF NOT EXISTS (SELECT 1 FROM dbo.Role WHERE NombreRol = N'Administrador')
    INSERT INTO dbo.Role (NombreRol) VALUES (N'Administrador');
GO

IF NOT EXISTS (SELECT 1 FROM dbo.Role WHERE NombreRol = N'Empleado')
    INSERT INTO dbo.Role (NombreRol) VALUES (N'Empleado');
GO

DECLARE @correoAdmin NVARCHAR(150) = N'admin@farmacia.local';
DECLARE @idAdminNuevo INT;
DECLARE @contrasenaTemporal NVARCHAR(32);

SET XACT_ABORT ON;
BEGIN TRANSACTION;

IF NOT EXISTS (SELECT 1 FROM dbo.Usuario WITH (UPDLOCK, HOLDLOCK) WHERE Correo = @correoAdmin)
BEGIN
    SET @contrasenaTemporal = CONVERT(VARCHAR(32), CRYPT_GEN_RANDOM(16), 2);

    INSERT INTO dbo.Usuario (IdRol, Nombre, Correo, [Password], Activo)
    VALUES (
        (SELECT IdRol FROM dbo.Role WHERE NombreRol = N'Administrador'),
        N'Administrador',
        @correoAdmin,
        @contrasenaTemporal,
        1
    );

    SET @idAdminNuevo = CONVERT(INT, SCOPE_IDENTITY());
END

-- Completa los nombres de acceso de las cuentas creadas con el esquema anterior.
UPDATE usuario
SET NombreUsuario = CASE
    WHEN EXISTS (SELECT 1 FROM dbo.Usuario AS ocupado WHERE ocupado.NombreUsuario = candidato.Nombre)
        THEN CONCAT(N'usuario-', usuario.IdUsuario, N'-', CONVERT(NVARCHAR(36), NEWID()))
    ELSE candidato.Nombre
END
FROM dbo.Usuario AS usuario
CROSS APPLY (VALUES (CASE WHEN usuario.Correo = @correoAdmin THEN N'admin' ELSE usuario.Correo END)) AS candidato(Nombre)
WHERE NULLIF(LTRIM(RTRIM(usuario.NombreUsuario)), N'') IS NULL;

COMMIT TRANSACTION;

-- Guarda la contraseña temporal y cámbiala en Mi cuenta después del primer acceso.
IF @idAdminNuevo IS NOT NULL
    SELECT NombreUsuario, @contrasenaTemporal AS ContrasenaTemporal
    FROM dbo.Usuario
    WHERE IdUsuario = @idAdminNuevo;
GO

IF NOT EXISTS (SELECT 1 FROM dbo.Categoria WHERE NombreCategoria = N'Analgésicos')
    INSERT INTO dbo.Categoria (NombreCategoria, Descripcion, Activo)
    VALUES (N'Analgésicos', N'Medicamentos para el alivio del dolor', 1);
GO

IF NOT EXISTS (SELECT 1 FROM dbo.Categoria WHERE NombreCategoria = N'Antibióticos')
    INSERT INTO dbo.Categoria (NombreCategoria, Descripcion, Activo)
    VALUES (N'Antibióticos', N'Medicamentos para infecciones bacterianas', 1);
GO
