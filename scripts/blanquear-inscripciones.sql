/*
    BLANQUEAR DATOS DE INSCRIPCIÓN — Colonia de Vacaciones
    -----------------------------------------------------
    Borra SOLO lo relacionado con inscripciones y cobros:
      - MovimientosCaja, Cajas
      - ComprobantesPago
      - Inscripciones
      - NinoEnfermedades
      - Ninos (los datos de la ficha se cargan de nuevo al inscribir)

    NO toca: Eventos, Contingentes, GruposEdad, Barrios, Enfermedades,
             TiposExcepcion, ExcepcionesPrecio, Particulares, Minibuses,
             PersonalTransporte, Usuarios/Roles (AspNet*).

    USO:
      1) Hacer backup de la base ColoniaVacaciones.
      2) Cambiar  @Confirmar = 0  a  @Confirmar = 1.
      3) Ejecutar con sqlcmd o SSMS.

    Ejemplo:
      sqlcmd -S DIEGOHP -d ColoniaVacaciones -E -C -i .\blanquear-inscripciones.sql
*/

SET NOCOUNT ON;
SET XACT_ABORT ON;

DECLARE @Confirmar bit = 0;   -- <-- PONER EN 1 PARA EJECUTAR

IF @Confirmar = 0
BEGIN
    PRINT 'Cancelado: poné @Confirmar = 1 para borrar los datos de inscripción.';
    RETURN;
END;

BEGIN TRANSACTION;

-- 1) Cobros y cajas
DELETE FROM MovimientosCaja;
DELETE FROM Cajas;

-- 2) Comprobantes e inscripciones
UPDATE Inscripciones SET ComprobantePagoId = NULL;
DELETE FROM Inscripciones;
DELETE FROM ComprobantesPago;

-- 3) Niños y sus enfermedades
DELETE FROM NinoEnfermedades;
DELETE FROM Ninos;

-- 4) Reiniciar los contadores (recibos e inscripciones arrancan en 1)
DBCC CHECKIDENT ('MovimientosCaja', RESEED, 0);
DBCC CHECKIDENT ('Cajas', RESEED, 0);
DBCC CHECKIDENT ('ComprobantesPago', RESEED, 0);
DBCC CHECKIDENT ('Inscripciones', RESEED, 0);
DBCC CHECKIDENT ('Ninos', RESEED, 0);

COMMIT TRANSACTION;

PRINT 'Datos de inscripción blanqueados.';
SELECT
    (SELECT COUNT(*) FROM Inscripciones)    AS Inscripciones,
    (SELECT COUNT(*) FROM Ninos)            AS Ninos,
    (SELECT COUNT(*) FROM MovimientosCaja)  AS Movimientos,
    (SELECT COUNT(*) FROM Cajas)            AS Cajas,
    (SELECT COUNT(*) FROM ComprobantesPago) AS Comprobantes;

