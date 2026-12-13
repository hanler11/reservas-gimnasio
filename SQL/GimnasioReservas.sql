/* =====================================================================
   SISTEMA DE RESERVAS - GIMNASIO
   Script reproducible: crea base de datos, tablas, procedimientos
   almacenados y datos iniciales. Ejecutar completo en SSMS.
   ===================================================================== */
USE master;
GO
IF DB_ID('GimnasioReservas') IS NULL
    CREATE DATABASE GimnasioReservas;
GO
USE GimnasioReservas;
GO

/* ---------- Limpieza (para poder ejecutar el script varias veces) ---------- */
DROP PROCEDURE IF EXISTS sp_RegistrarReserva;
DROP PROCEDURE IF EXISTS sp_ModificarReserva;
DROP PROCEDURE IF EXISTS sp_ReporteReservas;
DROP PROCEDURE IF EXISTS sp_Reserva_Listar;
DROP PROCEDURE IF EXISTS sp_Reserva_Obtener;
DROP PROCEDURE IF EXISTS sp_Usuario_ObtenerPorCorreo;
DROP PROCEDURE IF EXISTS sp_Usuario_Listar;
DROP PROCEDURE IF EXISTS sp_Usuario_Insertar;
DROP PROCEDURE IF EXISTS sp_Usuario_Actualizar;
DROP PROCEDURE IF EXISTS sp_Servicio_Listar;
DROP PROCEDURE IF EXISTS sp_Servicio_Insertar;
DROP PROCEDURE IF EXISTS sp_Servicio_Actualizar;
DROP PROCEDURE IF EXISTS sp_Servicio_Eliminar;
DROP TABLE IF EXISTS Reservas;
DROP TABLE IF EXISTS Servicios;
DROP TABLE IF EXISTS Usuarios;
GO

/* ---------- Tablas ---------- */
CREATE TABLE Usuarios (
    IdUsuario  INT IDENTITY(1,1) PRIMARY KEY,
    Nombre     NVARCHAR(100) NOT NULL,
    Correo     NVARCHAR(120) NOT NULL UNIQUE,
    Contrasena NVARCHAR(256) NOT NULL,          -- hash SHA-256 (hex)
    Rol        NVARCHAR(20)  NOT NULL
               CONSTRAINT CK_Usuarios_Rol CHECK (Rol IN ('Administrador','Cliente')),
    Estado     BIT NOT NULL CONSTRAINT DF_Usuarios_Estado DEFAULT 1
);
GO
CREATE TABLE Servicios (
    IdServicio  INT IDENTITY(1,1) PRIMARY KEY,
    Nombre      NVARCHAR(100) NOT NULL,
    Descripcion NVARCHAR(250) NULL,
    Precio      DECIMAL(10,2) NOT NULL CONSTRAINT CK_Servicios_Precio CHECK (Precio >= 0),
    Duracion    INT NOT NULL CONSTRAINT CK_Servicios_Duracion CHECK (Duracion > 0), -- minutos
    Estado      BIT NOT NULL CONSTRAINT DF_Servicios_Estado DEFAULT 1
);
GO
CREATE TABLE Reservas (
    IdReserva  INT IDENTITY(1,1) PRIMARY KEY,
    IdUsuario  INT NOT NULL CONSTRAINT FK_Reservas_Usuarios  FOREIGN KEY REFERENCES Usuarios(IdUsuario),
    IdServicio INT NOT NULL CONSTRAINT FK_Reservas_Servicios FOREIGN KEY REFERENCES Servicios(IdServicio),
    FechaHora  DATETIME NOT NULL,
    Estado     NVARCHAR(20) NOT NULL CONSTRAINT DF_Reservas_Estado DEFAULT 'Confirmada'
               CONSTRAINT CK_Reservas_Estado CHECK (Estado IN ('Confirmada','Cancelada','Completada'))
);
GO
CREATE INDEX IX_Reservas_Servicio_Fecha ON Reservas(IdServicio, FechaHora);
GO

/* ---------- Usuarios ---------- */
CREATE PROCEDURE sp_Usuario_ObtenerPorCorreo @Correo NVARCHAR(120)
AS
BEGIN
    SET NOCOUNT ON;
    SELECT IdUsuario, Nombre, Correo, Contrasena, Rol, Estado
    FROM Usuarios WHERE Correo = @Correo;
END
GO
CREATE PROCEDURE sp_Usuario_Listar
AS
BEGIN
    SET NOCOUNT ON;
    SELECT IdUsuario, Nombre, Correo, Contrasena, Rol, Estado
    FROM Usuarios ORDER BY Nombre;
END
GO
CREATE PROCEDURE sp_Usuario_Insertar
    @Nombre NVARCHAR(100), @Correo NVARCHAR(120), @Contrasena NVARCHAR(256),
    @Rol NVARCHAR(20), @Estado BIT, @IdUsuario INT OUTPUT
AS
BEGIN
    SET NOCOUNT ON;
    INSERT INTO Usuarios (Nombre, Correo, Contrasena, Rol, Estado)
    VALUES (@Nombre, @Correo, @Contrasena, @Rol, @Estado);
    SET @IdUsuario = SCOPE_IDENTITY();
END
GO
CREATE PROCEDURE sp_Usuario_Actualizar
    @IdUsuario INT, @Nombre NVARCHAR(100), @Correo NVARCHAR(120),
    @Contrasena NVARCHAR(256) = NULL,      -- NULL = conservar la actual
    @Rol NVARCHAR(20), @Estado BIT
AS
BEGIN
    SET NOCOUNT ON;
    UPDATE Usuarios
    SET Nombre = @Nombre, Correo = @Correo,
        Contrasena = ISNULL(@Contrasena, Contrasena),
        Rol = @Rol, Estado = @Estado
    WHERE IdUsuario = @IdUsuario;
END
GO

/* ---------- Servicios ---------- */
CREATE PROCEDURE sp_Servicio_Listar @SoloActivos BIT = 0
AS
BEGIN
    SET NOCOUNT ON;
    SELECT IdServicio, Nombre, Descripcion, Precio, Duracion, Estado
    FROM Servicios
    WHERE (@SoloActivos = 0 OR Estado = 1)
    ORDER BY Nombre;
END
GO
CREATE PROCEDURE sp_Servicio_Insertar
    @Nombre NVARCHAR(100), @Descripcion NVARCHAR(250) = NULL,
    @Precio DECIMAL(10,2), @Duracion INT, @Estado BIT, @IdServicio INT OUTPUT
AS
BEGIN
    SET NOCOUNT ON;
    INSERT INTO Servicios (Nombre, Descripcion, Precio, Duracion, Estado)
    VALUES (@Nombre, @Descripcion, @Precio, @Duracion, @Estado);
    SET @IdServicio = SCOPE_IDENTITY();
END
GO
CREATE PROCEDURE sp_Servicio_Actualizar
    @IdServicio INT, @Nombre NVARCHAR(100), @Descripcion NVARCHAR(250) = NULL,
    @Precio DECIMAL(10,2), @Duracion INT, @Estado BIT
AS
BEGIN
    SET NOCOUNT ON;
    UPDATE Servicios
    SET Nombre = @Nombre, Descripcion = @Descripcion, Precio = @Precio,
        Duracion = @Duracion, Estado = @Estado
    WHERE IdServicio = @IdServicio;
END
GO
CREATE PROCEDURE sp_Servicio_Eliminar @IdServicio INT
AS
BEGIN
    SET NOCOUNT ON;
    DELETE FROM Servicios WHERE IdServicio = @IdServicio;   -- falla (FK) si tiene reservas
END
GO

/* ---------- Reservas ---------- */
CREATE PROCEDURE sp_RegistrarReserva
    @IdUsuario INT, @IdServicio INT, @FechaHora DATETIME, @IdReserva INT OUTPUT
AS
BEGIN
    SET NOCOUNT ON;
    DECLARE @Duracion INT, @Activo BIT;
    SELECT @Duracion = Duracion, @Activo = Estado FROM Servicios WHERE IdServicio = @IdServicio;

    IF @Duracion IS NULL  THROW 50001, 'El servicio seleccionado no existe.', 1;
    IF @Activo = 0        THROW 50002, 'El servicio esta inactivo y no admite nuevas reservas.', 1;
    IF NOT EXISTS (SELECT 1 FROM Usuarios WHERE IdUsuario = @IdUsuario AND Estado = 1)
                          THROW 50003, 'El usuario no existe o esta inactivo.', 1;
    IF @FechaHora < GETDATE()
                          THROW 50004, 'No se puede reservar en una fecha u hora pasada.', 1;

    DECLARE @Fin DATETIME = DATEADD(MINUTE, @Duracion, @FechaHora);

    BEGIN TRANSACTION;
    IF EXISTS (
        SELECT 1
        FROM Reservas r WITH (UPDLOCK, HOLDLOCK)
        INNER JOIN Servicios s ON s.IdServicio = r.IdServicio
        WHERE r.IdServicio = @IdServicio
          AND r.Estado = 'Confirmada'
          AND r.FechaHora < @Fin
          AND DATEADD(MINUTE, s.Duracion, r.FechaHora) > @FechaHora)
    BEGIN
        ROLLBACK TRANSACTION;
        THROW 50005, 'El horario seleccionado no esta disponible para este servicio (choque con otra reserva).', 1;
    END

    INSERT INTO Reservas (IdUsuario, IdServicio, FechaHora, Estado)
    VALUES (@IdUsuario, @IdServicio, @FechaHora, 'Confirmada');
    SET @IdReserva = SCOPE_IDENTITY();
    COMMIT TRANSACTION;
END
GO

CREATE PROCEDURE sp_ModificarReserva
    @IdReserva INT, @NuevaFechaHora DATETIME = NULL, @NuevoEstado NVARCHAR(20) = NULL
AS
BEGIN
    SET NOCOUNT ON;
    DECLARE @IdServicio INT, @EstadoActual NVARCHAR(20), @Duracion INT;

    SELECT @IdServicio = r.IdServicio, @EstadoActual = r.Estado, @Duracion = s.Duracion
    FROM Reservas r INNER JOIN Servicios s ON s.IdServicio = r.IdServicio
    WHERE r.IdReserva = @IdReserva;

    IF @IdServicio IS NULL THROW 50010, 'La reserva no existe.', 1;
    IF @EstadoActual <> 'Confirmada'
        THROW 50011, 'Solo se pueden modificar reservas en estado Confirmada.', 1;
    IF @NuevoEstado IS NOT NULL AND @NuevoEstado NOT IN ('Confirmada','Cancelada','Completada')
        THROW 50012, 'Estado no valido.', 1;

    BEGIN TRANSACTION;
    IF @NuevaFechaHora IS NOT NULL
    BEGIN
        IF @NuevaFechaHora < GETDATE()
        BEGIN
            ROLLBACK TRANSACTION;
            THROW 50013, 'No se puede reprogramar a una fecha u hora pasada.', 1;
        END
        DECLARE @Fin DATETIME = DATEADD(MINUTE, @Duracion, @NuevaFechaHora);
        IF EXISTS (
            SELECT 1
            FROM Reservas r WITH (UPDLOCK, HOLDLOCK)
            INNER JOIN Servicios s ON s.IdServicio = r.IdServicio
            WHERE r.IdServicio = @IdServicio
              AND r.IdReserva <> @IdReserva              -- no chocar consigo misma
              AND r.Estado = 'Confirmada'
              AND r.FechaHora < @Fin
              AND DATEADD(MINUTE, s.Duracion, r.FechaHora) > @NuevaFechaHora)
        BEGIN
            ROLLBACK TRANSACTION;
            THROW 50014, 'El nuevo horario no esta disponible para este servicio.', 1;
        END
        UPDATE Reservas SET FechaHora = @NuevaFechaHora WHERE IdReserva = @IdReserva;
    END

    IF @NuevoEstado IS NOT NULL
        UPDATE Reservas SET Estado = @NuevoEstado WHERE IdReserva = @IdReserva;
    COMMIT TRANSACTION;
END
GO

CREATE PROCEDURE sp_Reserva_Listar @IdUsuario INT = NULL
AS
BEGIN
    SET NOCOUNT ON;
    SELECT r.IdReserva, r.IdUsuario, u.Nombre AS Cliente, r.IdServicio, s.Nombre AS Servicio,
           r.FechaHora, DATEADD(MINUTE, s.Duracion, r.FechaHora) AS FechaFin,
           s.Duracion, s.Precio, r.Estado
    FROM Reservas r
    INNER JOIN Usuarios u ON u.IdUsuario = r.IdUsuario
    INNER JOIN Servicios s ON s.IdServicio = r.IdServicio
    WHERE (@IdUsuario IS NULL OR r.IdUsuario = @IdUsuario)
    ORDER BY r.FechaHora DESC;
END
GO

CREATE PROCEDURE sp_Reserva_Obtener @IdReserva INT
AS
BEGIN
    SET NOCOUNT ON;
    SELECT r.IdReserva, r.IdUsuario, u.Nombre AS Cliente, u.Correo, r.IdServicio, s.Nombre AS Servicio,
           r.FechaHora, DATEADD(MINUTE, s.Duracion, r.FechaHora) AS FechaFin,
           s.Duracion, s.Precio, r.Estado
    FROM Reservas r
    INNER JOIN Usuarios u ON u.IdUsuario = r.IdUsuario
    INNER JOIN Servicios s ON s.IdServicio = r.IdServicio
    WHERE r.IdReserva = @IdReserva;
END
GO

CREATE PROCEDURE sp_ReporteReservas
    @IdUsuario INT = NULL, @FechaInicio DATETIME, @FechaFin DATETIME, @Estado NVARCHAR(20) = NULL
AS
BEGIN
    SET NOCOUNT ON;
    SELECT r.IdReserva, r.IdUsuario, u.Nombre AS Cliente, r.IdServicio, s.Nombre AS Servicio,
           r.FechaHora, DATEADD(MINUTE, s.Duracion, r.FechaHora) AS FechaFin,
           s.Duracion, s.Precio, r.Estado
    FROM Reservas r
    INNER JOIN Usuarios u ON u.IdUsuario = r.IdUsuario
    INNER JOIN Servicios s ON s.IdServicio = r.IdServicio
    WHERE (@IdUsuario IS NULL OR r.IdUsuario = @IdUsuario)
      AND r.FechaHora >= @FechaInicio
      AND r.FechaHora <  DATEADD(DAY, 1, CAST(@FechaFin AS DATE))
      AND (@Estado IS NULL OR r.Estado = @Estado)
    ORDER BY r.FechaHora;
END
GO

/* ---------- Datos iniciales ----------
   Contrasenas (SHA-256 en hexadecimal, igual que la aplicacion):
     admin@gym.com   -> Admin123
     cliente@gym.com -> Cliente123
*/
INSERT INTO Usuarios (Nombre, Correo, Contrasena, Rol, Estado) VALUES
('Administrador Gym', 'admin@gym.com',
  CONVERT(NVARCHAR(256), HASHBYTES('SHA2_256', CAST('Admin123' AS VARCHAR(50))), 2), 'Administrador', 1),
('Cliente de Prueba', 'cliente@gym.com',
  CONVERT(NVARCHAR(256), HASHBYTES('SHA2_256', CAST('Cliente123' AS VARCHAR(50))), 2), 'Cliente', 1);

INSERT INTO Servicios (Nombre, Descripcion, Precio, Duracion, Estado) VALUES
('Clase de Spinning',        'Ciclismo indoor de alta intensidad.',      500.00, 45, 1),
('Entrenamiento Funcional',  'Circuito de fuerza y resistencia.',        600.00, 60, 1),
('Yoga y Estiramiento',      'Flexibilidad, respiracion y relajacion.',  450.00, 60, 1);

-- Historial de ejemplo (para que los reportes muestren datos)
INSERT INTO Reservas (IdUsuario, IdServicio, FechaHora, Estado) VALUES
(2, 1, DATEADD(DAY, -10, CAST(CAST(GETDATE() AS DATE) AS DATETIME)) + CAST('08:00' AS DATETIME), 'Completada'),
(2, 2, DATEADD(DAY,  -7, CAST(CAST(GETDATE() AS DATE) AS DATETIME)) + CAST('18:00' AS DATETIME), 'Completada'),
(2, 3, DATEADD(DAY,  -5, CAST(CAST(GETDATE() AS DATE) AS DATETIME)) + CAST('07:00' AS DATETIME), 'Cancelada'),
(2, 1, DATEADD(DAY,  -2, CAST(CAST(GETDATE() AS DATE) AS DATETIME)) + CAST('19:00' AS DATETIME), 'Completada'),
(2, 2, DATEADD(DAY,  -1, CAST(CAST(GETDATE() AS DATE) AS DATETIME)) + CAST('17:00' AS DATETIME), 'Cancelada');
GO
PRINT 'Base de datos GimnasioReservas lista.';
GO
