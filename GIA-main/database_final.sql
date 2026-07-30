-- Estructura Oficial para Comercializadora Arica S.A.
CREATE DATABASE IF NOT EXISTS gia_enterprise CHARACTER SET utf8mb4 COLLATE utf8mb4_unicode_ci;
USE gia_enterprise;

-- 1. Tabla de Categorías (Exigido en Clase 2)
CREATE TABLE IF NOT EXISTS Categorias (
    Id INT AUTO_INCREMENT PRIMARY KEY,
    Nombre VARCHAR(100) NOT NULL UNIQUE
) ENGINE=InnoDB;

-- 2. Tabla de Productos (Mínimos requeridos en Fase 2)
CREATE TABLE IF NOT EXISTS Productos (
    Id INT AUTO_INCREMENT PRIMARY KEY,
    Nombre VARCHAR(150) NOT NULL,
    CategoriaId INT NOT NULL,
    Stock INT NOT NULL DEFAULT 0,
    Precio DECIMAL(10,2) NOT NULL DEFAULT 0.00,
    FOREIGN KEY (CategoriaId) REFERENCES Categorias(Id) ON DELETE RESTRICT
) ENGINE=InnoDB;

-- 3. Tabla de Usuarios (Para Inicio de Sesión Seguro)
CREATE TABLE IF NOT EXISTS Usuarios (
    Id INT AUTO_INCREMENT PRIMARY KEY,
    Nombre VARCHAR(100) NOT NULL,
    Username VARCHAR(50) NOT NULL UNIQUE,
    Password VARCHAR(255) NOT NULL,
    Rol VARCHAR(50) NOT NULL DEFAULT 'Operador'
) ENGINE=InnoDB;

-- 4. Tabla de Historial de Stock (Operación más crítica - Registro Temporal)
CREATE TABLE IF NOT EXISTS HistorialStock (
    Id INT AUTO_INCREMENT PRIMARY KEY,
    ProductoId INT NOT NULL,
    CantidadIncrementada INT NOT NULL,
    FechaHora DATETIME DEFAULT CURRENT_TIMESTAMP,
    FOREIGN KEY (ProductoId) REFERENCES Productos(Id) ON DELETE CASCADE
) ENGINE=InnoDB;

-- Poblado de datos iniciales para pruebas obligatorias de la rúbrica
INSERT IGNORE INTO Categorias (Id, Nombre) VALUES (1, 'Semillas'), (2, 'Fertilizantes'), (3, 'Herramientas');
INSERT IGNORE INTO Usuarios (Nombre, Username, Password, Rol) VALUES ('Sergio Jesus', 'sergio', 'admin123', 'Administrador');
INSERT IGNORE INTO Productos (Nombre, CategoriaId, Stock, Precio) VALUES ('Urea Granulada Saco', 2, 50, 24990.00);
