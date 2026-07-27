-- Script SQL para el Sistema de Gestión de Biblioteca (SistemaBiblioteca)
-- Basado en las especificaciones del Primer Avance del proyecto.pdf

CREATE DATABASE IF NOT EXISTS biblioteca;
USE biblioteca;

-- Tabla de Usuarios del Sistema (Login y Roles)
CREATE TABLE IF NOT EXISTS usuario_sistema (
    id_sistema_user INT PRIMARY KEY AUTO_INCREMENT,
    username VARCHAR(50) NOT NULL UNIQUE,
    password VARCHAR(100) NOT NULL,
    nombre VARCHAR(100) NOT NULL,
    rol VARCHAR(30) NOT NULL -- Administrador, Bibliotecario, Auxiliar
);

-- Tabla CATEGORIA
CREATE TABLE IF NOT EXISTS categoria (
    id_categoria INT PRIMARY KEY AUTO_INCREMENT,
    nombre VARCHAR(50) NOT NULL,
    descripcion VARCHAR(150)
);

-- Tabla USUARIO (Lectores / Estudiantes / Docentes)
CREATE TABLE IF NOT EXISTS usuario (
    id_usuario INT PRIMARY KEY AUTO_INCREMENT,
    identidad VARCHAR(15) NOT NULL UNIQUE,
    nombre VARCHAR(100) NOT NULL,
    telefono VARCHAR(15),
    correo VARCHAR(100),
    direccion VARCHAR(150),
    tipo_usuario VARCHAR(20) NOT NULL, -- Estudiante, Docente, Administrativo
    estado TINYINT(1) NOT NULL DEFAULT 1 -- 1: Activo, 0: Inactivo
);

-- Tabla LIBRO
CREATE TABLE IF NOT EXISTS libro (
    id_libro INT PRIMARY KEY AUTO_INCREMENT,
    id_categoria INT NOT NULL,
    codigo VARCHAR(15) NOT NULL UNIQUE,
    titulo VARCHAR(150) NOT NULL,
    autor VARCHAR(100) NOT NULL,
    isbn VARCHAR(20) NOT NULL UNIQUE,
    editorial VARCHAR(80),
    anio_publicacion INT,
    cantidad_disponible INT NOT NULL DEFAULT 0,
    ubicacion VARCHAR(30),
    FOREIGN KEY (id_categoria) REFERENCES categoria(id_categoria) ON DELETE RESTRICT ON UPDATE CASCADE
);

-- Tabla PRESTAMO
CREATE TABLE IF NOT EXISTS prestamo (
    id_prestamo INT PRIMARY KEY AUTO_INCREMENT,
    id_usuario INT NOT NULL,
    id_libro INT NOT NULL,
    fecha_prestamo DATE NOT NULL,
    fecha_limite DATE NOT NULL,
    estado VARCHAR(20) NOT NULL DEFAULT 'Activo', -- Activo, Finalizado, Vencido
    FOREIGN KEY (id_usuario) REFERENCES usuario(id_usuario) ON DELETE RESTRICT ON UPDATE CASCADE,
    FOREIGN KEY (id_libro) REFERENCES libro(id_libro) ON DELETE RESTRICT ON UPDATE CASCADE
);

-- Tabla DEVOLUCION
CREATE TABLE IF NOT EXISTS devolucion (
    id_devolucion INT PRIMARY KEY AUTO_INCREMENT,
    id_prestamo INT NOT NULL UNIQUE,
    fecha_devolucion DATE NOT NULL,
    dias_atraso INT NOT NULL DEFAULT 0,
    FOREIGN KEY (id_prestamo) REFERENCES prestamo(id_prestamo) ON DELETE RESTRICT ON UPDATE CASCADE
);

-- Tabla MULTA
CREATE TABLE IF NOT EXISTS multa (
    id_multa INT PRIMARY KEY AUTO_INCREMENT,
    id_prestamo INT NOT NULL UNIQUE,
    monto DECIMAL(10,2) NOT NULL DEFAULT 0.00,
    fecha_generada DATE NOT NULL,
    estado_pago VARCHAR(20) NOT NULL DEFAULT 'Pendiente', -- Pendiente, Pagada
    fecha_pago DATE NULL,
    FOREIGN KEY (id_prestamo) REFERENCES prestamo(id_prestamo) ON DELETE RESTRICT ON UPDATE CASCADE
);

-- Inserts de Datos Iniciales / Semilla para Pruebas

-- 1. Usuarios del Sistema
INSERT IGNORE INTO usuario_sistema (username, password, nombre, rol) VALUES
('admin', 'admin123', 'Administrador General', 'Administrador'),
('biblio', 'biblio123', 'Bibliotecario Principal', 'Bibliotecario'),
('auxiliar', 'aux123', 'Auxiliar de Biblioteca', 'Auxiliar');

-- 2. Categorías
INSERT IGNORE INTO categoria (id_categoria, nombre, descripcion) VALUES
(1, 'Literatura', 'Novelas, cuentos y poesía clásica y moderna'),
(2, 'Ciencia', 'Física, Química, Biología y Ciencias Naturales'),
(3, 'Tecnología', 'Informática, Programación e Ingeniería de Software'),
(4, 'Historia', 'Historia Universal, Historia de Honduras y Geografía');

-- 3. Lectores / Usuarios
INSERT IGNORE INTO usuario (identidad, nombre, telefono, correo, direccion, tipo_usuario, estado) VALUES
('0801-2001-11223', 'María Fernández', '9988-7766', 'maria@correo.com', 'Col. Las Palmas', 'Estudiante', 1),
('0101-1995-00432', 'Carlos Mendoza', '9544-3322', 'carlos@correo.com', 'Barrio El Centro', 'Docente', 1),
('0801-1988-55441', 'Ana Rodríguez', '8877-6655', 'ana@correo.com', 'Col. Alameda', 'Administrativo', 1);

-- 4. Libros
INSERT IGNORE INTO libro (id_categoria, codigo, titulo, autor, isbn, editorial, anio_publicacion, cantidad_disponible, ubicacion) VALUES
(1, 'LIB-001', 'Cien años de soledad', 'Gabriel García Márquez', '978-0307474728', 'Sudamericana', 1967, 5, 'Estante A-12'),
(3, 'LIB-002', 'Clean Code: A Handbook of Agile Software Craftsmanship', 'Robert C. Martin', '978-0132350884', 'Prentice Hall', 2008, 3, 'Estante B-04'),
(2, 'LIB-003', 'Física Universitaria Vol 1', 'Sears y Zemansky', '978-6073221900', 'Pearson', 2013, 4, 'Estante C-01');
