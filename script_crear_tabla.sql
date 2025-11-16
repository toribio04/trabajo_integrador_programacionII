-- ============================================
-- Script para crear la base de datos y tabla
-- Base de datos: carta_digital_productos_programacionII
-- ============================================

-- Crear la base de datos si no existe
CREATE DATABASE IF NOT EXISTS carta_digital_productos_programacionII
CHARACTER SET utf8mb4
COLLATE utf8mb4_unicode_ci;

-- Usar la base de datos
USE carta_digital_productos_programacionII;

-- Eliminar la tabla si existe (solo para desarrollo, comentar en producción)
-- DROP TABLE IF EXISTS producto;

-- Crear la tabla producto
CREATE TABLE IF NOT EXISTS producto (
    id INT AUTO_INCREMENT PRIMARY KEY,
    nombre VARCHAR(255) NOT NULL,
    precio DECIMAL(10, 2) NOT NULL,
    categoria VARCHAR(100),
    stock INT NOT NULL DEFAULT 0,
    fecha_creacion TIMESTAMP DEFAULT CURRENT_TIMESTAMP,
    fecha_actualizacion TIMESTAMP DEFAULT CURRENT_TIMESTAMP ON UPDATE CURRENT_TIMESTAMP,
    INDEX idx_nombre (nombre),
    INDEX idx_categoria (categoria)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

-- Limpiar datos existentes (opcional, solo para desarrollo)
-- DELETE FROM producto;

-- Insertar datos de prueba (solo si la tabla está vacía)
INSERT INTO producto (nombre, precio, categoria, stock) 
SELECT * FROM (SELECT 'Hamburguesa Clásica' as nombre, 1500.00 as precio, 'Comidas' as categoria, 50 as stock
UNION ALL SELECT 'Pizza Margarita', 2000.00, 'Pizzas', 30
UNION ALL SELECT 'Coca Cola 500ml', 500.00, 'Bebidas', 100
UNION ALL SELECT 'Ensalada César', 1200.00, 'Ensaladas', 25
UNION ALL SELECT 'Milanesa Napolitana', 1800.00, 'Comidas', 40
UNION ALL SELECT 'Agua Mineral', 300.00, 'Bebidas', 80
UNION ALL SELECT 'Pizza 4 Quesos', 2200.00, 'Pizzas', 20
UNION ALL SELECT 'Papas Fritas', 800.00, 'Acompañamientos', 60) AS tmp
WHERE NOT EXISTS (SELECT 1 FROM producto WHERE producto.nombre = tmp.nombre);

-- Verificar los datos insertados
SELECT * FROM producto ORDER BY id;

-- Verificar que la tabla se creó correctamente
SHOW TABLES;

-- Ver la estructura de la tabla
DESCRIBE producto;


