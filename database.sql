-- =====================================================================
--  Portal de Videojuegos - Práctica 4 (Catálogo: interfaz natural y componentes)
--  Script de base de datos: usuarios (login) + catálogo de juegos
--  Ejecutar con:  mysql -u root --default-character-set=utf8mb4 < database.sql
-- =====================================================================

DROP DATABASE IF EXISTS portalvideojuegos;
CREATE DATABASE portalvideojuegos
    CHARACTER SET utf8mb4
    COLLATE utf8mb4_spanish_ci;

USE portalvideojuegos;

-- ---------------------------------------------------------------------
--  Tabla Usuarios (login de la aplicación)
--  La contraseña se guarda como hash SHA-256 (nunca en texto plano).
-- ---------------------------------------------------------------------
CREATE TABLE Usuarios (
    Id          INT AUTO_INCREMENT PRIMARY KEY,
    Nombre      VARCHAR(50)  NOT NULL UNIQUE,
    Contrasena  CHAR(64)     NOT NULL,          -- SHA2(contraseña, 256) en hexadecimal
    FechaAlta   DATETIME     NOT NULL DEFAULT CURRENT_TIMESTAMP
);

INSERT INTO Usuarios (Nombre, Contrasena) VALUES
    ('admin', SHA2('1234', 256)),
    ('uriel', SHA2('admin2026', 256)),
    ('gamer', SHA2('juego123', 256));

-- ---------------------------------------------------------------------
--  Tabla Juegos (catálogo)
--  Caratula: nombre del fichero de imagen dentro de la carpeta Caratulas/
--            de la aplicación (si no existe se muestra una carátula genérica).
-- ---------------------------------------------------------------------
CREATE TABLE Juegos (
    Id          INT AUTO_INCREMENT PRIMARY KEY,
    Titulo      VARCHAR(100)  NOT NULL,
    Plataforma  VARCHAR(30)   NOT NULL,          -- PC, PlayStation, Xbox, Switch
    Genero      VARCHAR(50)   NOT NULL DEFAULT 'Sin género',
    Precio      DECIMAL(6,2)  NOT NULL CHECK (Precio >= 0),
    Caratula    VARCHAR(100)  NULL
);

INSERT INTO Juegos (Titulo, Plataforma, Genero, Precio, Caratula) VALUES
    ('Grand Theft Auto V',       'PlayStation', 'Acción / Mundo abierto', 29.99, 'juego1.jpg'),
    ('Red Dead Redemption 2',    'Xbox',        'Aventura / Western',     39.99, 'juego2.jpg'),
    ('Rocket League',            'PC',          'Deportes / Acción',      19.99, 'juego3.jpg'),
    ('Minecraft',                'PC',          'Sandbox / Construcción', 24.99, 'juego4.jpg'),
    ('Mario Kart 8 Deluxe',      'Switch',      'Carreras',               49.99, 'juego5.jpg'),
    ('Forza Horizon 5',          'Xbox',        'Carreras / Mundo abierto', 14.99, 'juego6.jpg');

-- Comprobación rápida
SELECT COUNT(*) AS TotalJuegos FROM Juegos;
SELECT Id, Titulo, Plataforma, Precio FROM Juegos;
