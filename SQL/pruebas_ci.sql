/* Pruebas automaticas de las reglas de negocio (se ejecutan en GitHub Actions) */
SET NOCOUNT ON;
DECLARE @id INT, @id2 INT;
DECLARE @f DATETIME = DATEADD(DAY, 1, CAST(CAST(GETDATE() AS DATE) AS DATETIME)) + CAST('10:00' AS DATETIME);

-- 1. Reserva valida
EXEC sp_RegistrarReserva 2, 1, @f, @id OUTPUT;
IF @id IS NULL THROW 60001, 'FALLO: no se registro la reserva valida', 1;

-- 2. Mismo servicio y mismo horario debe RECHAZARSE (error 50005)
BEGIN TRY
    EXEC sp_RegistrarReserva 2, 1, @f, @id2 OUTPUT;
    THROW 60002, 'FALLO: permitio reservar un horario ocupado', 1;
END TRY
BEGIN CATCH
    IF ERROR_NUMBER() <> 50005 THROW;
END CATCH

-- 3. Fecha pasada debe RECHAZARSE (error 50004)
BEGIN TRY
    EXEC sp_RegistrarReserva 2, 1, '2020-01-01 10:00', @id2 OUTPUT;
    THROW 60003, 'FALLO: permitio reservar en el pasado', 1;
END TRY
BEGIN CATCH
    IF ERROR_NUMBER() <> 50004 THROW;
END CATCH

-- 4. Servicio inactivo debe RECHAZARSE (error 50002)
UPDATE Servicios SET Estado = 0 WHERE IdServicio = 3;
BEGIN TRY
    EXEC sp_RegistrarReserva 2, 3, @f, @id2 OUTPUT;
    THROW 60004, 'FALLO: permitio reservar un servicio inactivo', 1;
END TRY
BEGIN CATCH
    IF ERROR_NUMBER() <> 50002 THROW;
END CATCH

-- 5. Reprogramar a un horario libre (sin chocar consigo misma)
DECLARE @f2 DATETIME = DATEADD(MINUTE, 15, @f);
EXEC sp_ModificarReserva @id, @f2, NULL;

-- 6. Cancelar libera el horario: ahora se puede reservar de nuevo
EXEC sp_ModificarReserva @id, NULL, 'Cancelada';
EXEC sp_RegistrarReserva 2, 1, @f, @id2 OUTPUT;
IF @id2 IS NULL THROW 60005, 'FALLO: el horario no se libero al cancelar', 1;

-- 7. Reporte
DECLARE @n INT;
CREATE TABLE #r (IdReserva INT, IdUsuario INT, Cliente NVARCHAR(100), IdServicio INT, Servicio NVARCHAR(100),
                 FechaHora DATETIME, FechaFin DATETIME, Duracion INT, Precio DECIMAL(10,2), Estado NVARCHAR(20));
INSERT INTO #r EXEC sp_ReporteReservas NULL, '2000-01-01', '2100-01-01', NULL;
SELECT @n = COUNT(*) FROM #r;
IF @n < 5 THROW 60006, 'FALLO: el reporte no devolvio datos', 1;

PRINT 'TODAS LAS PRUEBAS DE SQL PASARON';
