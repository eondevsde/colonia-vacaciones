# AGENTS.md — Guía operativa breve

> Contexto mínimo para agentes. Última actualización: **2026-12-21**, cierre T13.
> La tarea vigente y el detalle de ejecución están en `DSHActions.md`.
> Leer los demás documentos solo cuando haga falta; no duplicar contexto aquí.

## Reglas críticas

- Stack: **.NET 8**, Blazor Web App (Interactive Server), MudBlazor, EF Core, SQL Server, Identity, QuestPDF.
- No migrar de framework. No tocar producción, credenciales, configuraciones ni migraciones aplicadas sin cumplir la **Regla de oro — Producción**.
- La base legacy `Sindicato` es de **solo lectura**.
- No modificar archivos fuera del alcance de la tanda; si es imprescindible, documentarlo.
- Antes de editar: leer la sección de la tanda vigente en `DSHActions.md`.
- Al terminar: compilar, probar, actualizar checklist/resumen de `DSHActions.md` y registrar warnings.
- No revertir ni commitear cambios de otras tandas sin pedido expreso.
- Mantener este archivo corto: se carga automáticamente en cada turno.

## Regla de oro — Producción

- Ninguna publicación, migración, cambio de datos, configuración o credencial en producción se ejecuta sin **preguntar al usuario al menos 2 veces** (idealmente 3) y obtener confirmación explícita en cada instancia.
- **Primero preguntar, después trabajar.** Antes de pedir la confirmación final, informar:
  - qué se publica o migra y qué tandas/versión incluye;
  - migraciones pendientes y estado del esquema;
  - backup que se realizará;
  - impacto y plan de rollback.
- La confirmación debe ser específica para esa operación. No alcanzan:
  - un "hacelo", "dale" u "ok" ambiguo;
  - una autorización de una publicación o migración anterior;
  - un pedido que no aclare si es desarrollo o producción.
- Si el pedido es ambiguo, preguntar primero si se refiere a producción.
- Sin la última confirmación explícita, no ejecutar.

## Estado rápido

- Tandas **1 a 13** ejecutadas. Última: Tanda 13.
- App de desarrollo: `http://localhost:5032`.
- Build: `dotnet build -c Debug` → **0 errores**, 14 warnings NU1902/NU1903 de ImageSharp 2.1.9.
- T11/T12 **publicadas en producción** el 2026-12-21. Tanda 13 implementada y probada, con paquete `publish\publish-colonia-autocontenido.zip` generado, **pendiente de subir manualmente**. Último publish desplegado: T11/T12.
- Migración T11 `20261221125443_AddExcepcionEconomicaInscripcion` aplicada en desarrollo y producción el 2026-12-21. T12/T13 no agregaron migración. El rol `ComisionDirectiva` ya está sembrado en producción.
- Pruebas T11/T12/T13 realizadas sobre bases temporales, ya eliminadas.
- `ContextoProyecto.md` e `HistorialCambios.md` actualizados al cierre de T13.

## Dónde buscar

| Tema | Archivo |
|---|---|
| Tanda vigente/última y próxima | `DSHActions.md` |
| Tandas 1 a 12 (detalle archivado) | `docs/historico/DSHActions_historico.md` |
| Arquitectura, módulos, reglas y estado | `ContextoProyecto.md` |
| Historial de tandas y decisiones | `HistorialCambios.md` |
| Publicación en producción | `PUBLICACION.md`, `scripts/publicar.ps1` |
| Código web | `src/ColoniaVacaciones.Web/` |
| Scripts SQL y publicación | `scripts/` |

`INICIO_SESION.md` es el handoff corto. `docs/historico/CONTEXTO.md` y `docs/historico/BITACORA.md` son documentos históricos amplios; no usarlos como estado actual.

## Roles y usuarios

- **Admin:** todo; usuarios, roles, catálogos, configuración, dashboard, cajas y excepciones.
- **Cargador:** inscripción, cobro general, caja e historial de cajas (sin cajas de usuarios Admin o Comisión); sin Inicio, Dashboard, catálogos, reportes ni excepciones económicas.
- **ComisionDirectiva:** excepciones económicas, su propia caja y el historial completo de cajas; sin Dashboard, Usuarios ni catálogos administrativos.
- `ApplicationUser.ReflejarExcepcionesEnCaja` (default `true`): solo Admin lo cambia. Al quitar el rol ComisionDirectiva queda desactivado.
- Login por **usuario**, no por email.

## Reglas de negocio clave

- La inscripción pública es mobile-first; una sola búsqueda de DNI del titular; cada niño conserva condición, domicilio, salud, firma y precio propios.
- Un socio puede inscribir hijos, nietos y particulares en la misma solicitud.
- Si el niño no está ligado al titular, no asignarlo como hijo socio; corresponde particular.
- Barrios: el público solo selecciona existentes; la creación es interna.
- **Excepciones económicas:**
  - Una vigente por inscripción, con historial, motivo, autorizante, fecha, precio lista, autorizado y bonificado.
  - Rango permitido: `$0` a precio máximo real. No se modifican inscripciones pagadas ni canceladas.
  - Si hay excepción vigente, se bloquea el cobro general y se cobra en `/excepciones-economicas`.
  - Monto `$0`: no exige caja ni genera movimiento.
  - Monto `> $0` con reflejo habilitado: exige caja abierta **propia**; si falta, bloquea con `Abrí tu caja antes de registrar una excepción.` sin pago ni movimiento.
  - Reflejo deshabilitado: no exige caja general y no crea movimiento.
  - La bonificación nunca se suma al dinero real. El movimiento guarda `Monto` real, `MontoBonificado` y `PrecioLista`.
  - Doble cobro protegido en UI y servicio.
- Caja: movimientos y cierre en PDF térmico de 72 mm; el cierre reserva 30 mm antes de la firma e incluye la sección de excepciones solo si la caja tiene movimientos de excepción (o bonificación).
- Dashboard/PDF: total teórico, cobrado real, bonificado, autorizado, pendiente y cantidad/detalle de excepciones.

## Comandos

```powershell
cd "C:\Proyectos\Colonia de Vacaciones\src\ColoniaVacaciones.Web"
dotnet build -c Debug

$env:ASPNETCORE_ENVIRONMENT='Development'
dotnet run --no-launch-profile --no-build --urls "http://0.0.0.0:5032"
```

- EF: usar `--context ApplicationDbContext`. No aplicar migraciones en producción sin cumplir la **Regla de oro — Producción**.
- Publicar (solo después de cumplir la **Regla de oro — Producción**):
  `powershell -NoProfile -ExecutionPolicy Bypass -File .\scripts\publicar.ps1 -Autocontenido`
- Base desarrollo: servidor `diegohp`, base `ColoniaVacaciones`. Producción: `192.168.1.240,1430`, base `ColoniaVacaciones`.

## Pruebas y limpieza

- Responsive: **320, 360, 390 y 414 px**, sin scroll horizontal.
- Probar datos en copia temporal de la base; no contaminar la base principal.
- Limpiar bases temporales, Chrome/perfiles y scripts temporales al terminar.
- Validar `dotnet build -c Debug` y `git diff --check`.

## Deuda y riesgos

- ImageSharp 2.1.9: 14 avisos NU1902/NU1903; no bloquean la compilación.
- EF + MARS: advertencia de savepoints deshabilitados; el servicio de excepciones hace rollback explícito.
- Producción con T11/T12; Tanda 13 pendiente de publicación. Verificar estado antes de publicar.
- No asumir que los datos de la base de desarrollo son descartables.

## Eficiencia de contexto

- Este archivo es la única lectura obligatoria por turno; mantenerlo breve.
- `DSHActions.md` está compacto: solo la última tanda cerrada y la próxima.
- Para una tanda, leer **solo su sección** en `DSHActions.md`; el histórico no se lee por defecto.
- El material histórico está en `docs/historico/`; no es lectura obligatoria.
- Leer `ContextoProyecto.md`/`HistorialCambios.md` solo cuando se necesite arquitectura o antecedentes.
- Evitar copiar detalles entre documentos: la fuente de verdad de cada tema es la de la tabla anterior.
