-- =============================================================
--  Script de creación de la base de datos de la Biblioteca
--  Práctica 4: catálogo de autores y relación Libro -> Autor
--  Motor: Microsoft SQL Server
--  Autor: Luis Fortuna
-- =============================================================

-- 1) Crear la base de datos si no existe
IF NOT EXISTS (SELECT name FROM sys.databases WHERE name = N'BibliotecaDB')
BEGIN
    CREATE DATABASE BibliotecaDB;
END
GO

USE BibliotecaDB;
GO

-- 2) Eliminar tablas existentes (primero Libros por la clave foránea)
IF OBJECT_ID(N'dbo.Libros', N'U') IS NOT NULL
    DROP TABLE dbo.Libros;
GO

IF OBJECT_ID(N'dbo.Autores', N'U') IS NOT NULL
    DROP TABLE dbo.Autores;
GO

-- 3) Crear la tabla Autores
CREATE TABLE dbo.Autores
(
    Id             INT            IDENTITY(1,1) NOT NULL,
    Nombre         NVARCHAR(100)  NOT NULL,
    Nacionalidad   NVARCHAR(50)   NOT NULL,
    AnioNacimiento INT            NOT NULL,
    CONSTRAINT PK_Autores PRIMARY KEY (Id),
    CONSTRAINT CK_Autores_AnioNacimiento CHECK (AnioNacimiento BETWEEN 1500 AND 2100)
);
GO

-- 4) Crear la tabla Libros con la clave foránea AutorId
CREATE TABLE dbo.Libros
(
    Id              INT             IDENTITY(1,1) NOT NULL,
    Titulo          NVARCHAR(200)   NOT NULL,
    AnioPublicacion INT             NOT NULL,
    Genero          NVARCHAR(50)    NOT NULL,
    NumeroPaginas   INT             NOT NULL,
    Precio          DECIMAL(18,2)   NOT NULL,
    Disponible      BIT             NOT NULL,
    AutorId         INT             NOT NULL,
    CONSTRAINT PK_Libros PRIMARY KEY (Id),
    CONSTRAINT FK_Libros_Autores_AutorId FOREIGN KEY (AutorId) REFERENCES dbo.Autores (Id),
    CONSTRAINT CK_Libros_AnioPublicacion CHECK (AnioPublicacion BETWEEN 1450 AND 2100),
    CONSTRAINT CK_Libros_NumeroPaginas   CHECK (NumeroPaginas > 0),
    CONSTRAINT CK_Libros_Precio          CHECK (Precio >= 0)
);
GO

-- 5) Datos de ejemplo: Autores
INSERT INTO dbo.Autores (Nombre, Nacionalidad, AnioNacimiento)
VALUES
    (N'Gabriel García Márquez', N'Colombiana', 1927),  -- Id 1
    (N'Miguel de Cervantes',    N'Española',   1547),  -- Id 2
    (N'Carlos Ruiz Zafón',      N'Española',   1964),  -- Id 3
    (N'George Orwell',          N'Británica',  1903),  -- Id 4
    (N'Julio Cortázar',         N'Argentina',  1914),  -- Id 5
    (N'Jorge Luis Borges',      N'Argentina',  1899),  -- Id 6
    (N'Isabel Allende',         N'Chilena',    1942),  -- Id 7
    (N'Juan Rulfo',             N'Mexicana',   1917),  -- Id 8
    (N'Ernesto Sabato',         N'Argentina',  1911),  -- Id 9
    (N'Mario Vargas Llosa',     N'Peruana',    1936);  -- Id 10
GO

-- 6) Datos de ejemplo: Libros (AutorId referencia a dbo.Autores)
INSERT INTO dbo.Libros (Titulo, AnioPublicacion, Genero, NumeroPaginas, Precio, Disponible, AutorId)
VALUES
    (N'Cien años de soledad',               1967, N'Realismo mágico', 471, 19.99, 1, 1),
    (N'Don Quijote de la Mancha',           1605, N'Novela',          863, 24.50, 1, 2),
    (N'La sombra del viento',               2001, N'Misterio',        565, 17.95, 1, 3),
    (N'1984',                               1949, N'Distopía',        328, 14.99, 0, 4),
    (N'El amor en los tiempos del cólera',  1985, N'Romance',         348, 16.75, 1, 1),
    (N'Rayuela',                            1963, N'Novela',          600, 21.00, 1, 5),
    (N'Ficciones',                          1944, N'Cuento',          174, 12.50, 1, 6),
    (N'La casa de los espíritus',           1982, N'Realismo mágico', 433, 18.20, 0, 7),
    (N'Pedro Páramo',                       1955, N'Novela',          124, 11.99, 1, 8),
    (N'El túnel',                           1948, N'Psicológica',     158, 10.50, 1, 9),
    (N'Crónica de una muerte anunciada',    1981, N'Novela',          122, 13.40, 1, 1),
    (N'La ciudad y los perros',             1963, N'Novela',          419, 15.80, 1, 10);
GO

-- 7) Consultas de verificación
SELECT * FROM dbo.Autores;
SELECT * FROM dbo.Libros;

-- Libros con el nombre de su autor
SELECT l.Id, l.Titulo, l.AnioPublicacion, l.Genero, a.Nombre AS Autor
FROM dbo.Libros AS l
INNER JOIN dbo.Autores AS a ON a.Id = l.AutorId
ORDER BY l.Id;
GO
