# Historial de cambios y decisiones

Este archivo resume las tandas aprobadas y ejecutadas. No reemplaza el detalle
operativo de `DSHActions.md`.

El detalle archivado de las Tandas 1 a 12 está en
`docs/historico/DSHActions_historico.md`.

## Tandas ejecutadas

### Tandas 1 a 3

- Unificación del flujo público de inscripción para socios y particulares.
- Soporte para niños con condiciones y domicilios independientes.
- Mejoras iniciales de ficha, firma, resumen y comprobante de pago.

### Tanda 4

- Simplificación de la firma y de la pantalla inicial del adulto responsable.

### Tanda 5

- Correcciones de ancho y margen en móviles.
- Ficha por secciones para domicilio, teléfonos, salud y autorización/firma.
- Estados visuales para secciones pendientes y completas.

### Tanda 6

- Mejoras del flujo público, validaciones, resumen, confirmación, comprobante y
  ayudas de uso.

### Tanda 7

- Simplificación de los pasos Titular y Niños.
- Reducción de textos y caminos duplicados.

### Tanda 8

- Restauración de fotografías del adulto y de los niños.
- Fallback visual cuando no existe fotografía.
- Verificación responsive y compilación sin errores.

### Tanda 9

- Condición visible `Socio activo jubilado` cuando corresponde, manteniendo
  separado el número permanente de socio.
- Flujo único para agregar niños, con un solo botón
  `Ingresar datos del niño` y búsqueda única del DNI del niño.
- Diferenciación entre niño ligado al titular y niño particular, incluido el
  bloque de hijos ligados.
- Se quitó la creación pública de barrios; la sede conserva la administración
  interna.

### Tanda 10

- Corrección de legibilidad del cierre de caja térmico: texto negro, fondo
  blanco y líneas finas en lugar de la franja gris.
- El cierre reserva 30 mm antes de `Firma del cajero`.
- Pruebas de impresión con POS-80; la EPSON TM-T20III presentó error en el
  entorno de desarrollo.

### Tanda 11

- Roles y usuarios: se agregó `ComisionDirectiva`, gestión de roles múltiples,
  edición y eliminación de usuarios, y el switch
  `ReflejarExcepcionesEnCaja` (habilitado por defecto).
- Excepciones económicas auditables: entidad
  `ExcepcionEconomicaInscripcion`, servicio, página, diálogos e historial.
- Autorización entre `$0` y el precio máximo, una sola excepción vigente,
  conservación del historial y bloqueo de modificaciones sobre inscripciones
  pagadas.
- Cobro desde la caja propia del usuario con reflejo configurable; `$0` no crea
  movimiento y el cobro general bloquea inscripciones con excepción vigente.
- Movimientos de caja con `EsExcepcionEconomica`, `MontoBonificado` y
  `PrecioLista`, manteniendo `Monto` como dinero real.
- Dashboard, PDF y cierre de caja con totales teórico, cobrado real y
  bonificado, y detalle de excepciones.
- Migración `20261221125443_AddExcepcionEconomicaInscripcion` y actualización de
  `scripts/db-migraciones.sql`.

### Tanda 12

- El cobro de una excepción reflejada exige caja abierta del usuario
  autenticado. Si no existe, bloquea con
  `Abrí tu caja antes de registrar una excepción.` sin generar movimiento,
  recibo ni pago.
- `$0` y el reflejo deshabilitado no exigen caja general.
- Se valida la caja propia en la rama del servicio antes de persistir; no se
  acepta una caja enviada por la interfaz.
- Protección contra doble cobro mediante bloqueo en la página y un semáforo por
  inscripción en el servicio.

### Tanda 13

- Tarjetas de identidad con foto del titular y del niño en autorización,
  confirmación, éxito y cobro de excepciones.
- Nuevo diálogo exclusivo `CobrarExcepcionDialog`, separado del cobro general.
- Confirmación visual de bonificación alta y de `$0`; exoneración sin forma de
  pago ni movimiento de caja.
- Fallback con icono de contorno de persona cuando falta una foto.
- Se conservaron las validaciones de caja propia, doble cobro y reflejo
  deshabilitado.
- Ajuste posterior: acciones de la tabla como iconos con tooltip (32 px),
  iconos de 18 px en una sola línea, columna `Contingente` sin salto de línea y
  columna `Excepción vigente` mostrando solo la bonificación.
- Iconos de PDF reemplazados por badge rojo `PDF`, incluidos los recibos de Caja;
  botones `Cobrar` de Inscripción convertidos a iconos con tooltip y sin la
  palabra `Cobrar`.
- `Ver recibos` y `Ver comprobante` pasaron a iconos con tooltip en Cajas y en
  el historial de cajas.
- `Ver recibos` usa icono de recibo; `Ver comprobante` usa icono de imagen o
  badge PDF según el tipo del archivo subido.
- El cierre de caja y los indicadores Teórico/Bonificado solo muestran el
  detalle de excepciones cuando la caja tiene movimientos de excepción.
- Se restringió la navegación del rol `Cargador`: sin Inicio, Dashboard,
  catálogos ni reportes; sus rutas quedan protegidas y el inicio operativo es
  Inscripción.
- Los cobros iniciados desde un comprobante adjunto preseleccionan
  Transferencia como forma de pago.
- Se modernizó el botón `Ver recibos` de Cajas con icono redondeado y estilo
  tonal.
- El historial de cajas filtra las cajas de Admin y Comisión Directiva para el
  rol `Cargador`; Admin y Comisión Directiva ven el historial completo.

## Estado actual

- Tandas 1 a 13 ejecutadas.
- La app de desarrollo corre en `http://localhost:5032`.
- Compilación de referencia: 0 errores y 14 advertencias NU1902/NU1903 de
  `SixLabors.ImageSharp` 2.1.9.
- Las pruebas de T11/T12/T13 se realizaron sobre bases temporales, eliminadas al
  terminar.
- La base de desarrollo conserva la migración de T11 y el rol
  `ComisionDirectiva`.
- El 2026-12-21 se aplicó en producción la migración de T11; la base quedó con
  las 29 migraciones. Backup previo:
  `C:\Program Files\Microsoft SQL Server\MSSQL16.SQLEXPRESS\MSSQL\Backup\ColoniaVacaciones_ANTES_T11_20261221_120454.bak`.
- El 2026-12-21 se publicó y desplegó T11/T12 en producción con el paquete
  autocontenido; el sitio quedó HTTP 200 y el rol `ComisionDirectiva` quedó
  sembrado. Backup de la app previa:
  `C:\inetpub\colonia_ANTES_T11T12_20261221_1215`.
- Tanda 13 está implementada y probada en desarrollo; pendiente de publicar.

## Pendientes de despliegue

- Subir manualmente el paquete de T13 (`publish\publish-colonia-autocontenido.zip`,
  generado el 2026-12-21).
- Cambiar la contraseña de `admin` en producción.
- No publicar ni modificar producción sin autorización expresa.

## Decisiones permanentes

- La inscripción pública es mobile-first.
- La interfaz debe ser comprensible para adultos con poca experiencia digital.
- Cada niño tiene ficha y domicilio de transporte propios.
- La sede conserva las funciones internas de administración y creación de
  barrios.
- Las tareas técnicas deben pasar por `DSHActions.md` antes de la ejecución.
- Cada nueva tanda debe indicar archivos exactos, alcance, pruebas y criterios
  de aceptación.
- Las excepciones económicas se registran con auditoría, motivo, autorizante,
  fecha y una sola vigencia por inscripción. No se usa el cobro general para
  importes menores.
- El cobro de una excepción reflejada exige caja abierta propia; nunca se toma
  la caja de otro usuario.
- La bonificación se informa separada del dinero real en caja, dashboard y
  cierres.
- `AGENTS.md`, `ContextoProyecto.md` e `HistorialCambios.md` mantienen el
  contexto operativo; `DSHActions.md` conserva el detalle de cada tanda.
- **Regla de oro — Producción:** no publicar, migrar ni cambiar producción sin
  preguntar al usuario al menos 2 veces (idealmente 3), informar alcance,
  migraciones, backup, impacto y rollback, y obtener confirmación explícita
  para esa operación. Primero preguntar, después trabajar.
- Las confirmaciones de excepciones muestran fotos de titular y niño, y el cobro
  de excepciones usa un diálogo exclusivo separado del cobro general.

## Formato para registrar una nueva tanda

### Tanda N — Título

- Objetivo:
- Archivos afectados:
- Cambios principales:
- Resultado de compilación:
- Warnings:
- Observaciones:
- Fecha:
