-- 01. Base de datos

-- farmacia

CREATE DATABASE farmacia_maui_db;

USE farmacia_maui_db;

-- 02. Acceso a la base de datos

-- crear user para la conexion de la base de datos
USE master;

CREATE LOGIN farmacia_admin
WITH PASSWORD = 'Admin2003';

USE farmacia_maui_db;

CREATE USER farmacia_admin
FOR LOGIN farmacia_admin;

ALTER ROLE db_owner
ADD MEMBER farmacia_admin;

--

-- 03. Creación de tablas

CREATE TABLE Role (
    IdRol INT IDENTITY(1,1) PRIMARY KEY,
    NombreRol NVARCHAR(50) NOT NULL UNIQUE,
);

CREATE TABLE Usuario (
    IdUsuario INT IDENTITY(1,1) PRIMARY KEY,

    IdRol INT NOT NULL,

    Nombre NVARCHAR(100) NOT NULL,

    Correo NVARCHAR(150) NOT NULL UNIQUE,

    Password NVARCHAR(255) NOT NULL,

    Activo BIT NOT NULL DEFAULT 1,

    FechaRegistro DATETIME2 NOT NULL
        DEFAULT SYSDATETIME(),

    NombreUsuario nvarchar(100),

    CONSTRAINT FK_Usuarios_Roles
        FOREIGN KEY (IdRol)
        REFERENCES Role(IdRol)
);

CREATE TABLE Categoria (
    IdCategoria INT IDENTITY(1,1) PRIMARY KEY,

    NombreCategoria NVARCHAR(100)
        NOT NULL UNIQUE,

    Descripcion NVARCHAR(200) NULL,

    Activo BIT NOT NULL DEFAULT 1
);

CREATE TABLE Producto (
    IdProducto INT IDENTITY(1,1) PRIMARY KEY,

    IdCategoria INT NOT NULL,

    CodigoBarras NVARCHAR(50)
        NOT NULL UNIQUE,

    Nombre NVARCHAR(150) NOT NULL,

    Presentacion NVARCHAR(100) NOT NULL,

    PrecioVenta DECIMAL(10,2) NOT NULL,

    Activo BIT NOT NULL DEFAULT 1,

    CONSTRAINT CK_Productos_PrecioVenta
        CHECK (PrecioVenta >= 0),

    CONSTRAINT FK_Productos_Categorias
        FOREIGN KEY (IdCategoria)
        REFERENCES Categoria(IdCategoria)
);

CREATE TABLE Lote (
    IdLote INT IDENTITY(1,1) PRIMARY KEY,

    IdProducto INT NOT NULL,

    NumeroLote NVARCHAR(50) NOT NULL,

    FechaEntrada DATE NOT NULL
        DEFAULT CAST(GETDATE() AS DATE),

    FechaCaducidad DATE NOT NULL,

    CantidadDisponible INT NOT NULL,

    CONSTRAINT FK_Lotes_Productos
        FOREIGN KEY (IdProducto)
        REFERENCES Producto(IdProducto),

    CONSTRAINT CK_Lotes_Cantidad
        CHECK (CantidadDisponible >= 0),

    CONSTRAINT CK_Lotes_Fechas
        CHECK (FechaCaducidad > FechaEntrada),

    CONSTRAINT UQ_Lotes_Producto_Numero
        UNIQUE (IdProducto, NumeroLote)
);

CREATE TABLE Venta (
    IdVenta INT IDENTITY(1,1) PRIMARY KEY,

    IdUsuario INT NOT NULL,

    FechaVenta DATETIME2 NOT NULL
        DEFAULT SYSDATETIME(),

    Total DECIMAL(12,2) NOT NULL,

    Estado NVARCHAR(20) NOT NULL
        DEFAULT 'Completada',

    CONSTRAINT FK_Ventas_Usuarios
        FOREIGN KEY (IdUsuario)
        REFERENCES Usuario(IdUsuario),

    CONSTRAINT CK_Ventas_Total
        CHECK (Total >= 0),

    CONSTRAINT CK_Ventas_Estado
        CHECK (Estado IN ('Completada', 'Cancelada'))
);

CREATE TABLE DetalleVenta (
    IdDetalleVenta INT IDENTITY(1,1) PRIMARY KEY,

    IdVenta INT NOT NULL,

    IdProducto INT NOT NULL,

    Cantidad INT NOT NULL,

    PrecioUnitario DECIMAL(10,2) NOT NULL,

    Subtotal AS (
        CONVERT(DECIMAL(12,2),
            Cantidad * PrecioUnitario)
    ) PERSISTED,

    CONSTRAINT FK_DetalleVenta_Ventas
        FOREIGN KEY (IdVenta)
        REFERENCES Venta(IdVenta),

    CONSTRAINT FK_DetalleVenta_Producto
        FOREIGN KEY (IdProducto)
        REFERENCES Producto(IdProducto),

    CONSTRAINT CK_DetalleVenta_Cantidad
        CHECK (Cantidad > 0),

    CONSTRAINT CK_DetalleVenta_Precio
        CHECK (PrecioUnitario >= 0)
);

CREATE TABLE DetalleVentaLote (
    IdDetalleVentaLote INT IDENTITY(1,1) PRIMARY KEY,

    IdDetalleVenta INT NOT NULL,

    IdLote INT NOT NULL,

    Cantidad INT NOT NULL,

    CONSTRAINT FK_DetalleVentaLote_Detalle
        FOREIGN KEY (IdDetalleVenta)
        REFERENCES DetalleVenta(IdDetalleVenta),

    CONSTRAINT FK_DetalleVentaLote_Lotes
        FOREIGN KEY (IdLote)
        REFERENCES Lote(IdLote),

    CONSTRAINT CK_DetalleVentaLote_Cantidad
        CHECK (Cantidad > 0),

    CONSTRAINT UQ_DetalleVentaLote
        UNIQUE (IdDetalleVenta, IdLote)
);

-- 04. Datos iniciales

-- INSERTS

INSERT INTO Role (NombreRol)
VALUES
('Administrador'),
('Cajero');

INSERT INTO Categoria
    (NombreCategoria, Descripcion)
VALUES
    ('Analgesicos', 'Medicamentos para aliviar el dolor'),
    ('Antiinflamatorios', 'Medicamentos para reducir la inflamacion'),
    ('Antibioticos', 'Medicamentos para tratar infecciones bacterianas'),
    ('Antihistaminicos', 'Medicamentos para tratar sintomas de alergia');

INSERT INTO Producto (
    IdCategoria,
    CodigoBarras,
    Nombre,
    Presentacion,
    PrecioVenta,
    Activo
)
VALUES
(1, '7501000000001', 'Paracetamol 500 mg', 'Caja con 20 tabletas', 45.00, 1),
(1, '7501000000002', 'Metamizol 500 mg', 'Caja con 10 tabletas', 65.00, 1),
(2, '7501000000003', 'Ibuprofeno 400 mg', 'Caja con 10 tabletas', 55.00, 1),
(2, '7501000000004', 'Naproxeno 500 mg', 'Caja con 15 tabletas', 75.00, 1),
(3, '7501000000005', 'Amoxicilina 500 mg', 'Caja con 12 capsulas', 110.00, 1),
(4, '7501000000006', 'Loratadina 10 mg', 'Caja con 10 tabletas', 40.00, 1);

-- Insert de lote

INSERT INTO Lote (
    IdProducto,
    NumeroLote,
    FechaEntrada,
    FechaCaducidad,
    CantidadDisponible
)
VALUES (
    1,
    'LOT-001',
    '2026-11-20',
    '2027-03-15',
    20
);

-- 05. Usuarios

-- INSERT DE USUARIOS

DECLARE @IdAdmin INT;
DECLARE @IdCajero INT;

SELECT @IdAmin = IdRol
FROM Role
WHERE NombreRol = 'Administrador';

SELECT @IdCajero = IdRol
FROM Role
WHERE NombreRol = 'Cajero';

SELECT * FROM Role;
SELECT * FROM Usuario;
SELECT * FROM Categoria;

IF @IdAdmin IS NULL OR @IdCajero IS NULL
BEGIN
    THROW 50001, 'Primero debes registrar los roles.', 1;
END;

-- Registrar administrador y cajero
-- Sustituir los hashes por valores PBKDF2 reales
-- generados desde .NET antes de ejecutar.

SELECT * FROM Role;

INSERT INTO Usuario (
    IdRol,
    Nombre,
    Correo,
    Password,
    Activo
)
VALUES
(
    1,
    'Samuel Lopez Barrales',
    'samuel@gmail.com',
    '123456',
    1
),
(
    2,
    'Juancho Hernandez Perez',
    'juancho@gmail.com',
    '123456',
    1
);

-- 06. Consultas con INNER JOIN

-- INNER JOINS

-- ver a los usuarios con su rol
SELECT
    u.IdUsuario,
    u.IdRol,
    u.Nombre,
    u.Activo,
    r.NombreRol
FROM Usuario u
INNER JOIN Role r
    ON r.Rol = r.IdRol

-- mostrar a los productos junto de las categorias
SELECT
    p.IdProducto,
    p.Nombre,
    p.Presentacion,
    p.PrecioVenta,
    c.NombreCategoria
FROM Producto p
INNER JOIN Categoria c
    ON p.IdCategoria = c.IdCategoria;

-- 07. Consultas de inventario y ventas

-- CONSULTAS
-- CONSULTAR EXISTENCIAS

SELECT
    p.IdProducto,
    p.Nombre,
    p.Presentacion,
    COALESCE(SUM(l.CantidadDisponible), 0)
        AS ExistenciaTotal
FROM Producto p
LEFT JOIN Lote l
    ON p.IdProducto = l.IdProducto
GROUP BY
    p.IdProducto,
    p.Nombre,
    p.Presentacion;

-- CONSULTAR HISTORIAL DE VENTAS

SELECT
    v.IdVenta,
    v.FechaVenta,
    u.Nombre AS Cajero,
    p.Nombre AS Producto,
    d.Cantidad,
    d.PrecioUnitario,
    d.Subtotal,
    v.Total,
    v.Estado
FROM Venta v
INNER JOIN Usuario u
    ON v.IdUsuario = u.IdUsuario
INNER JOIN DetalleVenta d
    ON v.IdVenta = d.IdVenta
INNER JOIN Producto p
    ON d.IdProducto = p.IdProducto
ORDER BY v.FechaVenta DESC;

-- 08. Venta simulada

-- VENTA SIMULADA
-- 1. CONSULTA DE DATOS

SELECT
    p.IdProducto,
    p.Nombre,
    p.PrecioVenta,
    l.IdLote,
    l.NumeroLote,
    l.CantidadDisponible,
    l.FechaCaducidad
FROM Producto p
INNER JOIN Lote l
    ON p.IdProducto = l.IdProducto
WHERE l.CantidadDisponible > 0
  AND l.FechaCaducidad > CAST(GETDATE() AS DATE)
ORDER BY p.Nombre, l.FechaCaducidad;

-- 2. venta

SET XACT_ABORT ON;

DECLARE @IdUsuario INT;
DECLARE @IdProducto INT;
DECLARE @IdLote INT;
DECLARE @IdVenta INT;
DECLARE @IdDetalle INT;

DECLARE @Cantidad INT = 2;
DECLARE @Precio DECIMAL(10,2);
DECLARE @Total DECIMAL(12,2);

-- 1. Buscar al cajero
SELECT @IdUsuario = IdUsuario
FROM Usuario
WHERE Nombre = 'Juancho Hernandez Perez'
  AND Activo = 1;

-- 2. Buscar el producto y su precio
SELECT
    @IdProducto = IdProducto,
    @Precio = PrecioVenta
FROM Producto
WHERE CodigoBarras = '7501000000001'
  AND Activo = 1;

BEGIN TRY
    BEGIN TRANSACTION;

    -- 3. Validar los datos
    IF @IdUsuario IS NULL
        THROW 50001, 'Cajero no encontrado', 1;

    IF @IdProducto IS NULL
        THROW 50002, 'Producto no encontrado', 1;

    -- 4. Seleccionar un lote vigente
    SELECT TOP (1)
        @IdLote = IdLote
    FROM Lote WITH (UPDLOCK, HOLDLOCK)
    WHERE IdProducto = @IdProducto
      AND CantidadDisponible >= @Cantidad
      AND FechaCaducidad > CAST(GETDATE() AS DATE)
    ORDER BY FechaCaducidad ASC, IdLote ASC;

    IF @IdLote IS NULL
        THROW 50003, 'No hay un lote con suficiente stock', 1;

    -- 5. Calcular total
    SET @Total = @Cantidad * @Precio;

    -- 6. Descontar las cajas
    UPDATE Lote
    SET CantidadDisponible =
        CantidadDisponible - @Cantidad
    WHERE IdLote = @IdLote
      AND CantidadDisponible >= @Cantidad
      AND FechaCaducidad > CAST(GETDATE() AS DATE);

    IF @@ROWCOUNT <> 1
        THROW 50004, 'No se pudo descontar el inventario', 1;

    -- 7. Registrar la venta
    INSERT INTO Venta (IdUsuario, Total)
    VALUES (@IdUsuario, @Total);

    SET @IdVenta = SCOPE_IDENTITY();

    -- 8. Registrar producto vendido
    INSERT INTO DetalleVenta (
        IdVenta,
        IdProducto,
        Cantidad,
        PrecioUnitario
    )
    VALUES (
        @IdVenta,
        @IdProducto,
        @Cantidad,
        @Precio
    );

    SET @IdDetalle = SCOPE_IDENTITY();

    -- 9. Registrar lote utilizado
    INSERT INTO DetalleVentaLote (
        IdDetalleVenta,
        IdLote,
        Cantidad
    )
    VALUES (
        @IdDetalle,
        @IdLote,
        @Cantidad
    );

    -- 10. Confirmar operación
    COMMIT TRANSACTION;

    SELECT
        @IdVenta AS IdVenta,
        @IdUsuario AS IdCajero,
        @IdLote AS IdLoteUtilizado,
        @Cantidad AS CajasVendidas,
        @Total AS TotalVenta;

END TRY
BEGIN CATCH
    IF @@TRANCOUNT > 0
        ROLLBACK TRANSACTION;

    THROW;
END CATCH;

--

SELECT
    p.IdProducto,
    p.Nombre,
    l.IdLote,
    l.NumeroLote,
    l.CantidadDisponible,
    l.FechaCaducidad
FROM Producto p
INNER JOIN Lote l
    ON p.IdProducto = l.IdProducto
WHERE p.CodigoBarras = '7501000000001'
ORDER BY l.FechaCaducidad ASC;

--

SELECT
    v.IdVenta,
    u.Nombre AS Cajero,
    p.Nombre AS Producto,
    d.Cantidad AS CajasVendidas,
    l.NumeroLote,
    dl.Cantidad AS CajasDescontadas,
    l.CantidadDisponible AS CajasRestantes,
    v.Total
FROM Venta v
INNER JOIN Usuario u
    ON v.IdUsuario = u.IdUsuario
INNER JOIN DetalleVenta d
    ON v.IdVenta = d.IdVenta
INNER JOIN Producto p
    ON d.IdProducto = p.IdProducto
INNER JOIN DetalleVentaLote dl
    ON d.IdDetalleVenta = dl.IdDetalleVenta
INNER JOIN Lote l
    ON dl.IdLote = l.IdLote
ORDER BY v.IdVenta DESC;
