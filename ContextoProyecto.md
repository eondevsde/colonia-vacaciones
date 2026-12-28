# Contexto permanente del proyecto

## Propósito

Aplicación de SEC Santiago para administrar la inscripción a la Colonia de
Vacaciones y la gestión interna de inscriptos, socios, particulares, pagos y
cobranzas.

La inscripción pública permite que un adulto responsable inscriba niños con
distintas condiciones: hijos de socios, nietos, familiares, particulares,
exsocios o trabajadores no socios. Cada niño puede tener domicilio, teléfonos,
salud, autorización, firma y estado propios.

El domicilio del niño es operativo: corresponde al lugar donde el transporte
lo busca y lo deja diariamente. No debe suponerse que coincide con el domicilio
del titular ni con el de sus hermanos.

## Stack técnico

- C# / .NET 8
- Blazor Web App
- MudBlazor
- Entity Framework Core
- SQL Server
- ASP.NET Core Identity

No asumir .NET 10: el proyecto actual utiliza .NET 8.

## Forma de trabajo

- `InstruccionesGPT.md`: reglas permanentes para ChatGPT como arquitecto.
- `ContextoProyecto.md`: este documento, con la memoria técnica y funcional.
- `AGENTS.md`: resumen operativo de lectura rápida para agentes.
- `DSHActions.md`: cola de ejecución actual para DeepSeek Harness.
- `docs/historico/DSHActions_historico.md`: detalle archivado de las Tandas 1 a 12.
- `HistorialCambios.md`: resumen de tandas ejecutadas y decisiones relevantes.

ChatGPT analiza, propone y escribe instrucciones. DeepSeek modifica código,
compila y actualiza el resumen de ejecución. ChatGPT no debe modificar
directamente `.cs`, `.razor` ni `.sql`, salvo pedido expreso del usuario.

## Módulos funcionales conocidos

### Inscripción pública

- Flujo móvil para adultos con poca experiencia usando formularios.
- Búsqueda del adulto responsable por DNI.
- Selección de contingente.
- Selección o carga de niños.
- Ficha individual por niño.
- Domicilio de retiro y transporte independiente por niño.
- Teléfonos de contacto.
- Salud.
- Autorización y firma.
- Resumen, confirmación y mensaje de éxito.
- Carga de comprobante de pago.

La inscripción admite mezclar en una misma solicitud niños socios y niños
particulares. La condición, el precio y la información del niño deben mostrarse
de forma clara y separada.

### Gestión interna

- Consulta de inscriptos.
- Gestión de socios y no socios.
- Cobranza.
- Caja.
- Tickets y recibos de caja.
- Catálogos internos, incluido el catálogo de barrios.

La creación de barrios debe permanecer disponible únicamente para la sede. El
público solo puede seleccionar barrios existentes.

### Roles, usuarios y permisos

- Roles sembrados: `Admin`, `Cargador` y `ComisionDirectiva`.
- `Admin` administra usuarios, roles, catálogos, configuración, dashboard y
  cajas.
- `Cargador` opera inscripción, cobro general, caja e historial de cajas; en el
  historial solo ve cajas de usuarios comunes (no las de Admin o
  ComisionDirectiva). No ve Inicio, Dashboard, catálogos ni reportes, y no
  accede a excepciones económicas.
- `ComisionDirectiva` opera excepciones económicas, su propia caja y el
  historial completo de cajas, sin permisos administrativos generales.
- `ApplicationUser.ReflejarExcepcionesEnCaja` define si los cobros de
  excepción del usuario se reflejan en su caja. Por defecto es `true`.
- Solo `Admin` puede asignar/quitar el rol y modificar el switch. Al quitar
  `ComisionDirectiva`, el switch queda desactivado.

### Excepciones económicas

- Circuito implementado en T11 y corregido en T12.
- Entidad `ExcepcionEconomicaInscripcion` con precio de lista, monto
  autorizado, bonificación, motivo, autorizante, fecha, vigencia, cobro,
  movimiento de caja y tipo de excepción.
- Se conserva historial y una única excepción vigente por inscripción.
- La inscripción mantiene `PrecioFinal`, `EsExcepcion` y el motivo; no se
  convierte la condición socio/particular.
- Se puede autorizar entre `$0` y el precio máximo real. El monto `$0` y las
  bonificaciones altas piden confirmación.
- El cobro general queda bloqueado para inscripciones con excepción vigente; se
  cobra desde `Excepciones económicas`.
- El cobro usa la caja propia del usuario autenticado. Si el reflejo está
  habilitado y el monto es mayor a `$0`, exige caja abierta; si no, informa
  `Abrí tu caja antes de registrar una excepción.`.
- Con `$0` o con el reflejo deshabilitado no se exige caja; no se crea
  movimiento cuando corresponde. La bonificación nunca se suma al dinero real.
- Página `/excepciones-economicas`, servicio `ExcepcionEconomicaService`,
  diálogo `ExcepcionEconomicaDialog`, cobro `CobrarExcepcionDialog` e historial
  `HistorialExcepcionesDialog`.
- La autorización, la confirmación, el éxito y el cobro muestran una tarjeta de
  identidad con fotos del titular y del niño; si falta una foto se usan
  un icono de contorno de persona. El cobro de excepción tiene diálogo propio, separado del cobro
  general.

### Caja, recibos y cierres

- La caja se abre por usuario, registra movimientos y se cierra con rendición.
- Recibos y cierres se generan en PDF de 72 mm para impresión térmica.
- T10 corrigió la legibilidad del cierre: movimientos en texto negro, fondo
  blanco y líneas finas; sin franja gris.
- El cierre reserva 30 mm antes de `Firma del cajero`.
- El cierre incluye una sección separada de excepciones con dinero real, monto
  teórico y monto bonificado solo si la caja tiene movimientos de excepción
  (o bonificación). Sin excepciones no se muestra el bloque ni los indicadores
  Teórico/Bonificado de la caja.
- T11 agregó al movimiento `EsExcepcionEconomica`, `MontoBonificado` y
  `PrecioLista`; `Monto` sigue siendo el dinero realmente cobrado.
- El historial general de cajas es visible para `Admin`, `Cargador` y
  `ComisionDirectiva`. `Admin` y `ComisionDirectiva` ven todas las cajas;
  `Cargador` no ve las cajas de usuarios con rol `Admin` o `ComisionDirectiva`.
- Para operar su propia caja, `ComisionDirectiva` sigue usando `/caja`.

### Dashboard e informes

- Dashboard y PDF muestran total teórico, cobrado real, total bonificado, total
  autorizado, pendiente de cobro y cantidad de excepciones económicas.
- El detalle de excepciones muestra condición, tipo, autorizante, precio lista,
  autorizado, bonificado, cobrado y si tiene movimiento de caja.
- El cobrado real incluye cobros de excepciones con reflejo deshabilitado que no
  generaron movimiento de caja.
- Los filtros de evento y contingente se respetan en los totales.

## Reglas funcionales importantes

- El número de socio es permanente para un DNI.
- La condición del afiliado puede cambiar: activo, inactivo, jubilado u otra
  condición existente en el sistema.
- Si corresponde, la condición visible debe expresar `Socio activo jubilado`,
  sin usar `N.º de socio anterior` para un número que sigue siendo el mismo.
- Un socio puede inscribir hijos socios, nietos u otros niños particulares.
- Cada niño conserva su propia condición, relación, domicilio, teléfonos,
  salud, firma y datos de transporte.
- No asignar automáticamente condición de hijo socio a un niño que no esté
  ligado al titular, aunque su DNI exista en el sistema.
- La búsqueda del titular debe realizarse una sola vez.
- En el paso de niños se busca el DNI del niño una sola vez dentro del flujo.
- La interfaz pública debe evitar caminos duplicados, textos extensos y
  botones que puedan confundir.

## Archivos públicos relevantes conocidos

- `src/ColoniaVacaciones.Web/Components/Pages/InscripcionParticular.razor`
- `src/ColoniaVacaciones.Web/Components/Pages/ComprobantePublico.razor`
- `src/ColoniaVacaciones.Web/Components/Pages/InscripcionLanding.razor`
- `src/ColoniaVacaciones.Web/Components/Pages/FirmaDialog.razor`
- `src/ColoniaVacaciones.Web/Components/Pages/InscripcionOkDialog.razor`
- `src/ColoniaVacaciones.Web/Components/Pages/FichaNinoDialog.razor`
- `src/ColoniaVacaciones.Web/wwwroot/app.css`

## Archivos internos relevantes conocidos

- `src/ColoniaVacaciones.Web/Components/Pages/Usuarios.razor`
- `src/ColoniaVacaciones.Web/Components/Pages/Dashboard.razor`
- `src/ColoniaVacaciones.Web/Components/Pages/CajaPage.razor`
- `src/ColoniaVacaciones.Web/Components/Pages/CajasPage.razor`
- `src/ColoniaVacaciones.Web/Components/Pages/ExcepcionesEconomicas.razor`
- `src/ColoniaVacaciones.Web/Components/Pages/Dialogs/ExcepcionEconomicaDialog.razor`
- `src/ColoniaVacaciones.Web/Components/Pages/Dialogs/CobrarExcepcionDialog.razor`
- `src/ColoniaVacaciones.Web/Components/Pages/Dialogs/HistorialExcepcionesDialog.razor`
- `src/ColoniaVacaciones.Web/Services/ExcepcionEconomicaService.cs`
- `src/ColoniaVacaciones.Web/Services/CajaService.cs`
- `src/ColoniaVacaciones.Web/Services/CierreCajaPdfService.cs`
- `src/ColoniaVacaciones.Web/Services/ReciboPdfService.cs`
- `src/ColoniaVacaciones.Web/Domain/ExcepcionEconomicaInscripcion.cs`
- `src/ColoniaVacaciones.Web/Data/ApplicationUser.cs`
- `src/ColoniaVacaciones.Web/Data/ApplicationDbContext.cs`

Las rutas y archivos deben verificarse en el repositorio antes de redactar una
tarea. No suponer que un archivo sigue existiendo si DeepSeek lo reemplazó o
integró en otro componente.

## Estado de trabajo conocido

- Tandas 1 a 13 ejecutadas. La última es la Tanda 13
  (`Confirmaciones visuales de excepciones económicas`).
- T11 incorporó el rol `ComisionDirectiva`, las excepciones económicas
  auditables, el reflejo configurable en caja y los totales teórico/real/
  bonificado en dashboard y cierres.
- T12 exige caja abierta al cobrar una excepción reflejada, mantiene exentos
  `$0` y el reflejo deshabilitado, y protege contra doble cobro.
- T13 agregó tarjetas de identidad con fotos de titular y niño, confirmación y
  éxito visuales, y un diálogo exclusivo para cobrar excepciones.
- Compilación de referencia: `dotnet build -c Debug` con 0 errores y 14
  advertencias NU1902/NU1903 de `SixLabors.ImageSharp` 2.1.9.
- La app de desarrollo se ejecuta en `http://localhost:5032`.
- Las pruebas de T11/T12/T13 se realizaron sobre copias temporales de la base de
  desarrollo, eliminadas al finalizar.
- La migración de T11
  `20261221125443_AddExcepcionEconomicaInscripcion` está aplicada en desarrollo
  y en producción (2026-12-21).
- La app con T11/T12 se publicó en producción el 2026-12-21; el sitio quedó
  operativo y el rol `ComisionDirectiva` se creó al iniciar la nueva versión.
- Backup de la app previa:
  `C:\inetpub\colonia_ANTES_T11T12_20261221_1215` en el servidor de producción.
- `scripts/db-migraciones.sql` incluye las migraciones hasta T11.
- El último publish generado y desplegado es el de T11/T12.
- Tanda 13 está implementada y probada en desarrollo; pendiente de publicar.
- No crear ni aplicar migraciones sin autorización expresa.
- No publicar ni modificar producción sin autorización expresa.

## Publicación y despliegue

- **Regla de oro — Producción:** preguntar al usuario al menos 2 veces
  (idealmente 3) antes de publicar, migrar o cambiar producción. Explicar
  alcance, migraciones pendientes, backup, impacto y rollback; esperar
  confirmación explícita para esa operación. Primero preguntar, después trabajar.
- El servidor de producción tiene .NET 10; el proyecto usa .NET 8. Publicar con
  el paquete autocontenido.
- Comando:
  `powershell -NoProfile -ExecutionPolicy Bypass -File .\scripts\publicar.ps1 -Autocontenido`.
- El script copia `_scripts`, reemplaza `appsettings.json` por la configuración
  de producción y deja `web.config` con `ASPNETCORE_ENVIRONMENT=Production`.
- La migración de T11 y el publish de T11/T12 ya están aplicados en producción;
  antes de un nuevo despliegue, verificar el estado y regenerar el paquete.
- No publicar ni subir sin autorización expresa.

## Método para una nueva tarea

1. Leer este archivo, `AGENTS.md`, `DSHActions.md` e `InstruccionesGPT.md`.
2. Identificar el módulo y el objetivo concreto.
3. Localizar los archivos relacionados usando búsquedas específicas.
4. Analizar sin modificar código.
5. Presentar diagnóstico y propuesta.
6. Tras aprobación, agregar una tanda precisa a `DSHActions.md`.
7. Después de la ejecución, auditar cambios, compilación y warnings.
8. Actualizar este documento y `HistorialCambios.md` si cambió la arquitectura,
   una ruta, un archivo relevante o una regla funcional.
