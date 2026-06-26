-- =============================================================
--  Script de creación de la base de datos de la Biblioteca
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

-- 2) Crear la tabla Libros
IF OBJECT_ID(N'dbo.Libros', N'U') IS NOT NULL
    DROP TABLE dbo.Libros;
GO

CREATE TABLE dbo.Libros
(
    Id              INT             IDENTITY(1,1) NOT NULL,
    Titulo          NVARCHAR(200)   NOT NULL,
    Autor           NVARCHAR(150)   NOT NULL,
    AnioPublicacion INT             NOT NULL,
    Genero          NVARCHAR(100)   NULL,
    NumeroPaginas   INT             NOT NULL,
    Precio          DECIMAL(18,2)   NOT NULL,
    Disponible      BIT             NOT NULL,
    CONSTRAINT PK_Libros PRIMARY KEY (Id)
);
GO

-- 3) Datos de ejemplo
INSERT INTO dbo.Libros (Titulo, Autor, AnioPublicacion, Genero, NumeroPaginas, Precio, Disponible)
VALUES
    (N'Cien años de soledad', N'Gabriel García Márquez', 1967, N'Realismo mágico', 471, 19.99, 1),
    (N'Don Quijote de la Mancha', N'Miguel de Cervantes', 1605, N'Novela', 863, 24.50, 1),
    (N'La sombra del viento', N'Carlos Ruiz Zafón', 2001, N'Misterio', 565, 17.95, 1),
    (N'1984', N'George Orwell', 1949, N'Distopía', 328, 14.99, 0),
    (N'El amor en los tiempos del cólera', N'Gabriel García Márquez', 1985, N'Romance', 348, 16.75, 1),
    (N'Rayuela', N'Julio Cortázar', 1963, N'Novela', 600, 21.00, 1),
    (N'Ficciones', N'Jorge Luis Borges', 1944, N'Cuento', 174, 12.50, 1),
    (N'La casa de los espíritus', N'Isabel Allende', 1982, N'Realismo mágico', 433, 18.20, 0),
    (N'Pedro Páramo', N'Juan Rulfo', 1955, N'Novela', 124, 11.99, 1),
    (N'El túnel', N'Ernesto Sabato', 1948, N'Psicológica', 158, 10.50, 1),
    (N'Crónica de una muerte anunciada', N'Gabriel García Márquez', 1981, N'Novela', 122, 13.40, 1),
    (N'La ciudad y los perros', N'Mario Vargas Llosa', 1963, N'Novela', 419, 15.80, 1);
GO

-- 4) Consulta de verificación
SELECT * FROM dbo.Libros;
GO
