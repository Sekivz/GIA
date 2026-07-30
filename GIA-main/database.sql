CREATE DATABASE IF NOT EXISTS comercializadora_db;
USE comercializadora_db;

CREATE TABLE IF NOT EXISTS producto (
    id INT AUTO_INCREMENT PRIMARY KEY,
    nombre VARCHAR(100) NOT NULL,
    categoria VARCHAR(50) NOT NULL,
    precio INT NOT NULL,
    stock INT NOT NULL
);

INSERT INTO producto (nombre, categoria, precio, stock) VALUES
('Fertilizante Urea Saco 25kg', 'Insumos Agrícolas', 24990, 45),
('Semillas de Tomate Poncho Negro', 'Semillas', 8500, 120),
('Sustrato de Coco Orgánico 50L', 'Sustratos', 18990, 30),
('Sistema de Riego por Goteo 100m', 'Tecnología Riego', 35000, 15);