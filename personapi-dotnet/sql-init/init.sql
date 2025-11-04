-- =============================================
-- Script DDL convertido de MySQL a SQL Server
-- Base de datos: arq_per_db
-- =============================================

-- Nota: Este script se ejecuta dentro de la base de datos arq_per_db
-- que ya debe existir (creada por el contenedor db-init)

-- =============================================
-- Tabla: persona
-- =============================================
IF OBJECT_ID('persona', 'U') IS NOT NULL DROP TABLE persona;
GO
CREATE TABLE persona (
    cc INT NOT NULL PRIMARY KEY,
    nombre VARCHAR(45) NOT NULL,
    apellido VARCHAR(45) NOT NULL,
    genero CHAR(1) NOT NULL CHECK (genero IN ('M', 'F')),
    edad INT NULL
);
GO

-- =============================================
-- Tabla: profesion
-- =============================================
IF OBJECT_ID('profesion', 'U') IS NOT NULL DROP TABLE profesion;
GO
CREATE TABLE profesion (
    id INT NOT NULL PRIMARY KEY,
    nom VARCHAR(90) NOT NULL,
    des TEXT NULL
);
GO

-- =============================================
-- Tabla: estudios
-- =============================================
IF OBJECT_ID('estudios', 'U') IS NOT NULL DROP TABLE estudios;
GO
CREATE TABLE estudios (
    id_prof INT NOT NULL,
    cc_per INT NOT NULL,
    fecha DATE NULL,
    univer VARCHAR(50) NULL,
    PRIMARY KEY (id_prof, cc_per),
    FOREIGN KEY (cc_per) REFERENCES persona(cc),
    FOREIGN KEY (id_prof) REFERENCES profesion(id)
);
GO

-- =============================================
-- Tabla: telefono
-- =============================================
IF OBJECT_ID('telefono', 'U') IS NOT NULL DROP TABLE telefono;
GO
CREATE TABLE telefono (
    num VARCHAR(15) NOT NULL PRIMARY KEY,
    oper VARCHAR(45) NOT NULL,
    duenio INT NOT NULL,
    FOREIGN KEY (duenio) REFERENCES persona(cc)
);
GO

PRINT '✅ Base de datos arq_per_db creada con todas las tablas correctamente.';
GO