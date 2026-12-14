/*
    CREAR EVENTO 2027 Y SUS CONTINGENTES — Colonia de Vacaciones
    ------------------------------------------------------------
    Idempotente: si ya existen, no duplica.
    Ejecutar en la base ColoniaVacaciones (producción):
      sqlcmd -S 192.168.1.240,1430 -U sqladmin -P "..." -d ColoniaVacaciones -i evento-2027.sql

    Copia la configuración de desarrollo:
      Evento 2027 · Acepta particulares
      1º contingente: 04/01/2027 al 15/01/2027 · cupo 50  · $100.000 (particular $200.000)
      2º Contingente: 18/01/2027 al 29/01/2027 · cupo 100 · $100.000 (particular $200.000)
*/

SET NOCOUNT ON;
SET XACT_ABORT ON;

BEGIN TRANSACTION;

-- Evento
IF NOT EXISTS (SELECT 1 FROM Eventos WHERE Anio = 2027)
BEGIN
    INSERT INTO Eventos (Anio, AceptaParticulares, CantidadContingentes, FechaApertura, FechaCierre, Estado, CreadoEn)
    VALUES (2027, 1, 2, '2027-01-04', '2027-01-29', 1, SYSUTCDATETIME());
END
ELSE
BEGIN
    UPDATE Eventos SET Estado = 1, AceptaParticulares = 1, CantidadContingentes = 2
    WHERE Anio = 2027;
END;

DECLARE @EventoId int;
SELECT TOP 1 @EventoId = Id FROM Eventos WHERE Anio = 2027 ORDER BY Id;

IF NOT EXISTS (SELECT 1 FROM Contingentes WHERE EventoId = @EventoId AND Nombre = N'1º contingente')
BEGIN
    INSERT INTO Contingentes (EventoId, Nombre, FechaInicio, FechaFin, CupoMaximo, Precio, PrecioParticular, Estado)
    VALUES (@EventoId, N'1º contingente', '2027-01-04', '2027-01-15', 50, 100000, 200000, 1);
END;

IF NOT EXISTS (SELECT 1 FROM Contingentes WHERE EventoId = @EventoId AND Nombre = N'2º Contingente')
BEGIN
    INSERT INTO Contingentes (EventoId, Nombre, FechaInicio, FechaFin, CupoMaximo, Precio, PrecioParticular, Estado)
    VALUES (@EventoId, N'2º Contingente', '2027-01-18', '2027-01-29', 100, 100000, 200000, 1);
END;

COMMIT TRANSACTION;

SELECT e.Id AS EventoId, e.Anio, e.Estado,
       c.Id AS ContingenteId, c.Nombre, c.FechaInicio, c.FechaFin, c.CupoMaximo, c.Precio, c.PrecioParticular
FROM Eventos e LEFT JOIN Contingentes c ON c.EventoId = e.Id
WHERE e.Anio = 2027
ORDER BY c.FechaInicio;

