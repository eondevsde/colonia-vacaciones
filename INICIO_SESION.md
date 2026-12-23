# INICIO DE SESIÓN — Colonia de Vacaciones 2027

**Fecha:** 2026-12-21. **Última tanda cerrada:** 13.

Leer en este orden:

1. `AGENTS.md` — reglas y contexto mínimo.
2. `DSHActions.md` — última tanda y próxima.
3. `ContextoProyecto.md` — arquitectura, módulos y reglas, solo si se necesita.
4. `docs/historico/DSHActions_historico.md` — solo si se necesita el detalle de Tandas 1 a 12.

## Estado actual

- App de desarrollo: `http://localhost:5032`.
- Compilación: `dotnet build -c Debug` → 0 errores, 14 warnings NU1902/NU1903 de ImageSharp 2.1.9.
- No hay tanda activa. La próxima se agrega a `DSHActions.md`.
- T11 y T12 están publicadas en producción desde el 2026-12-21. Tanda 13 está implementada y probada, pendiente de publicar. Último publish: T11/T12.
- Leer `PUBLICACION.md` y verificar el estado real del servidor antes de un nuevo despliegue.
- La migración de T11 `20261221125443_AddExcepcionEconomicaInscripcion` quedó aplicada en producción el 2026-12-21; el rol `ComisionDirectiva` ya está sembrado. T12 no agregó migración.
- Las pruebas de T11/T12/T13 se hicieron en bases temporales, ya eliminadas.

## Reglas

- No tocar producción, credenciales ni migraciones aplicadas sin cumplir la **Regla de oro — Producción**: preguntar al usuario al menos 2 veces (idealmente 3), informar alcance, migraciones, backup, impacto y rollback, y obtener confirmación explícita. Primero preguntar, después trabajar.
- No leer `docs/historico/CONTEXTO.md` ni `docs/historico/BITACORA.md` como estado actual; son históricos.
- Al cerrar una tanda: compilar, probar, actualizar `DSHActions.md` y archivar la anterior.
