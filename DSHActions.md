# DSHActions — Cola de ejecución

> **Tarea vigente:** ninguna. **Última tanda cerrada:** Tanda 13.
> El histórico de Tandas 1 a 12 está en `docs/historico/DSHActions_historico.md`.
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

# Tanda 13 — Confirmaciones visuales de excepciones económicas

## Estado

Completada.

## Prompt para DeepSeek Harness

Mejorar las pantallas de confirmación del circuito de excepciones económicas
para que sean más modernas y visuales, mostrando fotos del titular y del niño.

## Objetivo funcional

- La autorización de una excepción debe mostrar una tarjeta de identidad con
  foto del titular y del niño, nombre, DNI/N° socio, condición y contingente.
- La confirmación de `$0` o bonificación alta debe conservar su lógica y
  mostrarse con una presentación visual clara.
- La pantalla de éxito debe mostrar las fotos y el resumen de precio original,
  monto autorizado y bonificación.
- El cobro de una excepción debe usar un diálogo exclusivo, no el diálogo de
  cobro general, con la misma identidad visual, fotos, importes, forma de pago
  y confirmación final.
- Si falta una foto, mostrar un icono de contorno de persona.

## Archivos permitidos

- `src/ColoniaVacaciones.Web/Components/Pages/ExcepcionesEconomicas.razor`
- `src/ColoniaVacaciones.Web/Components/Pages/Dialogs/ExcepcionEconomicaDialog.razor`
- `src/ColoniaVacaciones.Web/Components/Pages/Dialogs/CobrarExcepcionDialog.razor` (nuevo)
- `src/ColoniaVacaciones.Web/wwwroot/app.css`
- `DSHActions.md`
- `HistorialCambios.md`, `ContextoProyecto.md`, `AGENTS.md`,
  `INICIO_SESION.md`, `PUBLICACION.md`, `scripts/README-PUBLICACION.md`,
  `skills/publicacion-colonia/SKILL.md` y
  `docs/historico/DSHActions_historico.md` solo para el cierre documental.

## Reglas y restricciones

- No modificar `ExcepcionEconomicaService`, migraciones, reglas de caja,
  permisos, precios ni flujo público.
- Mantener los mensajes y validaciones existentes del servicio.
- Mantener la validación de caja propia de T12 antes de abrir el cobro.
- Mantener la protección contra doble cobro y el comportamiento de `$0` y del
  reflejo deshabilitado.
- Las fotos se obtienen para la fila seleccionada, no para todas las filas.
- Respetar el responsive en 320, 360, 390 y 414 px sin scroll horizontal.
- No tocar producción.

## Criterios de aceptación

- [x] La autorización y la confirmación muestran fotos de titular y niño.
- [x] El éxito muestra las fotos y el resumen de importes.
- [x] El cobro de excepción usa un diálogo exclusivo con fotos.
- [x] El cobro conserva forma de pago, confirmación final y validaciones.
- [x] `$0` se muestra como exoneración sin forma de pago.
- [x] Hay fallback visual cuando falta una foto.
- [x] 320, 360, 390 y 414 px sin scroll horizontal.
- [x] `dotnet build -c Debug` termina con 0 errores.

## Pruebas obligatorias

- Abrir autorización de una inscripción pendiente con fotos y verificar la
  tarjeta de identidad.
- Confirmar una bonificación alta y revisar la pantalla de confirmación y la de
  éxito.
- Cobrar una excepción positiva y recorrer ambos pasos del nuevo diálogo.
- Exonerar una excepción de `$0` sin forma de pago.
- Verificar fallback sin foto.
- Revisar 320, 360, 390 y 414 px.
- Ejecutar `dotnet build -c Debug`.

## Resumen de ejecución de la Tanda 13

- **Estado:** Completada.
- **Resultado de compilación:** `dotnet build -c Debug` finalizó con 0 errores; 14 advertencias NU1902/NU1903 de SixLabors.ImageSharp 2.1.9.
- **Archivos modificados:** `Components/Pages/ExcepcionesEconomicas.razor`, `Components/Pages/Dialogs/ExcepcionEconomicaDialog.razor`, nuevo `Components/Pages/Dialogs/CobrarExcepcionDialog.razor`, `wwwroot/app.css`, `DSHActions.md`, `HistorialCambios.md`, `ContextoProyecto.md`, `AGENTS.md`, `INICIO_SESION.md`, `PUBLICACION.md`, `scripts/README-PUBLICACION.md`, `skills/publicacion-colonia/SKILL.md` y `docs/historico/DSHActions_historico.md`.
- **Warnings:** 14 advertencias NU1902/NU1903 de SixLabors.ImageSharp 2.1.9; sin advertencias de código.
- **Pruebas:** En la base temporal `ColoniaVacaciones_T13`, con admin y caja abierta, se abrió la autorización de la inscripción 2037 (socio) y se verificaron las fotos de niño y titular cargadas desde `/api/fotos`; se probó `$100` con confirmación de bonificación alta y pantalla de éxito. Luego se cobró desde el nuevo diálogo: se verificaron fotos, importes, forma de pago, confirmación final y recibo REC-001031. La inscripción 3068 se probó con `$0`: sin forma de pago, confirmación de exoneración y sin movimiento de caja. La inscripción 3072 se usó para verificar el fallback con icono de persona cuando falta la foto del niño. Se revisaron página y diálogos a 320, 360, 390 y 414 px sin scroll horizontal; también se abrió el cobro a esas medidas. La inscripción 3056 se usó para las pruebas responsive de autorización y cobro. Las pruebas de datos se ejecutaron en la base temporal, que luego se eliminó.
- **Observaciones:** Se agregó un diálogo exclusivo de cobro de excepciones y se dejó `CobrarInscripcionDialog` sin cambios. Las fotos se resuelven por fila seleccionada con los endpoints existentes o `data:` para bytes particulares; si faltan, se muestra un icono de contorno de persona. Se mantuvieron las validaciones de T12, el bloqueo de doble cobro, el reflejo deshabilitado y el flujo del servicio sin cambios. No se modificaron migraciones, precios, permisos ni producción. La app de desarrollo quedó en `http://localhost:5032`.
- **Fecha:** 2026-12-21.

### Ajuste visual posterior (revisión de usuario)

- Se reemplazaron los botones de texto de la tabla por iconos con tooltip:
  Modificar, Cobrar, Autorizar e Historial.
- Botones de 32 px e iconos de 18 px; se verificaron `aria-label` y tooltip.
- Los iconos de acción quedaron en una sola línea y la columna `Excepción vigente`
  muestra solo la bonificación, sin repetir el monto autorizado.
- Se impidió el salto de línea en la columna `Contingente`.
- Verificado a 1848, 1024, 414, 390, 360 y 320 px sin scroll horizontal.
- Se reemplazaron los iconos de PDF por un badge rojo `PDF` en Dashboard,
  listado por barrio, cierre de caja, ficha pública y comprobante público.
- Los iconos de recibo de Caja y del historial de cajas también usan el badge
  rojo `PDF` para descargar el recibo.
- Los botones `Cobrar` de Inscripción quedaron como iconos con tooltip; en el
  visor de comprobante se quitó la palabra `Cobrar` y se mantiene el importe.
- Se quitaron los textos `Ver recibos` y `Ver comprobante` de Cajas y del
  historial; quedan iconos con tooltip y `aria-label`.
- `Ver recibos` usa el icono de recibo; `Ver comprobante` muestra el icono de
  imagen o el badge `PDF` según el `ContentType` del archivo subido.
- En Cobros pendientes de Inscripción, los iconos de comprobante y cobro quedan
  en una sola línea.
- El fallback de foto pasó de iniciales a un icono de contorno de persona; las
  dos personas quedan siempre en una línea, incluso a 320 px.
- El bloque `EXCEPCIONES ECONÓMICAS` del cierre de caja y los indicadores
  Teórico/Bonificado de la caja solo se muestran cuando hay movimientos de
  excepción (o bonificación); sin excepciones no se muestra el bloque ni ceros.
- Para `Cargador` se ocultaron del menú Inicio, Dashboard, Catálogos y Reportes;
  sus rutas también quedaron restringidas. El logo y el post-login lo llevan a
  `/inscripcion`. `Admin` y `ComisionDirectiva` conservan Inicio.
- Al cobrar desde `Ver comprobante` o desde una inscripción pendiente con
  comprobante adjunto, la forma de pago se preselecciona como Transferencia;
  sin comprobante se mantiene Efectivo.
- El botón `Ver recibos` de Cajas usa un icono de recibo redondeado y estilo
  tonal (botón celeste suave de 32 px).
- En el historial de cajas, `Cargador` no ve las cajas de usuarios con rol
  `Admin` o `ComisionDirectiva`; estos roles ven todas. `ComisionDirectiva`
  también tiene acceso al historial general.
- Paquete de publicación T13 generado el 2026-12-21 en
  `publish\publish-colonia-autocontenido.zip` para subir manualmente; no desplegado.
- Archivos del ajuste: `Components/UI/PdfBadge.razor` (nuevo),
  `Components/Pages/Dashboard.razor`, `ListadoBarrio.razor`,
  `Dialogs/CajaHistorialDialog.razor`, `InscripcionParticular.razor`,
  `ComprobantePublico.razor`, `Inscripcion.razor` y
  `Dialogs/ComprobanteViewerDialog.razor`.

---

## Tareas pendientes

- [ ] **Seguridad del repositorio público (postergado):** el repo `eondevsde/colonia-vacaciones` es público. Revisar y rotar las contraseñas semilla de `admin` y `cargador` en producción; evaluar quitar credenciales de `Program.cs` y de la documentación; evaluar si se reescribe el historial de Git. No ejecutar sin autorización.

---

## Próxima tanda

Pendiente de definir. Agregar aquí la próxima tanda con el formato habitual.
