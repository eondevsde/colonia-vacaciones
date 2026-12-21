# CONTEXTO — Sistema Colonia de Vacaciones 2027 (Sindicato Empleados de Comercio)

> **DOCUMENTO HISTÓRICO.** Última actualización: 2026-12-17. No usar como estado actual.
> Estado vigente: `AGENTS.md`, `DSHActions.md` y `ContextoProyecto.md`.

> Archivo para retomar el trabajo en una **nueva sesión de chat** sin perder contexto.
> **Punto de entrada recomendado:** `INICIO_SESION.md`.
> Última actualización: **2026-12-17** (flujo público unificado socio/particular + mejoras mobile).
> Repo: `C:\Proyectos\Colonia de Vacaciones` — Git local + remoto `git@github.com:eondevsde/colonia-vacaciones.git` (rama `rediseno`; último commit de código `01d7058`).

---

## 1. Qué es

Sistema de gestión de la **Colonia de Vacaciones** del Sindicato Empleados de Comercio de Santiago del Estero:

- Inscripción de **socios** (con datos del sindicato) y de **particulares / no socios** (carga manual).
- Ficha médica por niño, firma digital, **PDF de ficha** (A4).
- **Caja diaria por usuario**: apertura, cobros con **recibo**, cierre/rendición (PDFs de **72 mm de ancho útil** para térmica de 80 mm).
- **Listado por barrio** y **hoja de ruta** por barrio con distancias reales (OSRM).
- ABMs: particulares, enfermedades, barrios, grupos de edad, minibuses, personal, usuarios, contingencias, excepciones de precio.
- Login por **usuario** (no email) con Identity.

---

## 2. Stack

| Componente | Versión / nota |
|---|---|
| .NET | 8 (Blazor Web App, Interactive Server) |
| MudBlazor | 9.14.0 |
| EF Core | 8.0.31 (SQL Server) |
| Identity | ASP.NET Core Identity |
| PDF | QuestPDF 2025.7.3 (licencia Community fijada en código) |
| Imágenes | SixLabors.ImageSharp 3.2.0 (warning de licencia en Release, no bloquea Debug) |
| Mapas | Leaflet 1.9.4 + OpenStreetMap |
| Geocoding | Nominatim (free, con `viewbox`/`bounded`) |
| Ruteo | OSRM público (`router.project-osrm.org`, free) |

---

## 3. Cómo ejecutar

Siempre en **Development** y **desde el código fuente** (desde Production no cargan bien los assets de MudBlazor):

```powershell
cd "C:\Proyectos\Colonia de Vacaciones\src\ColoniaVacaciones.Web"
$env:ASPNETCORE_ENVIRONMENT='Development'
dotnet run --no-launch-profile --urls "http://0.0.0.0:5032"
```

- Local: `http://localhost:5032`
- LAN: `http://192.168.1.112:5032` (falta regla de firewall TCP 5032, requiere admin)
- Guía de publicación IIS: `PUBLICACION.md`

**Build:** `dotnet build -c Debug` en `src\ColoniaVacaciones.Web`.

---

## 4. Base de datos (SQL Server `DIEGOHP`)

- `ColoniaVacaciones` — base de la app (Identity + dominio). Migraciones EF en `Data\Migrations`.
- `Sindicato` — base legacy **solo lectura** (`SindicatoDbContext`, NoTracking, SaveChanges lanza excepción). Tablas `MAESOC`, `MAEFLI`, `soccen`.
- Conexión Windows auth `DIEGOHP\drop1` (sysadmin) — `sqlcmd -S diegohp -E -C`.
- `Barrios.Id` es **IDENTITY** (insertar sin Id).

### Producción (2026-12-14)

- **Estado al 2026-12-17:** la versión publicada sigue siendo la del 2026-12-14. Los cambios de la rama `rediseno` (migraciones 25–28 y cambios de UI) **no están publicados**.
- SQL: `192.168.1.240,1430`, usuario `sqladmin`, bases `ColoniaVacaciones` y `Sindicato`.
- IIS: sitio **30 "colonia"** (nombre de sitio `colonia`), ruta `C:\inetpub\colonia`,
  binding **https 443** `colonia.secsantiago.com.ar`.
- URL pública: **https://colonia.secsantiago.com.ar** (el DNS que resuelve es
  `.com.ar`; el `.com` sin `.ar` no existe).
- El servidor tiene **.NET 10** → se publica con el ZIP **autocontenido**
  (`publish-colonia-autocontenido.zip`, trae el runtime .NET 8).
- Certificado Let's Encrypt emitido con **win-acme 2.2.9.1701** (renovación
  automática, tarea programada). Ver `scripts/CERTIFICADOS-win-acme.md`.
- La base de producción se creó con `scripts/db-migraciones.sql` (crea la base
  si no existe + migraciones, idempotente) y el evento con
  `scripts/evento-2027.sql`.
- **Evento 2027 en producción** (creado 14/12): 1º contingente 04–15/01/2027
  (cupo 50) y 2º 18–29/01/2027 (cupo 100), $100.000 socio / $200.000 particular.
  Seed de arranque: roles (`Admin`, `Cargador`), usuarios `admin`/`cargador`,
  enfermedades, tipos de excepción, 4 grupos de edad y 731 barrios.
- El proyecto en desarrollo sigue apuntando a `DIEGOHP`; **el publish** deja
  `appsettings.json` y `appsettings.Production.json` con la conexión de
  producción (lo hace `scripts/publicar.ps1`).

---

## 5. Usuarios / credenciales

| Usuario | Contraseña | Rol |
|---|---|---|
| `admin` | `Colonia2027!` | Admin (todo) |
| `cargador` | `Cargador2027!` | Cargador (inscripción, particulares, caja, catálogos básicos) |

Política de contraseña: 8–15 caracteres, mayúscula, minúscula, dígito y especial.

---

## 6. Estructura de archivos clave

```
src/ColoniaVacaciones.Web/
  Program.cs                         # DI, Identity, seed, endpoints de fotos
  Data/ApplicationDbContext.cs       # DbSets + Fluent config
  Data/Sindicato/                    # Contexto legacy read-only (MaeSoc, MaeFli)
  Domain/                            # Entidades (Evento, Contingente, Nino, Inscripcion, Particular, Barrio, Caja, MovimientoCaja, ...)
  Services/
    SindicatoService.cs              # búsqueda de socios/hijos
    FotoService.cs                   # fotos titular/beneficiario (cache 12h)
    FichaPdfService.cs               # ficha A4
    ReciboPdfService.cs              # recibo térmico 72 mm de ancho útil
    CierreCajaPdfService.cs          # cierre de caja térmico 72 mm de ancho útil
    ListadoBarrioPdfService.cs       # listado por barrio A4
    HojaRutaPdfService.cs            # hoja de ruta A4 (paradas ordenadas)
    MapaImagenService.cs             # mapa OSM centrado en el punto (3x3 tiles + crop)
    RutaService.cs                   # distancias reales vía OSRM
    CajaService.cs                   # apertura/cierre/movimientos
    EdadHelper.cs
  Components/Pages/
    InscripcionParticular.razor      # flujo público único socios y particulares (rutas /formulario y /particular)
    Dialogs/InscripcionParticularDialog.razor  # diálogo viejo de particular (sin uso)
    CajaPage.razor                   # caja (/caja)
    ListadoBarrio.razor              # listado + hoja de ruta (/listado-barrio)
    Catalogos/*.razor                # ABMs
    Usuarios.razor, Configuracion.razor, Transporte.razor, Reportes.razor
  wwwroot/app.css                    # tema vibrante + animación .transfer-arrow
  wwwroot/js/mapa.js                 # Leaflet + Nominatim + pegar coords de Google
  wwwroot/js/firma.js
skills/                              # reglas reutilizables (UI, tema, limpieza barrios)
INICIO_SESION.md                     # punto de entrada para una sesión nueva
DSHActions.md                        # cola de tareas del próximo objetivo
InstruccionesGPT.md                  # rol y reglas de coordinación
Plan_Sistema_Colonia_Vacaciones.md   # plan original
PUBLICACION.md                       # guía de publicación IIS
```

---

## 7. Módulos / funcionalidades — ESTADO

### ✅ Terminado
- [x] Login por usuario + roles (Admin/Cargador) + página **Usuarios**.
- [x] **Configuración del evento** (año 2027, acepta no socios, contingentes, precio, cupos, excepciones).
- [x] **Inscripción SOCIO**: búsqueda por DNI del titular o del hijo, tarjeta del titular, árbol de hijos en edad (4–12).
- [x] Stepper de **5 pasos**: Socio → **Contingentes** → Niños → Médica → Confirmar.
- [x] Una inscripción por niño por contingente (multi-contingente permitido).
- [x] **Inscripción PARTICULAR / no socio** (pantalla pública `/inscripcion-colonia/particular`, integrada al flujo único): reutiliza `Particular` y `Nino` por DNI, toma datos de ex socios/pasivos e hijos cargados (aunque estén inactivos), permite agregar hijos, usa la misma ficha, renueva la firma, muestra el **precio particular** y guarda los datos para próximas contingencias. El diálogo viejo `InscripcionParticularDialog` queda sin uso.
- [x] **Fotos** (titular y niño) en particulares, recortadas 320×320.
- [x] **Talla de remera** (socios y particulares) + se muestra en el PDF.
- [x] **Domicilio**: calle/nro/manzana/lote/piso/dpto/edificio/referencia/barrio/localidad.
- [x] **Verificación de domicilio** con mapa: geocoding (Nominatim + viewbox por localidad), **pegar link/coordenadas de Google Maps** y **"Usar mi ubicación"** (GPS del celular vía `js/geo.js`; requiere HTTPS o localhost).
- [x] **Crear barrio nuevo** desde el autocompletar ("+").
- [x] **Ficha médica obligatoria**: grupo sanguíneo, obra social, talla, ¿sabe nadar? (select Sí/No sin default), alergias, medicación, observaciones.
- [x] **Teléfonos de contacto**: en el flujo socio se piden ambos; en el flujo público particular el tutor carga un contacto y puede agregar un alternativo opcional, y la ficha del niño acepta un solo contacto.
- [x] **Firma digital** obligatoria.
- [x] **Copiar entre hermanos**: botón junto al nombre del 2º+ niño (solo si la ficha del anterior está completa). Modal con **fotos + flecha animada**; copia **siempre teléfonos** y **pregunta** si copiar domicilio+verificación (caso distinta madre/domicilio).
- [x] **PDF ficha A4** profesional: encabezado con logo, datos titular/niño, domicilio+barrio+localidad, "Verificado por Google: lat,lng" como **link**, **mapa** (centrado), teléfonos con ícono WhatsApp, ficha médica, contingente/costo, firma. **1 página**. Si el titular o el niño **no tienen foto**, el PDF muestra una **silueta gris** en su lugar (antes quedaba un hueco).
- [x] **Caja por usuario** (`/caja`): apertura con monto inicial, movimientos, cierre + **rendición PDF**.
- [x] **Recibo PDF térmico** (72 mm de ancho útil para papel de 80 mm) con margen lateral mínimo (0,5 mm), logo SEC ampliado, letras más grandes, N° recibo, contingentes, inscriptos (**uno por línea**, separados por `" | "`), **titular con DNI y "Socio N°"**, separadores después del bloque del titular y de los inscriptos, total y forma de pago.
- [x] **Cierre de caja PDF térmico** (72 mm de ancho útil para papel de 80 mm) con márgenes laterales mínimos, letras más grandes y logo SEC ampliado; alto calculado para mantener el cierre en una sola página.
- [x] Integración cobro: al confirmar inscripción con costo > 0 exige **caja abierta** y registra movimiento+recibo.
- [x] **Listado por barrio** + **hoja de ruta** por barrio (vecino más cercano + **distancias reales OSRM**).
- [x] ABMs: particulares, enfermedades, barrios, grupos de edad, minibuses, personal.
- [x] Limpieza de barrios (722 → 468; `1° JUNTA` conservado; re-agregados NTRA SEÑORA DE LOURDES y 750 VIVIENDAS SIGLO XXI).
- [x] **Precio para particulares / no socios por contingente**: el flujo público particular exige `PrecioParticular` y no usa el precio de socio si falta; en el resto del sistema se mantiene el fallback.
- [x] **Forma de pago** (Efectivo / Transferencia) al cobrar una inscripción; se guarda en el movimiento de caja, se muestra en el listado y se imprime en el recibo y en el cierre (con desglose por forma de pago).
- [x] **Control de duplicados**: marca el estado por contingente ("1º contingente · Pagada" / "· Pendiente de pago") en el árbol del socio, **bloquea el checkbox y el paso "Siguiente"** si el niño ya está en todos los contingentes elegidos, y no se cobra lo omitido. En particulares avisa y no deja confirmar.
- [x] **Estado de pago por inscripción** (`EstadoPago` Pendiente/Pagado + `FechaPago`): se puede inscribir sin cobrar; en `/inscripcion` se ve el estado por contingente y hay botón **Cobrar** para las pendientes.
- [x] **Excepción de precio por inscripción** (`EsExcepcion` + `MotivoExcepcion`): distingue un importe $0 o rebajado legítimo (beca, sin costo, descuento, precio especial) de una inscripción sin precio.
- [x] **Catálogo de tipos de excepción** (`TiposExcepcion`, categoría Cobro/Edad) con ABM en Configuración y selector en las excepciones; se copia el tipo a la inscripción para poder agrupar estadísticas.
- [x] **Capacidad diferente / discapacidad** en la ficha del niño (`TieneDiscapacidad`, `DiscapacidadDetalle`, `CertificadoDiscapacidad`), en ambos flujos de inscripción.
- [x] **Dashboard** (`/dashboard`): KPIs de la temporada y por contingente — niños, socios/particulares, género, discapacidad, recaudado/pendiente/exonerado, excepciones por tipo, cobros por forma de pago, barrios, **edad y grupo etario**, **obra social**, **grupo sanguíneo**, **evolución diaria de recaudación**, ficha médica y transporte (minibuses/choferes/ayudantes). **Exportable a PDF A4** (`DashboardPdfService`).
- [x] **Recaudación unificada**: `MovimientoCaja` guarda `EventoId` y `ContingenteId`; el dashboard toma **Cobrado** de la caja real y calcula **Pendiente = Total esperado − Cobrado** (el esperado usa `PrecioFinal` o el precio de lista).
- [x] **Portada pública de inscripción**: `/inscripcion-colonia` muestra el flyer 2027 (`wwwroot/images/colonia-2027.webp`) y un botón **INSCRIBIRSE** que "late" (animación `latido`), que lleva al formulario en `/inscripcion-colonia/formulario`.
- [x] **Inscripción pública (socio)**: `/inscripcion-colonia/formulario` es **anónima**; sin login muestra solo el título "Inscripción Colonia de Vacaciones 2027" y el formulario (sin hero, sin tarjetas de contingentes, sin menú ni botones de administración). Al confirmar muestra "Inscripción registrada - falta el pago en la sede (Entre Ríos 235)". CSS mobile-first.
- [x] **Cobros pendientes** (`/inscripcion` → solapa): recepción ve todas las inscripciones impagas (niño, DNI, titular, contingente, monto) y cobra con su caja; emite recibo.
- [x] **Comprobante de transferencia**: el socio puede adjuntarlo al terminar la inscripción **o después** desde `/inscripcion-colonia/comprobante` (busca por DNI, lista las inscripciones pendientes y sube un PDF/imagen de hasta 8 MB que cubre las seleccionadas). Se guarda en `ComprobantesPago` y el cajero lo ve con **"Ver comprobante"** en "Cobros pendientes" (`/api/comprobantes/{id}`, con autorización).
- [x] **Excepciones de edad (solo Admin/Cargador)** en `/inscripcion`: la edad se mide al inicio del contingente. Se puede autorizar a un niño de 3 años que cumple 4 dentro del período del contingente (se asigna al grupo de 4) y a uno de 13 años (grupo de 12). El Cargador solicita y cualquier Admin autoriza; hay pestaña **Autorizaciones de edad** con estado y auditoría. Los formularios públicos no muestran estas opciones.
- [x] **Condición Socio/Particular en la inscripción interna**: la búsqueda de socios, el listado, los cobros pendientes, la ficha del niño, el diálogo de inscripción y las autorizaciones de edad indican si el niño y el padre/tutor son **Socios o Particulares**. Se deriva de la inscripción: socio activo → Socio; particular o ex socio → Particular.
- [x] **Socio activo inscribe particulares como tutor**: un socio activo puede inscribir en la misma solicitud a sus hijos socios, a un nieto u otro particular, tanto desde el formulario público como desde la inscripción interna (botón "Inscribir un particular (nietos, otros)" en la búsqueda de socios). Los hijos socios quedan como **Socio** con precio socio y los nietos/particulares como **Particular** con precio particular. Se busca cada niño por DNI (se reutiliza el registro o los datos del sindicato) o se carga manualmente. La condición se muestra por niño.
- [x] **Habilitar/cerrar inscripción a particulares**: nuevo menú **Habilitar particulares** (solo Admin) con un interruptor que prende o apaga `Evento.AceptaParticulares` en el acto. Mientras está cerrada, la app pública no permite inscribir particulares ni agregar niños particulares (oculta las opciones y bloquea a los adultos no socios), y la inscripción interna no permite inscribir particulares. Los socios activos pueden seguir inscribiendo a sus hijos socios.
- [x] **Formulario público único mobile-first**: un solo flujo para socios y particulares (rutas `/inscripcion-colonia/formulario` y `/inscripcion-colonia/particular`). Titular con 6 campos visibles y el resto en **Más datos (opcional)**; un solo par Anterior/Siguiente; modal de faltantes con icono y botón **Volver a [sección]**; firma con aviso si se intenta firmar vacío; encabezado compacto con **Tutor: Socio activo/Particular** y **Cada niño: Socio o Particular**; buscador oculto tras consultar el DNI con **Cambiar DNI**. Cada niño tiene condición, domicilio de retiro, contactos, salud, firma, contingente y precio propios; el resumen muestra todo por niño y distingue subtotales socio y particular.
- [x] **Historial de cajas**: cada movimiento tiene ícono para descargar el recibo PDF (mismo `ReciboPdfService`, ahora con `GenerarDesdeMovimiento`).
- [x] **Importes y tablas**: `Formatos.Monto` usa espacios duros (no se parten en dos líneas); tablas compactas por debajo de 1200 px y autorizaciones apiladas por debajo de 1280 px, sin scroll horizontal desde 1024 px.
- [x] Migraciones aplicadas (28) — ver §9.

### ⏳ Pendiente / conocido
- [ ] **Regla de firewall** TCP 5032 para acceso desde la LAN (requiere admin).
- [ ] **Publicar la rama `rediseno` en producción**: la versión publicada es la del 2026-12-14. Incluye migraciones 25–28 y todos los cambios de UI posteriores.
- [x] **Flujo público mixto** implementado según `DSHActions.md`: un socio puede inscribir hijos socios, nietos y otros particulares en una misma solicitud, con condición individual.
- [ ] Typo pendiente en barrio `573 SAN FERNADO`.
- [ ] Ruta: la hoja de ruta usa nombre de minibús/chofer en `-` (no toma el minibús asignado por zona todavía).
- [ ] Las distancias OSRM son del servidor público demo (rate-limit); si falla, cae a distancia recta.

---

## 8. Reglas de negocio (IMPORTANTE)

1. **Una inscripción por niño por contingente** (puede haber varias, una por contingente).
2. **Socio activo**: criterio `soccen.estado == 1 && despedido != 1` + `MAESOC_NROAFIL` no vacío/"0". No usar `MAESOC_ESTADO`.
3. Si el titular **no es socio activo** (pasivo o no socio), el flujo público único lo trata como particular; el formulario detecta el DNI y no hace falta elegir previamente el tipo de inscripción. Si `AceptaParticulares` está cerrado, un adulto no socio no puede avanzar.
4. **Precio**: `Contingente.Precio` base (hijos socios); `Contingente.PrecioParticular` (niños particulares). Si falta el precio que corresponde a la condición de un niño seleccionado, no se puede avanzar/confirmar. `ExcepcionPrecio` (Socio/Particular, % hasta 100) → descuento por condición; el diálogo interno de particulares conserva además la opción **Sin costo** o **Precio especial** manual.
5. **Ficha completa** (para avanzar): calle + barrio + al menos un contacto + grupo sanguíneo + obra social + talla + firma. En la inscripción interna de socios se piden ambos teléfonos y se mantiene la verificación de domicilio.
6. **Cobro**: el cobro requiere caja abierta **si se cobra en el momento**; si no hay caja, la inscripción se registra igual y queda **pendiente de pago**. La forma de pago (Efectivo/Transferencia) se elige al cobrar.
7. **Duplicados**: un niño no se inscribe dos veces en el mismo contingente; si ya está, se avisa y no se cobra. El control es **por niño + contingente** (puede inscribirse a otro hermano otro día, o el mismo niño a otro contingente).
8. **Estados de pago**: `Inscripcion.EstadoPago` = Pendiente / Pagado (+ `FechaPago`). Se puede inscribir sin pagar; luego se cobra desde `Inscripción de niños` (`/inscripcion`) con el botón **Cobrar**.
9. **Edad en inscripción interna**: se evalúa al inicio del contingente. Los casos excepcionales son (a) 3 años al inicio que cumple 4 dentro del período del contingente y (b) 13 años al inicio en el grupo de 12. Solo Admin/Cargador; el Cargador solicita autorización y cualquier Admin puede autorizarla. Los formularios públicos no muestran estas opciones.
10. **Condición Socio/Particular**: se muestra la condición del niño y del padre/tutor. El niño surge de la inscripción (`EsSocio`); el tutor se marca como Socio si es socio activo (incluso cuando inscribe particulares como tutor) y Particular si es particular o ex socio. No se usa `Nino.Origen` para mostrarla. Un socio activo puede inscribir a un nieto/particular como tutor: el niño es Particular y el tutor Socio.
11. **Inscripción a particulares**: se controla con `Evento.AceptaParticulares` desde el menú **Habilitar particulares** (Admin). Si está cerrada no se inscriben particulares ni se agregan niños particulares desde la app pública o la interna; los socios activos pueden seguir inscribiendo a sus hijos socios.
12. **Flujo público único**: una solicitud puede incluir hijos socios del legajo del socio activo y niños particulares (nietos u otros) al mismo tiempo. Cada niño guarda su condición en `Inscripcion.EsSocio`, su precio (socio o particular), su domicilio de retiro, contactos, salud y firma. El domicilio no es un dato familiar común: se completa y conserva por niño. El flujo público no gestiona excepciones de edad; esas se tramitan en `/inscripcion` (solo Admin/Cargador).

---

## 9. Migraciones (en orden)

`InitialCreate`, `AddBarrioNino`, `AddGrupoEdad`, `AddFichaMedicaNino`, `AddPrecioContingente`, `AddDomicilioTelefonosNino`, `AddFichaMedicaSiNoNino`, `AddFirmaNino`, `AddBarrioIdNino`, `AddCoordenadasNino`, `AddLocalidadNino`, `AddCaja`, `AddFotoParticularTalla`, `AddPrecioParticularContingente`, `AddFormaPagoMovimiento`, `AddEstadoPagoInscripcion`, `AddExcepcionInscripcion`, `AddTiposExcepcionYDiscapacidad`, `AddEventoContingenteMovimiento`, `AddDniNroSocioMovimiento`, `AddComprobantePago`, `MedicacionHorarioDosis`, `UsaAnteojos`, `MovimientoComprobantePago`, `AddParticularCuilNroSocioAnterior`, `AddAutorizacionEdad`, `AddAutorizacionEdadEsSocio`, `AddTutorSocioParticular`.

---

## 10. Datos de prueba

### Autorización de edad para probar (2027)

- **1º contingente (04/01/2027–15/01/2027):**
  - Niño: **OLIVERA SALOMON, GABRIEL DE MARIA** — DNI **59641722** — nacido **05/01/2023**.
  - Padre/tutor: SALOMON, CAROLINA SOLEDAD — DNI **30627226** — socio activo N° **17274**.
  - Tiene 3 años al inicio y cumple 4 el 05/01/2027.
- **2º contingente (18/01/2027–29/01/2027):**
  - Niña: CARRILLO, NICOL AITANA — DNI **59639996** — nacida **19/01/2023**.
  - Padre: CARRILLO, JOSE ANGEL — DNI **31305131** — socio activo N° **13833**.

Ambos existen en el padrón legacy, no tienen registro en `Ninos` ni inscripción/autorización 2027. La prueba se hace en `/inscripcion` → **Socios (DNI del niño)** → DNI del niño → **Inscribir** → contingente. El Admin ve **Requiere autorización** y puede autorizar en el diálogo; una solicitud pendiente del Cargador aparece en la solapa **Autorizaciones de edad**.

### Otros datos

- Socios activos: `70836100`, `71137186`
- Socio pasivo: `70393843`
- No socio: `27881716`
- Caso screenshot: `55702558`
- Hijos en edad: `59335968`, `59526564`
- Titular: `30712076` (PAZ CHAMUT, VICTOR MANUEL) — hijo `59524999` (PAZ SOSA, JULIETA)

---

## 11. Gotchas / convenciones

- **Siempre Development** desde source (si no, MudBlazor no carga JS/CSS).
- `MudPopoverProvider`, `MudDialogProvider`, `MudSnackbarProvider` en `MainLayout`.
- SignalR `MaximumReceiveMessageSize` = 4 MB (firma en base64).
- Nombre **`Caja`** colisiona con la página → la página es `CajaPage.razor` (ruta `/caja`).
- `t.Hyperlink(text, url)` en QuestPDF (¡texto primero!).
- `MudSelect` multi-select bindea `IReadOnlyCollection<int>`.
- **MudBlazor 9 no tiene `MudAvatar.Image`**: para mostrar foto usar `<img class="avatar-foto">` dentro del `MudAvatar` (el analyzer lo marca como `MUD0002` si se usa).
- Geocoding: **no** poner el barrio en la consulta de la calle; usar calle+localidad y `viewbox` por localidad (Santiago/La Banda/Añatuya).
- Fotos: `/api/fotos/titular/{cuil}`, `/api/fotos/beneficiario/{codFamiliar}`.
- PDFs: QuestPDF con `QuestPDF.Settings.License = LicenseType.Community` en cada servicio.
- Los cambios de CSS (`app.css`) requieren **Ctrl+F5**.
- **QuestPDF usa puntos**, no milímetros, en `Margin`, `Width`, `FontSize`, etc. La página térmica mide **72 mm de ancho útil** aunque el papel sea de 80 mm; no volver a poner 80 mm de página.
- `Formatos.Monto` reemplaza los espacios por NBSP solo para mostrar; `Formatos.Cultura` mantiene los separadores normales para no afectar inputs/parseos.
- En `InscripcionParticular.razor` (flujo público único), después de consultar un DNI el buscador queda oculto; el botón **Cambiar DNI** vuelve a mostrarlo. El tutor se muestra como **Tutor: Socio activo/Particular** y la condición de cada niño como **Niño: Socio/Particular**; no volver a poner el cartel largo ni separar el flujo de socios del de particulares.
- El formulario público único **no** tramita excepciones de edad; esas se prueban y autorizan en `/inscripcion`. Los hijos del legajo de un socio activo aparecen automáticamente como socios; si se busca un nieto u otro particular por DNI o se agrega manualmente, queda como particular.
- Al modificar `wwwroot/js/firma.js`, subir el `?v=` en `Components/App.razor` para evitar caché. La firma vacía se detecta con `firma.estaVacia`.
- `AvisoDialog` acepta `Icono` y `TextoBoton`; el modal de faltantes de la ficha usa el icono de la sección y el botón **Volver a [sección]**.

---

## 12. Bitácora de la sesión (resumen de cambios)

1. Login por usuario, roles, página Usuarios.
2. Inscripción socio con búsqueda por DNI (titular o hijo) + tarjeta + árbol de hijos.
3. Stepper y diseño "verano" (hero, cards, colores).
4. Ficha del niño: domicilio detallado, teléfonos, ficha médica, firma digital.
5. PDF ficha A4 (1 página) con logo, fotos, mapa, firma.
6. Reporte por barrio + PDF.
7. Ficha PDF: domicilio más grande, coords como link, mapa centrado y más grande, barrio+localidad.
8. Rediseño profesional (encabezado limpio, tabla gris, sin barras de color).
9. Localidad (Santiago/La Banda/Añatuya/Otra) + viewbox para geocoding.
10. Caja por usuario + recibos 80 mm + cierre 80 mm.
11. Inscripción de particulares (formulario completo) + fotos + talla + verificación domicilio.
12. Talla también en socios y en PDF.
13. Paso 2 = Contingentes (5 pasos).
14. Copiar domicilio/teléfonos entre hermanos con modal (fotos + flecha animada).
15. Validaciones obligatorias (médica, teléfonos, domicilio verificado, sabe nadar).
16. Listado por barrio + hoja de ruta con distancias reales (OSRM).
17. Opciones de precio para particulares (base / sin costo / especial).
18. Precio de no socios por contingente (`PrecioParticular`, fallback al precio de socio).
19. Forma de pago (efectivo/transferencia) en el cobro, con desglose en el cierre de caja.
20. Control de inscriptos duplicados (aviso + no se cobra lo omitido).
21. Socio pasivo / no socio: se bloquea el avance y se informa que la inscripción particular se hace en la sede (Entre Ríos 235).
22. Inscripción pública anónima (`/inscripcion-colonia`), formulario en 5 pasos con ficha médica, firma, medicación/horario/dosis, usa anteojos, talle.
23. Comprobante público por POST multipart (`/api/comprobantes/subir-form`), límite 20 MB; comprobante vinculado al movimiento de caja.
24. Admin: listado de inscriptos con ficha, cobros pendientes, visor de comprobantes (foto/PDF), cobro con confirmación; historial de cajas con detalle y cierre PDF.
25. Ficha, recibo y cierre PDF con los datos nuevos; recibo con Nº de socio y contingentes.
26. Tema claro fijo, appbar con logo SEC, colores #0096C7 y #C2410C.
27. Montos: cultura `es-AR` modificada + `Formatos.Monto` → **separador de miles con espacio y sin decimales** (`$ 100 000`).
28. Publicación: scripts de despliegue, SQL, certificado win-acme, ZIP autocontenido y correcciones de producción.
29. Inscripción pública de particulares en `/inscripcion-colonia/particular`: redirección desde el formulario de socios para titulares no activos; búsqueda y reutilización de `Particular` y `Nino` por DNI; toma de hijos de ex socios (incluidos inactivos) y alta manual; misma ficha que socio; firma por inscripción; precio particular; persistencia para próximas contingencias.
30. Comprobante público para particulares: búsqueda por DNI en la tabla de particulares, carga por `SocioCuil` o `ParticularId` y validación del `particularId` en el POST; se guarda el DNI del titular.
31. Migración `AddParticularCuilNroSocioAnterior`, índices por DNI y `scripts/db-migraciones.sql` actualizado a 25 migraciones con `QUOTED_IDENTIFIER ON`, probado en una base temporal.
32. Excepciones de edad para inscripciones internas: edad al inicio del contingente, casos 3→4 dentro del período y 13→grupo 12, solicitud del Cargador, autorización de cualquier Admin, pestaña de autorizaciones, entidad `AutorizacionEdad`, vínculo con la inscripción y migración `AddAutorizacionEdad`.
33. Indicadores Socio/Particular para niño y padre/tutor en búsqueda, listado, cobros pendientes, ficha, diálogo de inscripción y autorizaciones de edad; condición derivada de la inscripción y guardada en las autorizaciones (`AddAutorizacionEdadEsSocio`).
34. Socio activo como tutor de particulares: acceso desde el formulario público particular y la inscripción interna, búsqueda de niños por DNI, alta manual, niños con precio particular y tutor Socio, condición mixta visualizada; `Particular.TutorEsSocio` y `AutorizacionEdad.EsSocioTitular` (`AddTutorSocioParticular`).
35. Menú Admin **Habilitar particulares** con interruptor para abrir/cerrar la inscripción a particulares (`Evento.AceptaParticulares`), aplicado en la app pública, el enlace de tutor socio y la inscripción interna, con validación al confirmar/persistir.
36. Recibo térmico: ancho útil 72 mm con margen lateral 0,5 mm, letras más grandes y logo SEC +30 %; verificado sin desborde lateral en el PDF de muestra.
37. Cierre de caja térmico: mismo ancho útil y márgenes que el recibo, logo +33 %, letras más grandes y cálculo de alto ajustado para evitar cortes/paginación.
38. Cierre de caja térmico: bandas de movimientos con un gris más intenso (`Grey.Lighten1`) para que se impriman y diferencien cada recibo.
39. Importes con espacios duros en `Formatos.Monto` (no se parten en dos líneas). Tablas con padding compacto por debajo de 1200 px y tabla de autorizaciones apilada por debajo de 1280 px; verificado sin scroll horizontal de 1008 a 1366 px.
40. Historial de cajas: cada movimiento tiene ícono **Ver recibo (PDF)**. El recibo se regenera desde los datos del movimiento con `ReciboPdfService.GenerarDesdeMovimiento` (mismo camino que la caja abierta).
41. Formulario particular simplificado para celular: titular con 6 campos visibles (apellido, nombre, DNI, teléfono, calle y barrio); el resto queda en **Más datos (opcional)**. Teléfono de contacto + alternativo, ficha del niño con un contacto y fallback de última ficha de colonia anterior cuando no hay legajo ni Particular.
42. Formularios públicos (particular y socio): un único par **Anterior / Siguiente** al pie; se quitaron los botones internos de cada sección de la ficha. Las secciones Domicilio, Teléfonos, Salud y Firma se navegan con las pestañas y así se indica en el encabezado del paso Ficha.
43. Modal **Faltan datos**: icono de la sección faltante y botón **Volver a [Domicilio/Teléfonos/Salud/Firma]**; al cerrarlo, la ficha se enfoca en el primer niño incompleto y en esa sección.
44. Diálogo de firma: si se intenta firmar sin trazo, muestra el aviso “Primero firmá dentro del recuadro.” y permanece abierto; al dibujar y firmar, guarda y cierra.
45. Formulario particular: se quitó el cartel informativo grande de la parte superior para ahorrar espacio en el celular; el aviso de tutor socio activo queda solo como mensaje contextual después de buscar el DNI.
46. Formulario particular: encabezado compacto; chips **Tutor: Socio activo** / **Niño: Particular**, enlace **Inscribir a mis hijos socios**, tarjeta del tutor reducida, buscador oculto tras consultar con **Cambiar DNI**, y título **Inscripción particular 2027**.
47. Preparación de handoff: `INICIO_SESION.md` como punto de entrada; `CONTEXTO.md`/`BITACORA.md` actualizados; se incorporan `InstruccionesGPT.md` y `DSHActions.md` con el próximo objetivo (flujo público mixto socio/particular), ejecutado luego en el punto 48.
48. Flujo público mixto socio/particular: `InscripcionParticular.razor` es el flujo único (rutas `/inscripcion-colonia/formulario` y `/inscripcion-colonia/particular`); se eliminó `InscripcionColonia.razor`. Hijos socios, nietos y otros particulares conviven en una solicitud con condición, domicilio de retiro, contactos, salud, firma, contingente y precio individuales; se agregaron relación con el titular, explicación del domicilio de transporte, resumen por niño con subtotales y validaciones de precio/particulares cerrados.

---

## 13. Cómo continuar en una nueva sesión

1. Leer **`INICIO_SESION.md`**; luego **`CONTEXTO.md`** (este archivo), **`BITACORA.md`**, **`InstruccionesGPT.md`** y **`DSHActions.md`**, en ese orden.
2. Verificar la rama (`rediseno`) y el estado con `git status` / `git log --oneline -5`.
3. Ejecutar la app con el comando de §3 y verificar que responde en `http://localhost:5032`.
4. Revisar la sección **⏳ Pendiente** (§7) y el resumen de `DSHActions.md`. Las tareas de `DSHActions.md` ya están ejecutadas.
5. Para tocar la ficha PDF: `Services/FichaPdfService.cs`.
6. Para el flujo de inscripción: `Components/Pages/InscripcionParticular.razor` (flujo público único socio/particular) y `Components/Pages/Inscripcion.razor` + `Dialogs/InscripcionDialog.razor` (inscripción interna con excepciones de edad).
7. Si se agrega una entidad/campo: crear migración con `dotnet ef migrations add <Nombre> --context ApplicationDbContext -o Data\Migrations` + `dotnet ef database update --context ApplicationDbContext`.
8. Si se va a publicar, leer `PUBLICACION.md` y no hacerlo sin autorización explícita.

---

## 14. Publicación / scripts (2026-12-14)

```
scripts/
  publicar.ps1                # publish Release + ZIP normal y autocontenido (-Autocontenido)
db-migraciones.sql          # crea ColoniaVacaciones si no existe + 28 migraciones (idempotente)
  evento-2027.sql             # crea Evento 2027 + 2 contingencias (idempotente)
  blanquear-inscripciones.sql # borra solo inscripciones/cajas/comprobantes/niños (@Confirmar=0)
  README-PUBLICACION.md       # guía IIS + SQL + certificado + blanqueo
  CERTIFICADOS-win-acme.md    # guía win-acme
  verificar-dotnet.ps1        # diagnóstico de .NET / Hosting Bundle / ANCM / IIS
```

- **Subir a producción**: `publish-colonia-autocontenido.zip` (servidor .NET 10).
- **Conexión de producción**: `192.168.1.240,1430` / `sqladmin` (SQL auth).
- **Al publicar**: `publicar.ps1 -Autocontenido` regenera ambos ZIP con las
  conexiones de producción, `web.config` con `ASPNETCORE_ENVIRONMENT=Production`
  y `ASPNETCORE_FORWARDEDHEADERS_ENABLED=true`, y `_scripts/`.
- **Ojo**: si se edita el proyecto en desarrollo, el `appsettings.json` de
  origen sigue siendo `DIEGOHP`; el publish lo pisa con producción.
- **Lección de producción**: la app mostraba "todos los hijos ya inscriptos"
  cuando en la base de producción **faltaba el evento/contingentes** (0
  contingencias = mensaje engañoso). Se creó el evento 2027 y se corrigió el
  mensaje a "No hay contingencias cargadas para este año".
- **Pendiente al 2026-12-17**: cambiar la contraseña de `admin` en producción y subir el próximo ZIP con la rama `rediseno` (migraciones 25–28, recibo/cierre térmicos de 72 mm, cambios de UI y flujo público unificado). No publicar sin autorización.
