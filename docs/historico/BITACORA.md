# BITÁCORA — Colonia de Vacaciones 2027

> **DOCUMENTO HISTÓRICO.** Registro de funcionalidades hasta 2026-12-17. No usar como estado actual.
> Estado vigente: `AGENTS.md`, `DSHActions.md` y `ContextoProyecto.md`.

Registro de tareas y cambios. Estados: ✅ Hecha · 🟡 En curso · ⏳ Pendiente.

---

## Tablero de tareas

| # | Tarea | Estado | Notas |
|---|-------|:------:|-------|
| 1 | Login por usuario + roles (Admin/Cargador) | ✅ | `admin` / `cargador` |
| 2 | Página Usuarios (alta/baja) | ✅ | Solo Admin |
| 3 | Configuración del evento (año, no socios, contingentes, precios, cupos, excepciones) | ✅ | |
| 4 | ABM Particulares | ✅ | |
| 5 | ABM Enfermedades | ✅ | 5 enfermedades seed |
| 6 | ABM Barrios | ✅ | 468 barrios |
| 7 | ABM Grupos de edad | ✅ | |
| 8 | ABM Minibuses y Personal | ✅ | |
| 9 | Búsqueda de socio por DNI del titular o del hijo | ✅ | |
| 10 | Tarjeta del titular + árbol de hijos en edad (4–12) | ✅ | |
| 11 | Stepper de inscripción socio (5 pasos) | ✅ | Socio → Contingentes → Niños → Médica → Confirmar |
| 12 | Una inscripción por niño por contingente (multi) | ✅ | |
| 13 | Domicilio detallado del niño | ✅ | calle/nro/mz/lote/piso/dpto/edificio/ref/barrio/localidad |
| 14 | Ficha médica del niño | ✅ | grupo sanguíneo, obra social, alergias, medicación, etc. |
| 15 | Firma digital | ✅ | canvas → JPEG |
| 16 | PDF ficha A4 (1 página) | ✅ | logo, fotos, mapa, firma |
| 17 | Mapa del domicilio en el PDF (centrado) | ✅ | OSM 3x3 tiles + crop + marcador |
| 18 | Coords verificadas como link en PDF | ✅ | |
| 19 | Reporte listado por barrio (pantalla + PDF) | ✅ | |
| 20 | Hoja de ruta por barrio (optimizada) | ✅ | vecino más cercano + OSRM |
| 21 | Caja por usuario (apertura) | ✅ | `/caja` |
| 22 | Cobros con recibo (80 mm térmica) | ✅ | |
| 23 | Cierre de caja / rendición (80 mm) | ✅ | |
| 24 | Inscripción de particulares / no socios | ✅ | botón en la misma pantalla |
| 25 | Fotos titular/niño en particulares | ✅ | 320×320 |
| 26 | Talla de remera (socios y particulares) | ✅ | |
| 27 | Verificación de domicilio obligatoria | ✅ | con mapa + pegar coords de Google |
| 28 | Teléfonos padre/madre obligatorios | ✅ | |
| 29 | Médica obligatoria (grupo/obra social/talla/nada) | ✅ | |
| 30 | Copiar entre hermanos (teléfonos siempre, domicilio opcional) | ✅ | modal con fotos + flecha animada |
| 31 | Opciones de precio particulares (base/sin costo/especial) | ✅ | |
| 32 | Crear barrio nuevo desde el autocompletar | ✅ | |
| 33 | Publicación en IIS | ⏳ | guía en `PUBLICACION.md` |
| 34 | Regla de firewall TCP 5032 (LAN) | ⏳ | requiere admin |
| 35 | Corregir typo barrio `573 SAN FERNADO` | ⏳ | |
| 36 | Minibús/chofer en hoja de ruta | ⏳ | hoy muestra `-` |
| 37 | Foto del título/niño en PDF para socios sin foto | ✅ | silueta gris cuando no hay foto |
| 38 | Precio de particulares por contingente | ✅ | `PrecioParticular` opcional; fallback al precio de socio |
| 39 | Forma de pago (efectivo/transferencia) en caja | ✅ | se guarda en el movimiento y sale en recibo y cierre |
| 40 | Control de niño ya inscripto (duplicados) | ✅ | badge "Ya inscripto", checkbox bloqueado si ya está en todos los contingentes elegidos y no se cobra lo omitido |
| 41 | Socio pasivo / no socio: bloquear y derivar a la sede | ✅ | "Dirigirse a la sede para inscripción particular, en Entre Ríos 235" |
| 42 | Estado de pago por inscripción (pendiente / pagado) | ✅ | se inscribe sin cobrar; botón "Cobrar" en `/inscripcion` registra caja y recibo |
| 43 | Excepción de precio por inscripción | ✅ | `EsExcepcion` + `MotivoExcepcion`; chip violeta con el motivo |
| 44 | Catálogo de tipos de excepción | ✅ | ABM en Configuración, categoría cobro/edad, usado en las estadísticas |
| 45 | Capacidad diferente / discapacidad en la ficha | ✅ | switch + detalle + certificado |
| 46 | Dashboard de la temporada | ✅ | `/dashboard`: KPIs, por contingente, recaudación, excepciones, barrios, ficha médica y transporte |
| 47 | Estadísticas extra + exportación del dashboard | ✅ | edad, grupo etario, obra social, grupo sanguíneo, evolución diaria y PDF A4 |
| 48 | Recaudación unificada con caja | ✅ | "Cobrado" sale de los movimientos de caja; "Pendiente" = esperado − cobrado; eventos/contingente imputados en el movimiento |
| 49 | DNI y N° de socio en el recibo | ✅ | `MovimientoCaja.TitularDni` / `TitularNroSocio`; se imprimen bajo el titular |
| 50 | Circuito público: socio se inscribe sin login | ✅ | `/inscripcion-colonia` anónima, layout sin menú, mensaje "pagar en sede" |
| 51 | Recepción cobra inscripciones pendientes | ✅ | solapa "Cobros pendientes" en `/inscripcion`, cobro con caja del usuario |
| 52 | Portada pública con flyer + botón que late | ✅ | `/inscripcion-colonia` → `/inscripcion-colonia/formulario` |
| 53 | Barra superior con logo + "Sindicato Empleados de Comercio" y botón celeste | ✅ | visible siempre, público y personal |
| 54 | Quitar Certificado médico del formulario | ✅ | se mantiene el campo en la base pero no se pide |
| 55 | Confirmar domicilio con GPS del celular | ✅ | botón "Usar mi ubicación" + `js/geo.js` (necesita HTTPS en producción) |
| 56 | Comprobante de transferencia del socio | ✅ | tabla `ComprobantesPago`; el cajero lo ve antes de cobrar |
| 57 | Página pública para subir comprobante por DNI | ✅ | `/inscripcion-colonia/comprobante` + link en la portada |
| 58 | Visor de comprobante con zoom y datos + cobrar | ✅ | diálogo en Cobros pendientes; archivo inline; botón Cobrar con monto/forma de pago |
| 59 | Subida de comprobante por HTTP (sin SignalR) | ✅ | fotos comprimidas en el navegador; `POST /api/comprobantes/subir`; evita que se caiga el circuito |
| 60 | Subida de comprobante con formulario HTML (sin JS) | ✅ | `POST /api/comprobantes/subir-form` multipart; funciona en cualquier celular |
| 61 | Estilo del selector de archivo | ✅ | input estilizado (borde punteado + botón celeste) |
| 62 | Nombres sin repetir + contingente en caja y recibo | ✅ | un niño por línea con su contingente |
| 63 | Recibo compacto: "(1º y 2º conting.)" y concepto "Inscripción a 1º y 2º contingente." | ✅ | etiquetas cortas por orden de contingente |
| 64 | Botón Volver + logo navegable | ✅ | logo lleva a la portada; botón "Volver" en formulario y comprobante |
| 65 | Selector de archivo con estilo propio (label) | ✅ | sin botón nativo; visible igual en cualquier navegador |
| 66 | Botón "spotlight" de prueba | ✅ | `/prueba-boton`; `Components/UI/SpotlightButton` + CSS aislado + módulo JS |
| 67 | CSS aislado de componentes habilitado | ✅ | link a `ColoniaVacaciones.Web.styles.css` en App.razor |
| 68 | Ficha del niño por secciones | ✅ | secciones Domicilio / Teléfonos / Salud / Firma con ✓ y botones Continuar a… / Anterior |
| 69 | Secciones sin `MudTabs` (control propio) | ✅ | el binding de tabs no cambiaba; ahora botones propios; en celular 2 filas |
| 70 | Ficha compacta en celular | ✅ | título 1 línea, sin Volver, leyenda corta, cabecera 1 línea, secciones con iconos en 1 fila y ancho completo |
| 71 | Recuperar alto en la ficha | ✅ | campos en 2 columnas, menos separación de grilla, botones compactos y secciones solo-icono en pantallas <360 px |
| 72 | Corregido recorte a la derecha en la ficha | ✅ | la grilla tenía margen negativo; ahora ancho 100% sin desborde |
| 73 | Teléfonos del papá y la mamá en una línea cada uno | ✅ | campos de ancho completo con ícono 👨/👩 |
| 74 | Salud con toggles SÍ/NO y normalización de obra social | ✅ | icono + estado por afección; detalle condicional; obra social trim + mayúsculas al perder foco |
| 75 | Flujo de firma y copia entre hermanos | ✅ | leyenda nueva; al firmar se contrae y muestra chip "Ficha Completa"; pregunta copiar domicilio+teléfonos y sigue en Salud |
| 76 | Pestaña Firma: botón que late, chip y descarga | ✅ | pulso si no está firmada; chip "Ficha firmada" bajo el botón; descargar sin firmar muestra modal |
| 77 | Modal de datos faltantes al avanzar | ✅ | botón Siguiente ya no se deshabilita: muestra qué falta por niño y sección |
| 78 | La inscripción ya no cobra al confirmar | ✅ | queda pendiente de pago; se cobra en Inscripciones → Cobros pendientes |
| 79 | Estado de inscripciones del socio al buscarlo | ✅ | por hijo: contingente y estado de pago; avisa si están todos, algunos o ninguno inscripto |
| 80 | No permitir elegir contingentes ya completos | ✅ | opción deshabilitada con chip "ya inscriptos"; si queda uno solo se selecciona solo |
| 81 | Listado completo de inscriptos | ✅ | pestaña "Todos los inscriptos" con filtros Todos/Pagados/Pendientes, contingente y búsqueda |
| 82 | Foto y ficha completa en el listado | ✅ | miniatura por niño; botón de ficha muestra domicilio, teléfonos, salud y la firma del padre/madre |
| 83 | Ticket de cierre de caja legible | ✅ | un movimiento por bloque: recibo + importe, hora/forma de pago, titular e inscriptos en líneas separadas |
| 84 | Fondo gris en la línea de recibo e importe | ✅ | banda gris por movimiento para escanear el ticket más rápido |
| 85 | Foto del hijo en el estado de inscripciones | ✅ | miniatura junto al nombre en el panel del socio |
| 86 | "¿Sabe nadar?" con el mismo control SÍ/NO | ✅ | igual que Diabético/Asmático; arranca en NO y alterna |
| 87 | Fotos en el visor del comprobante | ✅ | foto del titular y de cada niño en la tabla |
| 88 | Confirmación antes de cobrar + chips en "Registrar cobro" | ✅ | aviso destacado ¿controlaste transferencia/efectivo?; diálogo con foto, Socio N°, contingentes y niños |
| 89 | Diálogo de cobro: orden niño+contingente, sin texto naranja ni spinners | ✅ | chips por niño y su contingente ("1º y 2º", "1º, 2º y 3º"); importe sin botones +/- |
| 90 | Confirmación al cerrar caja | ✅ | checklist de controles + casilla obligatoria; el botón queda bloqueado hasta tildarla |
| 91 | No firmar la ficha con datos incompletos | ✅ | modal con lo que falta y salto a la primera sección incompleta |
| 92 | Domicilio sin Google Maps y Siguiente bloqueado al inicio | ✅ | quedan Comprobar y Mi ubicación; el paso Socio no avanza hasta validar socio activo |
| 93 | Chip "Completar ficha" / "Ficha Completa" bajo el nombre | ✅ | ámbar mientras falta; verde al completar |
| 94 | Etiquetas de campos más grandes en inscripción y comprobante | ✅ | 16 → 17,92 px (flotante 12 → 13,44 px) |
| 95 | Botones destacados en el mapa de confirmación | ✅ | "Usar esta ubicación" grande en verde; "Ubicar" relleno |
| 96 | Contingentes como lista con check y fechas | ✅ | tarjetas con inicio/fin; se tocan para seleccionar; las completas quedan bloqueadas |
| 97 | Chip "YA INSCRIPTOS" bien visible | ✅ | pastilla verde oscura con tilde, 14,7 px y texto blanco en línea propia |
| 98 | Modo oscuro eliminado + naranja más legible | ✅ | se quitó el botón y la preferencia guardada; naranja de texto/acciones pasó a #D9480F |
| 99 | Salud con tarjetas SÍ/NO grandes | ✅ | cada condición es una tarjeta con ícono, "SÍ/NO" grande y switch; verde cuando está activa |
| 100 | Selector de talle con iconos de remera | ✅ | grilla de 12 talles; el elegido se resalta en celeste |
| 101 | Medicación con medicamento, horario y dosis | ✅ | 3 campos al activar "Medicado"; se guardan (migración MedicacionHorarioDosis) y salen en la ficha/PDF |
| 102 | Campo "Usa anteojos" | ✅ | tarjeta SÍ/NO en Salud (migración UsaAnteojos); sale en ficha, PDF y estadística del dashboard |
| 103 | Orden corregido de los campos de medicación | ✅ | los 3 campos aparecen justo debajo de "Medicado"; "Usa anteojos" quedó después |
| 104 | Datos para transferencia en las pantallas públicas | ✅ | alias sec.comercio.sgo, banco BSE, titular y CUIT, con botón "Copiar alias" |
| 105 | Datos de transferencia en una línea cada uno + título de ventana | ✅ | pestaña: "Inscripción Colonia de Vacaciones 2027" (y "- Subir comprobante") |
| 106 | Título "Inscripción Colonia de Vacaciones 2027" visible en subir comprobante | ✅ | línea superior con sol + texto, antes de "Subir comprobante de pago" |
| 107 | Botón "Ir a Mercado Pago" junto a "Copiar alias" | ✅ | abre mercadopago.com.ar en pestaña nueva |
| 108 | Logos de BSE y Mercado Pago | ✅ | logo BSE junto al banco y logo MP en el botón (imágenes en wwwroot/images) |
| 109 | Modal final de inscripción + botones de pago más visibles | ✅ | al confirmar: modal con alias y botones "Cargar comprobante"/"Salir"; logo MP 30 px; intenta abrir la app de MP |
| 110 | Datos del socio más grandes | ✅ | nombre 19,5 px, DNI/N° socio 14,7 px, chip "Socio activo" 15,2 px y estado 16 px |
| 111 | Leyenda del paso Contingentes más grande | ✅ | "Seleccioná el contingente en el que vas a inscribir" a 16,8 px con ícono grande |
| 112 | DNI y edad de los niños más grandes (consistente) | ✅ | pills 11,5 → 14,4 px y nombre 17,9 px; escala unificada en la app |
| 113 | Chips y solapas de la ficha más grandes (paso 4) | ✅ | estado 14,4 px, solapas 13,1 px sin truncar el texto |
| 114 | Leyenda "Completar la ficha de cada niño" más grande | ✅ | 12,8 → 16 px en negrita, ícono 22 px |
| 115 | Título visible en cada sección de la ficha | ✅ | "Domicilio", "Teléfonos de los padres", "Salud" y "Firma de la ficha" en 17,6 px con ícono y línea |
| 116 | Talle de remera al final de la ficha médica | ✅ | ahora va después de "Observaciones importantes" |
| 117 | Firma: texto más grande, botones/chips 16 px y naranja más visible | ✅ | indicación 17,6 px negrita; naranja #C2410C (contraste ~5:1) |
| 118 | Leyenda del paso 3 más grande | ✅ | "Marcá los hijos que querés inscribir" a 16,8 px con ícono grande |
| 119 | Resumen del paso 5 más grande + botón que late rápido | ✅ | títulos/nombre 18,4 px, chips 15,2 px; "Confirmar inscripción" late cada 0,85 s |
| 120 | Corregida superposición de etiquetas en los campos | ✅ | se quitó el override de tamaño de `.mud-input-label`; el borde ya no cruza el texto |
| 121 | Etiqueta fija arriba del campo en inscripción y comprobante | ✅ | etiqueta 13,6 px en negrita sobre la caja; nunca se superpone con el borde |
| 122 | Rediseño de "Subir comprobante" estilo tarjetas | ✅ | eyebrow + título grande, tarjeta DNI con botón Buscar, tarjeta de transferencia con "Paso 2", filas con copiar y botones MP/Alias |
| 123 | Se quitó Google Maps y la verificación de domicilio | ✅ | domicilio a mano; validación solo pide calle y barrio (sin GPS) en ficha y particulares |
| 124 | Corregido: el modal ya no pide "ubicación (GPS)" | ✅ | faltaba borrar esa condición en FaltantesFicha (quedó por diferencia de fin de línea) |
| 125 | Titular vacío en comprobantes/cobros | ✅ | el endpoint resuelve el titular si no viene; pendientes usa particular/niño como respaldo; se completaron los movimientos viejos |
| 126 | Historial de cajas con recibos y comprobantes | ✅ | página "Cajas (historial)" y detalle por caja; los cobros por transferencia abren el comprobante (foto/PDF) |
| 127 | Totales en el historial y detalle de caja | ✅ | columnas Efectivo/Transferencia/Total por caja y pie con Efectivo, Transferencia y TOTAL |
| 128 | Publicación con conexiones de producción | ✅ | appsettings (ambos) = SQL 192.168.1.240,1430; web.config con ASPNETCORE_ENVIRONMENT=Production; ZIP normal y autocontenido regenerados |
| 129 | Causa de "todos los hijos inscriptos": faltaba evento/contingentes | ✅ | mensaje corregido cuando no hay contingencias; evento 2027 + 2 contingencias creados en producción (script evento-2027.sql) |
| 130 | Separador de miles en montos | ✅ | cultura es-AR global; campos numéricos de montos con Format=N0 (cobrar, caja, precios) |
| 131 | Separador de miles con espacio y sin decimales | ✅ | formateador central Formatos.Monto (`$ 100 000`); aplicado a páginas, PDFs y campos numéricos |
| 132 | Guardado de contexto y skills | ✅ | CONTEXTO.md y PUBLICACION.md actualizados; skills certificado-win-acme y publicacion-colonia; ZIP regenerados |
| 133 | Pantalla de comprobante: orden y botones | ✅ | Datos de transferencia antes de la búsqueda por DNI; se quitaron "Ir a Mercado Pago" y "Copiar Alias" (queda el Copiar chico) |
| 134 | Comprobante: datos de transferencia desplegables | ✅ | <details> colapsable (cerrado por defecto); texto de ayuda movido entre transferencia y búsqueda por DNI |
| 135 | Comprobante: chip Paso 2, modal sin pendientes y sin Volver | ✅ | Título en una línea sin chip; aviso de "sin inscripciones pendientes" en modal destacado; botón Volver quitado |
| 136 | Comprobante rediseñado en 3 pasos (rama rediseno) | ✅ | Buscar socio → seleccionar y subir archivo → listo para enviar; vista previa del archivo, envío sin recargar y SALIR en la barra. No se publicó: solo rama rediseno |
| 137 | Comprobante: título y pantalla final | ✅ | Se restauró el título grande "Subir comprobante de pago"; al enviar muestra "Inscripción finalizada · Solicitá los comprobantes digitales en la sede" |
| 138 | Subida de archivos en el comprobante (vista nueva) | ✅ | Input de archivo accionado por etiquetas (mejor en celular) y reintento de inicialización JS; probado con fotos y PDF, con cambio de archivo y envío |
| 139 | Subida del comprobante por formulario nativo | ✅ | El envío volvió al POST nativo `/api/comprobantes/subir-form` (como la versión anterior); JS solo para vista previa y abrir el envío. Probado foto y PDF |
| 140 | Sacar foto desde el celular | ✅ | Input de cámara dedicado (`accept="image/*" capture="environment"`) con botón "SACAR FOTO" separado de "ELEGIR PDF O FOTO"; el endpoint toma el archivo no vacío. Probado cámara y archivo |
| 141 | Subida: botones siempre activos y JS más compatible | ✅ | Sin `forEach`/`classList` en el JS (se usan IDs); se puede elegir archivo antes de marcar la inscripción y al marcarla avanza al paso 3. Probado foto y PDF |
| 142 | Foto de cámara: avanzar sin esperar la miniatura | ✅ | `ArchivoListo` se invoca primero y la miniatura se genera después (con timeout); listeners directos en los inputs; error visible junto a los botones. Probado cámara y archivo |
| 143 | Título del comprobante en una línea | ✅ | `.comp-titulo` con `white-space: nowrap` y tamaño responsivo (`clamp`) para que entre en una línea desde 320px |
| 144 | Inscripción pública de particulares | ✅ | Nueva pantalla `/inscripcion-colonia/particular`; el formulario de socios redirige automáticamente cuando el DNI no es socio activo. Reutiliza Particular y Ninos por DNI, toma datos de ex socios y sus hijos, permite agregar hijos, misma ficha que socio, firma, precio particular y guardado para próximas contingencias. Probados ex socio, nuevo particular y reutilización |
| 145 | Comprobante para particulares | ✅ | Búsqueda de la familia por DNI en `Particulares` además de la base sindical; carga inscripciones por `SocioCuil` o `ParticularId`; el POST valida `particularId` y guarda el DNI del titular |
| 146 | Ficha particular: firma, fotos y PDF | ✅ | La firma se renueva en cada inscripción; foto opcional del titular y de los hijos; descarga de ficha PDF con datos particulares |
| 147 | Migración y script de migraciones | ✅ | `AddParticularCuilNroSocioAnterior` (CUIL, N° socio anterior e índices por DNI); `scripts/db-migraciones.sql` actualizado a 25 migraciones y con `QUOTED_IDENTIFIER ON`; probado en base temporal desde cero |
| 148 | Edad particular: validación inmediata | ✅ | Al ingresar una fecha de nacimiento fuera de 4–12 años, el hijo se desmarca solo, el checkbox queda bloqueado y la tarjeta muestra el motivo con la edad calculada; también se informa al intentar avanzar/confirmar |
| 149 | Excepciones de edad en inscripción interna | ✅ | Edad calculada al inicio del contingente elegido. Caso 1: 3 años que cumple 4 dentro del período del contingente (grupo 4/5). Caso 2: 13 años en el grupo 10/11/12. Solo visible para Admin/Cargador |
| 150 | Solicitud y autorización de excepciones de edad | ✅ | El Cargador solicita desde el diálogo de inscripción; cualquier Admin autoriza (también puede autorizar directamente). Pestaña **Autorizaciones de edad** con estado, auditoría y acciones; migración `AddAutorizacionEdad`, entidad y vínculo con la inscripción. `db-migraciones.sql` actualizado a 26 y probado en base temporal. Probado con Cargador y Admin y con fechas dentro/fuera de la segunda contingencia |
| 151 | Condición Socio/Particular en la inscripción interna | ✅ | Búsqueda de socios, listado de inscriptos, cobros pendientes, ficha del niño, diálogo de inscripción y autorizaciones de edad muestran **Niño** y **Padre/tutor** como Socio o Particular. La condición se deriva de la inscripción (socio activo → Socio; particular o ex socio → Particular). Se guarda `EsSocio` en `AutorizacionesEdad` (migración `AddAutorizacionEdadEsSocio`); script actualizado a 27 y probado en base temporal |
| 152 | Socio activo inscribe particulares como tutor | ✅ | El socio activo puede inscribir nietos/particulares desde el formulario público particular (enlazado desde el formulario de socios) y desde la inscripción interna (botón “Inscribir un particular”). Los niños quedan como **Particular** con precio particular y el abuelo/tutor como **Socio**. Búsqueda de cada niño por DNI (reutiliza `Nino` o datos del sindicato) y alta manual como fallback. `Particular.TutorEsSocio` y `EsSocioTitular` en autorizaciones; migración `AddTutorSocioParticular`, script a 28. Probado con tutor activo, nieto de 5 años y dos contingencias |
| 153 | Habilitar inscripción a particulares | ✅ | Nuevo menú **Habilitar particulares** (solo Admin) con interruptor para abrir/cerrar la inscripción a particulares. Usa `Evento.AceptaParticulares` y el cambio se aplica inmediatamente. Mientras está cerrada, la app pública particular muestra “Inscripción a particulares cerrada”, el enlace del socio tutor se oculta, y en `/inscripcion` se oculta el botón de tutor y la solapa de particulares. También se valida al confirmar y al persistir. Probado cerrando y reabriendo |
| 154 | Recibo térmico más legible | ✅ | El PDF del recibo pasó a 72 mm de ancho útil (papel térmico de 80 mm), con margen lateral de 0,5 mm. Se aumentaron las letras (cuerpo 8→10 pt, total 13→16 pt y jerarquía proporcional) y el logo SEC de 26 a 34 pt (+30,8 %). Verificado generando el PDF de muestra: todo el contenido queda dentro del ancho útil y sin recortes laterales |
| 155 | Cierre de caja térmico más legible | ✅ | Mismo criterio que el recibo: ancho útil 72 mm, margen lateral 0,5 mm, logo SEC de 24 a 32 pt (+33 %) y letras más grandes en todo el cierre. Se ajustó el cálculo de alto para que un cierre con 12 movimientos y varios inscriptos entre en una sola página (antes podía partirse en dos). Verificado con PDF de muestra |
| 156 | Sombreado del cierre en térmica | ✅ | La banda de cada movimiento pasó de `Grey.Lighten3` a `Grey.Lighten1`, porque el gris anterior salía blanco en la impresora. Ahora la franja se imprime y separa visualmente cada recibo |
| 157 | Importes en una línea y sin scroll horizontal a 1024 | ✅ | `Formatos.Monto` usa espacios duros (NBSP) para que los importes nunca se partan en dos líneas. Las tablas compactan el padding lateral por debajo de 1200 px y la tabla de autorizaciones de edad pasa a vista apilada por debajo de 1280 px. Verificado a 1008, 1024, 1280 y 1366 px: sin scroll horizontal ni scroll interno en tablas |
| 158 | Reimprimir recibo desde historial de cajas | ✅ | En **Historial de cajas → Ver recibos**, cada movimiento tiene ahora un ícono de recibo que descarga el PDF emitido con el mismo formato del recibo térmico. Se centralizó la generación desde `MovimientoCaja` en `ReciboPdfService.GenerarDesdeMovimiento`; también se usa desde la caja abierta. Probado descargando el recibo de REC-001027 y verificado sin scroll horizontal a 1008, 1024 y 1280 px |
| 159 | Formulario particular más corto desde el celular | ✅ | El paso del titular muestra solo apellido, nombre, DNI, teléfono, calle y barrio; los datos opcionales (tipo doc., CUIL, fecha, sexo, teléfono alternativo, email, número/manzana/lote/piso/dpto./edificio, localidad, referencia y foto) quedan en **Más datos (opcional)**. Se unificaron los teléfonos en contacto + alternativo, se normalizan los legajos existentes y la ficha del niño acepta un solo contacto. Si el DNI no está en el padrón ni en Particulares, se busca su última ficha de una colonia anterior y se precarga. Verificado en 390 y 1024 px, avance de pasos, ficha con un teléfono y recuperación de ficha anterior |
| 160 | Un solo par de flechas en formularios públicos | ✅ | Se quitaron los botones **Anterior / Continuar** internos de cada sección de la ficha en los formularios públicos de particular y de socio. Queda un único **Anterior / Siguiente** general al pie; para moverse entre Domicilio, Teléfonos, Salud y Firma se usan las pestañas de la ficha. Se agregó la indicación correspondiente en el encabezado del paso Ficha. Verificado a 390 px: un solo par de flechas y sin botones intermedios |
| 161 | Modal de datos faltantes con icono y regreso | ✅ | El modal **Faltan datos** usa el icono de la sección que falta (Domicilio, Teléfonos, Salud o Firma) y el botón dice **Volver a [sección]**. Al cerrarlo, la ficha queda expandida en ese niño y abierta en la sección faltante para completar el dato. En pasos generales usa el icono del paso (titular, contingentes, hijos). Verificado en particular con un niño temporal sin salud ni firma: icono de Salud, botón **Volver a Salud** y foco en la sección; datos de prueba eliminados |
| 162 | Aviso al intentar firmar vacío | ✅ | Si se toca **Firmar** sin haber dibujado en el recuadro, el diálogo no se cierra y muestra “Primero firmá dentro del recuadro.”. Al dibujar y firmar, guarda y cierra normalmente. Se agregó la detección de trazo en `firma.js` y se actualizó la versión del script para evitar caché. Probado en particular con un niño temporal: diálogo permanece abierto con el aviso y luego firma correctamente; datos de prueba eliminados |
| 163 | Quitar cartel grande del formulario particular | ✅ | Se eliminó el cartel fijo **“Si sos socio activo, tus hijos del legajo se inscriben en el formulario de socios…”** que ocupaba mucho alto en el celular. El aviso contextual para socios activos se mantiene solo después de buscar el DNI, cuando corresponde |
| 164 | Encabezado de inscripción particular más claro y compacto | ✅ | El formulario particular oculta el buscador después de consultar el DNI (queda **Cambiar DNI**), reemplaza la leyenda larga y el botón grande por los chips **Tutor: Socio activo / Niño: Particular** y un enlace **Inscribir a mis hijos socios**, y comprime la tarjeta del tutor. El título visible pasa a **Inscripción particular 2027**. Verificado a 390 y 1024 px sin scroll horizontal |
| 165 | Contexto para nueva sesión | ✅ | Se creó **`INICIO_SESION.md`** como punto de entrada y se actualizaron `CONTEXTO.md`, `BITACORA.md` y `PUBLICACION.md` al estado del 2026-12-17. Se incorporaron al repo `InstruccionesGPT.md` y `DSHActions.md` como guía y cola del próximo objetivo |
| 166 | Publicar rama `rediseno` en producción | ⏳ | Pendiente de autorización del usuario. La versión publicada es la del 2026-12-14; incluye migraciones 25–28 y todos los cambios de UI posteriores |
| 167 | Flujo público mixto socio/particular | ✅ | Flujo público único en `/inscripcion-colonia/formulario` (y alias `/particular`) usando `InscripcionParticular.razor`. Un socio puede agregar hijos socios del legajo, nietos y otros niños particulares en la misma solicitud; condición, domicilio de retiro, contactos, salud, firma, contingente y precio por niño. Resumen detallado y pruebas en 390 px. Ver `DSHActions.md` |

---

## Registro cronológico

### 2026-11-19
- Creación del proyecto, modelo de dominio, migración inicial.
- Barrios + grupo de edad.

### 2026-11-27
- Ficha médica, domicilio/teléfonos, firmas.
- Precio por contingente.
- Coordenadas y localidad.

### 2026-11-30
- Caja: entidades, migración, servicio, página.
- Recibo 80 mm y cierre de caja 80 mm.
- Geocoding con viewbox por localidad (Santiago / La Banda / Añatuya).
- Inscripción de particulares completa (fotos, talla, verificación de domicilio).

### 2026-12-01
- Talla en socios y en PDF.
- Paso 2 = Contingentes (stepper de 5 pasos).

### 2026-12-07
- Copiar entre hermanos con modal moderno (fotos + flecha animada).
- Validaciones obligatorias (médica, teléfonos, domicilio, sabe nadar).
- Listado por barrio + hoja de ruta con distancias reales (OSRM).

### 2026-12-08
- Opciones de precio para particulares (base / sin costo / especial).
- Creación de `CONTEXTO.md` y `BITACORA.md` para continuar en otra sesión.
- **Fase 2 - Inscripción**: precio de no socios por contingente (`PrecioParticular`), migración `AddPrecioParticularContingente`; campo en el ABM de contingencias, columna en Configuración y uso con fallback en la inscripción de particulares.
- Fotos en avatares: MudBlazor 9 **eliminó** `MudAvatar.Image`; se reemplazó por `<img class="avatar-foto">` dentro del avatar (diálogo copiar entre hermanos y particulares).

---

### 2026-12-09
- PDF ficha: silueta gris en lugar de hueco cuando falta la foto del titular o del niño (verificado renderizando el PDF con y sin foto).
- **Forma de pago** en el cobro de inscripciones: enum `FormaPago` + `MovimientoCaja.FormaPago`, migración `AddFormaPagoMovimiento`; selector en la inscripción (socio y particular), columna en Caja, detalle en recibo 80 mm y desglose efectivo/transferencia en el cierre.
- **Control de duplicados**: el particular avisa y bloquea si el niño ya está inscripto en el contingente; el socio muestra "Ya inscripto" en el árbol, informa los omitidos y cobra solo lo nuevo.
- **Socio pasivo / no socio**: ya no se ofrece inscribir como particular desde la pantalla. Se bloquea el avance y se informa "Dirigirse a la sede para inscripción particular, en Entre Ríos 235". El botón "Inscribir particular" muestra ese aviso (nuevo `AvisoDialog`).
- **Estado de pago**: `Inscripcion.EstadoPago` (Pendiente/Pagado) + `FechaPago`, migración `AddEstadoPagoInscripcion`. Se puede inscribir sin caja abierta (queda pendiente de cobro). En `/inscripcion` cada inscripción muestra su estado por contingente y las pendientes tienen botón **Cobrar** (diálogo con monto y forma de pago; registra movimiento de caja y recibo).
- **Excepciones parametrizadas + dashboard**: catálogo `TiposExcepcion` (ABM en Configuración, categoría Cobro/Edad) vinculado a `ExcepcionPrecio` y a `Inscripcion`; campo de discapacidad en la ficha; página `/dashboard` con estadísticas generales y por contingente (niños, socios/particulares, género, discapacidad, recaudado/pendiente/exonerado, excepciones por tipo, formas de pago, barrios, ficha médica y transporte).
- **Recibo 80 mm**: los inscriptos se guardan separados por `" | "` (antes `", "`, que partía "Apellido, Nombre" en dos renglones y parecía que había 4 inscriptos). El recibo muestra "Inscriptos (N):" y un niño por línea.

### 2026-12-14
- Publicación en IIS y certificados; scripts de publicación y migraciones.
- Rediseño del comprobante público: búsqueda, selección y subida de archivo por formulario nativo; cámara/PDF, vista previa y pantalla final.
- Formato de montos con separador de miles con espacio.

### 2026-12-15
- Inscripción pública de particulares (`/inscripcion-colonia/particular`): reutilización de `Particular` y `Nino` por DNI, hijos de ex socios, precio particular y ficha particular.
- Endurecimiento de la validación de edad de particulares (4 a 12 años) con mensaje y bloqueo del checkbox.

### 2026-12-16
- Excepciones de edad internas con autorización Admin (3 años que cumple 4 dentro del contingente; 13 años en grupo de 12) y solapa de autorizaciones.
- Indicadores Socio/Particular para niño y padre/tutor; socio activo puede inscribir particulares como tutor.
- Menú **Habilitar particulares**; recibo y cierre térmicos de 72 mm útiles con logo +30 %, letras mayores y sombreado visible.
- Importes sin corte de línea y tablas sin scroll horizontal desde 1024 px; reimpresión del recibo PDF desde Historial de cajas.
- Formulario particular mobile-first: menos campos visibles, teléfono único + alternativo, ficha del niño con un contacto, un solo par Anterior/Siguiente, modal de faltantes con icono y regreso a la sección, aviso de firma vacía y eliminación de la leyenda grande.

### 2026-12-17
- Encabezado de inscripción particular compacto y claro (Tutor socio activo / Niño particular; Cambiar DNI; tarjeta reducida).
- Identificación en el padrón de niños para probar autorización de edad: DNI 59641722 (1º contingente) y 59639996 (2º contingente).
- Preparación del handoff (`INICIO_SESION.md`), actualización de contexto/publicación y incorporación de `DSHActions.md` como próximo objetivo.
- Flujo público mixto socio/particular implementado: `InscripcionParticular.razor` concentra las rutas `/inscripcion-colonia/formulario` y `/inscripcion-colonia/particular`; se eliminó `InscripcionColonia.razor`. Hijos socios y niños particulares conviven en una solicitud con precio y condición individuales; se agregó relación con el titular, explicación del domicilio de transporte, resumen por niño y validaciones de precio/particulares cerrados. Probado con hijo socio + nieto particular en 390 px y con particular; datos temporales eliminados.

## Cómo retomar

Leer **`INICIO_SESION.md`** y luego **`CONTEXTO.md`** (estado completo, gotchas, datos de prueba y cómo ejecutar).
