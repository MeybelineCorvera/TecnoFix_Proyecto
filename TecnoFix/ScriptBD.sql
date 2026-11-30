-- =====================================================================
-- TecnoFix San Miguel Centro - Sistema de gestion de solicitudes de mantenimiento
-- Ejecutar completo en SQL Server Management Studio (SSMS)
-- CAMBIOS: Tecnico.IdUsuario (opcional), OrdenServicio.IdUsuario (obligatorio),
--          rol 'Tecnico Jefe' y Usuario.DebeCambiarClave (cambio de clave al ingresar)
-- =====================================================================

CREATE DATABASE TecnoFixD_B;
GO
USE TecnoFixD_B;
GO

CREATE TABLE Cliente (
    Id       INT IDENTITY(1,1) PRIMARY KEY,
    Nombre   NVARCHAR(100) NOT NULL,
    Apellido NVARCHAR(100) NOT NULL,
    Telefono NVARCHAR(15)  NOT NULL,
    Correo   NVARCHAR(100) NULL
);
GO

CREATE TABLE Equipo (
    Id        INT IDENTITY(1,1) PRIMARY KEY,
    IdCliente INT NOT NULL REFERENCES Cliente(Id),
    Tipo      NVARCHAR(50) NOT NULL,   -- Laptop, Computadora de escritorio, Impresora, etc.
    Marca     NVARCHAR(50) NOT NULL,
    Modelo    NVARCHAR(50) NOT NULL,
    Serie     NVARCHAR(50) NULL
);
GO

-- CAMBIO: la tabla Usuario ahora se crea ANTES que Tecnico y OrdenServicio, porque estas la referencian
CREATE TABLE Usuario (
    Id         INT IDENTITY(1,1) PRIMARY KEY,
    NombreUser NVARCHAR(50) NOT NULL UNIQUE,
    Clave      VARCHAR(64)  NOT NULL,   -- hash SHA-256 en hexadecimal, NO texto plano
    Rol        NVARCHAR(20) NOT NULL CHECK (Rol IN ('Administrador','Tecnico','Tecnico Jefe')),   -- NUEVO: Tecnico Jefe
    DebeCambiarClave BIT NOT NULL DEFAULT 0   -- NUEVO: 1 = clave temporal, debe cambiarla al ingresar
);
GO

CREATE TABLE Tecnico (
    Id        INT IDENTITY(1,1) PRIMARY KEY,
    Nombre    NVARCHAR(100) NOT NULL,
    Telefono  NVARCHAR(15)  NULL,
    IdUsuario INT NULL REFERENCES Usuario(Id)   -- NUEVO: cuenta de acceso del tecnico (opcional)
);
GO

-- NUEVO: un usuario solo puede estar ligado a UN tecnico (los NULL no cuentan)
CREATE UNIQUE INDEX UX_Tecnico_IdUsuario ON Tecnico(IdUsuario) WHERE IdUsuario IS NOT NULL;
GO

CREATE TABLE Estado (
    Id     INT PRIMARY KEY,
    Nombre NVARCHAR(30) NOT NULL UNIQUE
);
GO
INSERT INTO Estado (Id, Nombre) VALUES
 (1, 'Recibido'),
 (2, 'En diagnostico'),
 (3, 'En espera de repuesto'),
 (4, 'En reparacion'),
 (5, 'Finalizado'),
 (6, 'Entregado');
GO

CREATE TABLE OrdenServicio (
    Id           INT IDENTITY(1,1) PRIMARY KEY,
    IdEquipo     INT NOT NULL REFERENCES Equipo(Id),
    IdTecnico    INT NULL REFERENCES Tecnico(Id),
    IdEstado     INT NOT NULL REFERENCES Estado(Id) DEFAULT 1,
    FechaIngreso DATETIME NOT NULL DEFAULT GETDATE(),
    Falla        NVARCHAR(300) NOT NULL,
    Diagnostico  NVARCHAR(300) NULL,
    FechaEntrega DATETIME NULL,
    IdUsuario    INT NOT NULL REFERENCES Usuario(Id)   -- NUEVO: usuario que registro la orden
);
GO

-- Usuarios de prueba (cambiar las claves antes de la entrega final)
--   admin   / admin123
--   tecnico / tecnico123
--   jefe    / jefe123   (Tecnico Jefe, ligado a ANA RIVERA)
INSERT INTO Usuario (NombreUser, Clave, Rol) VALUES
 ('admin',   CONVERT(VARCHAR(64), HASHBYTES('SHA2_256', 'admin123'),   2), 'Administrador'),
 ('tecnico', CONVERT(VARCHAR(64), HASHBYTES('SHA2_256', 'tecnico123'), 2), 'Tecnico'),
 ('jefe',    CONVERT(VARCHAR(64), HASHBYTES('SHA2_256', 'jefe123'),    2), 'Tecnico Jefe');
GO

-- Datos de ejemplo para probar formularios, filtros y reportes
-- El usuario 'tecnico' (Id 2) queda ligado a CARLOS MARTINEZ y el usuario 'jefe' (Id 3) a ANA RIVERA
INSERT INTO Tecnico (Nombre, Telefono, IdUsuario) VALUES
 ('CARLOS MARTINEZ', '70000001', 2),
 ('ANA RIVERA',      '70000002', 3),        -- Tecnico Jefe (usuario 'jefe')
 ('JOSE HERNANDEZ',  NULL,       NULL);

INSERT INTO Cliente (Nombre, Apellido, Telefono, Correo) VALUES
 ('MARIA',  'LOPEZ',    '70001234', 'maria.lopez@correo.com'),
 ('JUAN',   'PEREZ',    '71234567', NULL),
 ('ROSA',   'MENDOZA',  '72345678', 'rosa.mendoza@correo.com'),
 ('LUIS',   'GARCIA',   '73456789', NULL),
 ('SOFIA',  'RAMIREZ',  '74567890', 'sofia.ramirez@correo.com');

INSERT INTO Equipo (IdCliente, Tipo, Marca, Modelo, Serie) VALUES
 (1, 'Laptop',                    'HP',      'PAVILION 15',   'SN12345'),
 (1, 'Impresora',                 'EPSON',   'L3150',         'SN22001'),
 (2, 'Computadora de escritorio', 'DELL',    'OPTIPLEX 3080', 'SN33002'),
 (3, 'Laptop',                    'LENOVO',  'IDEAPAD 3',     'SN44003'),
 (4, 'All in one',                'HP',      '24-DF',         'SN55004'),
 (5, 'Laptop',                    'ASUS',    'VIVOBOOK 14',   'SN66005'),
 (5, 'Monitor',                   'SAMSUNG', 'S24F350',       NULL);

-- Ordenes en distintos estados (1 Recibido ... 6 Entregado) con fechas relativas a hoy
-- CAMBIO: la ultima columna es el usuario que registro la orden (1 = admin, 2 = tecnico)
INSERT INTO OrdenServicio (IdEquipo, IdTecnico, IdEstado, FechaIngreso, Falla, Diagnostico, FechaEntrega, IdUsuario) VALUES
 (1, 1,    2, DATEADD(DAY, -2,  GETDATE()), 'NO ENCIENDE',                    'REVISANDO FUENTE DE PODER',               NULL, 2),
 (2, 2,    4, DATEADD(DAY, -4,  GETDATE()), 'NO IMPRIME EN COLOR',            'CABEZAL OBSTRUIDO, SE LIMPIA',            NULL, 1),
 (3, 1,    3, DATEADD(DAY, -6,  GETDATE()), 'SE REINICIA SOLO',               'FALLA EN MEMORIA RAM, SE PIDIO REPUESTO', NULL, 2),
 (4, NULL, 1, GETDATE(),                    'PANTALLA ROTA',                  NULL,                                      NULL, 1),
 (5, 2,    5, DATEADD(DAY, -3,  GETDATE()), 'MUY LENTO',                      'CAMBIO DE DISCO A SSD Y SISTEMA NUEVO',   NULL, 1),
 (6, 3,    6, DATEADD(DAY, -10, GETDATE()), 'TECLADO NO RESPONDE',            'TECLADO CAMBIADO',                        DATEADD(DAY, -7,  GETDATE()), 1),
 (7, 1,    6, DATEADD(DAY, -8,  GETDATE()), 'NO DA IMAGEN',                   'CABLE HDMI DANADO',                       DATEADD(DAY, -6,  GETDATE()), 2),
 (1, 3,    6, DATEADD(DAY, -20, GETDATE()), 'MANTENIMIENTO PREVENTIVO',       'LIMPIEZA Y CAMBIO DE PASTA TERMICA',      DATEADD(DAY, -18, GETDATE()), 1);
GO