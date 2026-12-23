/*
    BAJA DE INSCRIPCIÓN — Colonia de Vacaciones
    ------------------------------------------------------------
    Caso identificado en producción:
      Inscripción 23 · Evento 2027 · Contingente 1º (Id 1)

    Datos personales: se pasan por variables de sqlcmd para no guardarlos
    en el repo. Completar antes de ejecutar:
      -v NinoDni=<DNI_NINO> TitularCuil=<CUIL_TITULAR>
    En SSMS con F5 las variables NO se reemplazan solas: hay que reemplazar
    las dos líneas DECLARE @NinoDni y @TitularCuil por los valores reales.
    SQLCMD Mode por sí solo no define esos valores.

    Por defecto @Accion = 'Cancelar': marca Estado = 2 (Cancelada).
    La inscripción desaparece de listados, cupos y reportes, pero se
    conserva la fila y se puede revertir.

    Para borrar físicamente la fila cambiá:
      DECLARE @Accion varchar(12) = 'Eliminar';

    El script valida todos los datos antes de actuar y guarda una copia
    de la fila en dbo.Inscripciones_Backup_20261222_23.
    Si la inscripción cambió (se pagó, apareció un movimiento, etc.)
    aborta sin modificar nada.

    Uso con sqlcmd:
      sqlcmd -S 192.168.1.240,1430 -U sqladmin -P "<password>" ^
             -v NinoDni="<DNI_NINO>" TitularCuil="<CUIL_TITULAR>" ^
             -d ColoniaVacaciones -i scripts\eliminar-inscripcion.sql -b
*/

SET NOCOUNT ON;
SET XACT_ABORT ON;

USE [ColoniaVacaciones];

DECLARE @Accion varchar(12) = 'Cancelar'; -- 'Cancelar' (recomendado) o 'Eliminar'
DECLARE @InscripcionId int = 23;
DECLARE @NinoDni nvarchar(20) = N'$(NinoDni)';
DECLARE @TitularCuil nvarchar(20) = N'$(TitularCuil)';
DECLARE @BackupTable sysname = N'Inscripciones_Backup_20261222_23';

IF @NinoDni = N'$' + N'(NinoDni)' OR @TitularCuil = N'$' + N'(TitularCuil)'
   OR LTRIM(RTRIM(@NinoDni)) = N'' OR LTRIM(RTRIM(@TitularCuil)) = N''
    THROW 50008, 'Faltan reemplazar $(NinoDni) y/o $(TitularCuil) en las lineas DECLARE. No se modifico nada.', 1;

IF DB_NAME() <> N'ColoniaVacaciones'
    THROW 50001, 'Este script debe ejecutarse en la base ColoniaVacaciones.', 1;

IF @Accion NOT IN ('Cancelar', 'Eliminar')
    THROW 50002, 'Accion invalida: usar Cancelar o Eliminar.', 1;

IF OBJECT_ID(N'dbo.' + @BackupTable, N'U') IS NOT NULL
    THROW 50003, 'Ya existe el backup de esta inscripcion; no se ejecuta de nuevo.', 1;

IF NOT EXISTS (
    SELECT 1
    FROM Inscripciones i
    JOIN Ninos n ON n.Id = i.NinoId
    JOIN Contingentes c ON c.Id = i.ContingenteId
    JOIN Eventos ev ON ev.Id = c.EventoId
    WHERE i.Id = @InscripcionId
      AND LTRIM(RTRIM(ISNULL(n.NumDoc, ''))) = @NinoDni
      AND LTRIM(RTRIM(ISNULL(n.SocioCuil, ''))) = @TitularCuil
      AND c.Id = 1
      AND ev.Anio = 2027
      AND i.Estado = 1
      AND i.EstadoPago = 0
      AND i.FechaPago IS NULL
      AND i.ComprobantePagoId IS NULL
      AND NOT EXISTS (SELECT 1 FROM MovimientosCaja m WHERE m.InscripcionId = i.Id)
      AND NOT EXISTS (SELECT 1 FROM ExcepcionesEconomicasInscripcion x WHERE x.InscripcionId = i.Id)
)
    THROW 50004, 'La inscripcion no coincide con el caso esperado o ya cambio. No se modifico nada.', 1;

BEGIN TRY
    BEGIN TRANSACTION;

    SELECT *
    INTO dbo.Inscripciones_Backup_20261222_23
    FROM Inscripciones
    WHERE Id = @InscripcionId;

    IF @@ROWCOUNT <> 1
        THROW 50005, 'No se pudo respaldar exactamente una fila.', 1;

    IF @Accion = 'Cancelar'
    BEGIN
        UPDATE Inscripciones
        SET Estado = 2
        WHERE Id = @InscripcionId;

        IF @@ROWCOUNT <> 1
            THROW 50006, 'No se actualizo exactamente una fila.', 1;
    END
    ELSE
    BEGIN
        DELETE FROM Inscripciones
        WHERE Id = @InscripcionId;

        IF @@ROWCOUNT <> 1
            THROW 50007, 'No se elimino exactamente una fila.', 1;
    END

    COMMIT TRANSACTION;

    PRINT 'Backup guardado en dbo.Inscripciones_Backup_20261222_23.';
    PRINT 'Accion aplicada: ' + @Accion + '.';

    SELECT * FROM dbo.Inscripciones_Backup_20261222_23;
END TRY
BEGIN CATCH
    IF @@TRANCOUNT > 0
        ROLLBACK TRANSACTION;
    THROW;
END CATCH;
