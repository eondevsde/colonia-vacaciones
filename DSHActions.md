# DSHActions — Cola de ejecución

> **Tarea vigente:** ninguna. **Última tanda cerrada:** Tanda 12.
> El histórico de Tandas 1 a 11 está en `docs/historico/DSHActions_historico.md`.
> Al cerrar una tanda nueva, mover la anterior al histórico y dejar aquí solo la última y la próxima.

## Instrucciones generales

- Ejecutar las tareas de la tanda activa en el orden indicado.
- No inventar cambios de arquitectura fuera de este documento.
- No modificar archivos fuera del alcance indicado.
- Marcar cada tarea con `- [x]` únicamente cuando esté realmente terminada.
- No aplicar migraciones ni modificar producción sin cumplir la **Regla de oro — Producción**: preguntar al usuario al menos 2 veces (idealmente 3), informar alcance, migraciones, backup, impacto y rollback, y obtener confirmación explícita. Primero preguntar, después trabajar.
- Al finalizar, ejecutar `dotnet build` y corregir todos los errores.
- Completar siempre el resumen de ejecución de la tanda.
- Al cerrar la tanda, archivar la anterior y mantener este archivo compacto.

---

# Tanda 12 — Validar caja abierta al cobrar una excepción

## Estado

Completada.

## Prompt para DeepSeek Harness

Corregir la rama de cobro de excepciones económicas de `ComisionDirectiva`.
Actualmente, cuando la excepción está configurada para reflejarse en caja, el
flujo permite continuar aunque el usuario no tenga una caja abierta. Debe
validarse la caja antes de confirmar o registrar el movimiento.

## Regla funcional

Para una excepción con monto autorizado mayor que `$0`:

- Si el usuario tiene `ReflejarExcepcionesEnCaja = true`, consultar la caja
  abierta del usuario autenticado antes de confirmar el cobro.
- Si no tiene una caja abierta, bloquear el cobro y mostrar:
  `Abrí tu caja antes de registrar una excepción.`
- No guardar la excepción como cobrada.
- No marcar la inscripción como pagada.
- No crear movimiento ni número de recibo.
- No mostrar confirmación de cobro exitoso.
- Permitir volver para abrir la caja desde el menú `Caja`.

La validación debe ejecutarse en la rama real que registra el cobro,
inmediatamente antes de persistir, no solo al renderizar un botón. Debe usar el
usuario autenticado actual y su propia caja; nunca una caja recibida desde la
interfaz.

## Excepciones a la validación

- Un monto `$0` no necesita caja abierta: puede marcarse como exonerado/pagado,
  sin movimiento financiero.
- Si `ReflejarExcepcionesEnCaja = false`, no exigir caja general; conservar la
  excepción, el monto cobrado, la auditoría y el estado de pago según el flujo
  vigente sin crear movimiento en caja general.

## Consistencia

- Validar autorización, usuario, configuración y caja antes de persistir.
- Si falla el guardado, no mostrar éxito ni dejar la inscripción pagada.
- Evitar doble cobro ante doble clic.
- Mantener consistentes excepción, estado de pago y movimiento de caja.

## Archivos a revisar

Modificar solo el circuito relacionado y verificar rutas actuales:

- `src/ColoniaVacaciones.Web/Components/Pages/ExcepcionesEconomicas.razor`
- `src/ColoniaVacaciones.Web/Components/Pages/Dialogs/ExcepcionEconomicaDialog.razor`
- `src/ColoniaVacaciones.Web/Services/ExcepcionEconomicaService.cs`
- `src/ColoniaVacaciones.Web/Services/CajaService.cs`
- `src/ColoniaVacaciones.Web/Components/Pages/CajaPage.razor`, solo si es
  necesario para mostrar el estado de caja.

No modificar precios, roles, migraciones existentes, flujo público ni
configuración de producción.

## Casos de prueba obligatorios

- Monto `$100`, reflejo habilitado y caja abierta: registra movimiento, marca
  pago y genera recibo.
- Monto `$100`, reflejo habilitado y sin caja abierta: bloquea, muestra el
  mensaje, no registra movimiento y no marca pago.
- Monto `$0`, reflejo habilitado y sin caja abierta: permite exonerar sin
  movimiento.
- Monto `$100`, reflejo deshabilitado y sin caja abierta: conserva registro y
  cobro sin movimiento en caja general.
- Intento de usar otra caja: solo se acepta la caja propia abierta.
- Doble clic en confirmar: como máximo un movimiento.
- Revisar 320, 360, 390 y 414 px.
- Ejecutar `dotnet build -c Debug`.

## Criterios de aceptación

- [x] La rama de excepción consulta la caja abierta antes de cobrar.
- [x] Sin caja abierta, el cobro reflejado se bloquea sin cambios parciales.
- [x] El mensaje indica que debe abrir la caja.
- [x] `$0` no exige caja abierta.
- [x] La configuración sin reflejo no exige caja general.
- [x] No se generan recibos ni movimientos cuando falta caja.
- [x] No se marca pagada la inscripción cuando el cobro se bloquea.
- [x] `dotnet build -c Debug` termina con 0 errores.

## Resumen de ejecución de la Tanda 12

- **Estado:** Completada.
- **Resultado de compilación:** `dotnet build -c Debug` finalizó con 0 errores; 14 advertencias NU1902/NU1903 de SixLabors.ImageSharp 2.1.9.
- **Archivos modificados:** `src/ColoniaVacaciones.Web/Services/ExcepcionEconomicaService.cs`, `src/ColoniaVacaciones.Web/Components/Pages/ExcepcionesEconomicas.razor`, `DSHActions.md`.
- **Warnings:** 14 advertencias NU1902/NU1903 de SixLabors.ImageSharp 2.1.9; sin advertencias de código.
- **Pruebas:** Se validó el circuito usando una base temporal `ColoniaVacaciones_T12` (copia de desarrollo) con un usuario `ComisionDirectiva` sin caja abierta y con la caja de `admin` abierta como distractor. Para `$100` con reflejo habilitado y sin caja propia, el cobro se bloqueó con el mensaje exacto `Abrí tu caja antes de registrar una excepción.`, sin modal de pago, sin movimiento, sin recibo y sin marcar la inscripción pagada (inscripción 3060). Con `$0` y sin caja, la inscripción 2037 se marcó pagada/exonerada sin movimiento. Con reflejo deshabilitado y sin caja, la inscripción 3068 se cobró y quedó registrada en la excepción sin movimiento de caja. Con reflejo habilitado y caja propia abierta, la inscripción 3069 generó el movimiento REC-001031 en la caja de `comision12`; la caja de `admin` permaneció con total $0. Un doble clic en `Cobrar excepción` y otro en la confirmación produjo un único movimiento REC-001032 para la inscripción 3056. Se revisó la página a 320, 360, 390 y 414 px sin scroll horizontal. Las pruebas de datos se ejecutaron en la base temporal, que luego se eliminó.
- **Observaciones:** La validación de caja se hace en la rama de servicio antes de iniciar la transacción, usando el usuario autenticado actual y consultando su propia caja; la página también hace una verificación previa con el usuario refrescado desde Identity. Se agregó un bloqueo por inscripción para evitar cobros concurrentes y se mantuvo el bloqueo existente por estado pagado. No se modificaron migraciones, precios, roles, flujo público ni configuración de producción; la app de desarrollo quedó en `http://localhost:5032`.
- **Fecha:** 2026-12-21.

---

## Tareas pendientes

- [ ] **Seguridad del repositorio público (postergado):** el repo `eondevsde/colonia-vacaciones` es público. Revisar y rotar las contraseñas semilla de `admin` y `cargador` en producción; evaluar quitar credenciales de `Program.cs` y de la documentación; evaluar si se reescribe el historial de Git. No ejecutar sin autorización.

---

## Próxima tanda

Pendiente de definir. Agregar aquí la próxima tanda con el formato habitual.
