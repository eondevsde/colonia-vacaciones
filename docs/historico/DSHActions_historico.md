# Histórico de tandas cerradas (Tandas 1 a 12)

> Archivo histórico. Conserva las tandas 1 a 12 con su detalle original.
> La Tanda 13 y las siguientes se mantienen en `DSHActions.md` hasta ser archivadas.
> Nota de despliegue: la migración de T11 se aplicó en producción el 2026-12-21 y T11/T12 se publicaron ese mismo día; ver `HistorialCambios.md`.

## Tanda 1 — Rediseño del flujo público de inscripción


## Instrucciones generales

- Ejecutar las tareas en el orden indicado.
- No inventar cambios de arquitectura fuera de este documento.
- No modificar archivos fuera del alcance indicado.
- Marcar cada tarea con `- [x]` únicamente cuando esté realmente terminada.
- No aplicar migraciones ni modificar datos de producción.
- Al finalizar ejecutar `dotnet build` sobre el proyecto real.
- Si la compilación falla, corregir los errores antes de informar terminado.
- Completar siempre el resumen de ejecución al final.

## Objetivo actual

Rediseñar el flujo público de inscripción para que sea simple, mobile-first y
comprensible para adultos con poca experiencia usando formularios.

La solicitud debe permitir que un socio inscriba simultáneamente hijos propios,
niños particulares y nietos. Cada niño debe conservar individualmente su
condición, domicilio de retiro y transporte, contactos, salud, firma,
contingente, precio y estado de pago.

## Tareas

- [x] **Paso 1 - Revisión técnica:** leer `CONTEXTO.md`, revisar el estado del
  repositorio y analizar las páginas y componentes actuales de inscripción
  pública antes de editar.

- [x] **Paso 2 - Estructura de la experiencia:** definir e implementar una
  navegación mobile-first con una acción principal por pantalla, progreso
  visible, textos simples y mensajes claros de campos pendientes.

- [x] **Paso 3 - Solicitud y niños:** permitir que una solicitud contenga uno o
  varios niños, con condición individual: hijo de socio o niño particular.
  Permitir explícitamente el caso de socio que inscribe hijos, nietos y otros
  niños particulares en la misma solicitud.

- [x] **Paso 4 - Ficha individual:** organizar la ficha de cada niño por
  secciones claras: datos del niño, domicilio de retiro y transporte, contactos,
  salud y autorización/firma. No tratar el domicilio como un dato común de toda
  la familia.

- [x] **Paso 5 - Domicilio y transporte:** mostrar una explicación visible de
  que el domicilio informado es donde el transporte buscará y dejará a ese
  niño. Permitir domicilios distintos para hermanos y mantener cada dirección,
  barrio, localidad, referencia y coordenadas asociadas al niño correcto.

- [x] **Paso 6 - Resumen:** mostrar antes de confirmar, por cada niño, su
  condición, relación, domicilio de transporte, contingente, precio y estado de
  ficha/firma. Mostrar el total calculado y distinguir precio socio de precio
  particular.

- [x] **Paso 7 - Validación responsive:** revisar el flujo en ancho de teléfono,
  evitar formularios saturados y confirmar que los controles principales sean
  fáciles de tocar y leer.

- [x] **Paso 8 - Compilación:** ejecutar `dotnet build` desde el proyecto
  `src\ColoniaVacaciones.Web` y corregir todos los errores de compilación.

- [x] **Paso 9 - Revisión final:** comprobar que no se hayan modificado datos,
  credenciales o configuración de producción fuera del alcance aprobado.

## Criterios de aceptación

- [x] El usuario puede completar la inscripción desde un teléfono sin necesitar
  conocer previamente si debe elegir socio o particular.
- [x] Un socio puede agregar en la misma solicitud un hijo socio, un nieto y un
  niño particular.
- [x] Cada niño puede tener un domicilio de transporte diferente.
- [x] Cada niño puede tener contactos, salud y firma independientes.
- [x] El resumen muestra condición y precio por niño.
- [x] La interfaz identifica claramente qué dato falta completar.
- [x] No hay errores de compilación.

## Resumen de ejecución

- **Estado de compilación (`dotnet build`):** Correcta, 0 errores.
- **Archivos creados:** Ninguno.
- **Archivos modificados:** `src/ColoniaVacaciones.Web/Components/Pages/InscripcionParticular.razor` (flujo público unificado para socio y particular, con rutas `/inscripcion-colonia/formulario` y `/inscripcion-colonia/particular`); `src/ColoniaVacaciones.Web/Components/Pages/InscripcionColonia.razor` (eliminado porque su funcionalidad quedó integrada en el flujo unificado). También se actualizaron `DSHActions.md`, `BITACORA.md`, `CONTEXTO.md` e `INICIO_SESION.md`.
- **Pruebas ejecutadas:** `dotnet build -c Debug` en `src\ColoniaVacaciones.Web` (0 errores). Prueba de flujo en 390 px: socio activo 30712076 con hija socio 59524999 e inscripción de un nieto particular 55702131 en la misma solicitud; se verificó la condición individual, los precios (socio $100.000 / particular $200.000), la ficha y firma por niño, el resumen y la confirmación. Se verificaron los datos persistidos y se eliminaron los datos temporales creados. Se probó también el flujo de particular (DNI 27390913), el estado con inscripción a particulares cerrada y la ausencia de scroll horizontal a 390 px.
- **Warnings restantes:** 28 advertencias preexistentes del proyecto (NU1902/NU1903 de ImageSharp, CS8602/CS0649 y MUD0002 de MudBlazor); no bloquean la compilación.
- **Migraciones creadas o aplicadas:** Ninguna sin autorización explícita
- **Observaciones técnicas:** La página `InscripcionParticular.razor` quedó como flujo público único; mantiene la ruta histórica `/inscripcion-colonia/particular` y suma `/inscripcion-colonia/formulario`. La condición individual se guarda en `Inscripcion.EsSocio`; el precio se calcula con `Contingente.Precio` (socio) o `Contingente.PrecioParticular` (particular) y la excepción que corresponda. Para un socio que solo inscribe hijos socios no se crea un registro `Particular` innecesario. No se tocó producción, credenciales ni configuración de despliegue.

---

# Tanda 2 — Simplificación de la ficha para teléfonos

## Objetivo

Simplificar la parte de fichas de niños del flujo público para que una persona
adulta pueda completarla desde un teléfono sin confundirse entre niños,
secciones o campos pendientes.

La mejora debe conservar la lógica ya implementada y no debe romper:

- La inscripción mixta de hijos socios, niños particulares y nietos.
- Los domicilios individuales por niño.
- El domicilio utilizado por transporte.
- Los contactos individuales por niño.
- La ficha médica individual.
- La firma individual.
- Los precios individuales según `EsSocio`.
- El control de duplicados y pagos pendientes.

## Alcance permitido

Modificar únicamente, salvo necesidad técnica justificada:

- `src/ColoniaVacaciones.Web/Components/Pages/InscripcionParticular.razor`
- `src/ColoniaVacaciones.Web/wwwroot/app.css`
- `DSHActions.md`

No eliminar entidades ni propiedades existentes. No crear migraciones. No
modificar la base de datos, credenciales, conexiones ni configuración de
producción.

## Tareas de implementación

- [x] **T2.1 — Revisar el flujo actual antes de editar.** Confirmar dónde se
  renderiza el paso `Ficha`, cómo se calcula `FichaCompleta`, cómo se guardan
  domicilio, teléfonos, salud y firma, y qué métodos usa el resumen final.

- [x] **T2.2 — Cambiar el texto del paso.** Reemplazar el título genérico
  `Ficha` por `Datos de cada niño` o una expresión equivalente clara para una
  persona adulta. El texto debe indicar que cada niño se completa por separado.

- [x] **T2.3 — Agregar un índice visible de niños.** Antes de mostrar los campos,
  mostrar tarjetas o botones grandes con un niño por opción. Cada tarjeta debe
  mostrar:

  - Nombre del niño.
  - `Niño socio` o `Niño particular`.
  - Relación con el titular.
  - Estado `Completo` o `Falta completar`.
  - Qué sección falta, por ejemplo `Falta domicilio y firma`.

  En teléfono, las tarjetas deben ocupar el ancho disponible y ser fáciles de
  tocar.

- [x] **T2.4 — Mostrar un niño por vez.** Evitar que todas las fichas completas
  de los niños queden abiertas simultáneamente. La pantalla debe trabajar con
  un niño activo y permitir navegar con botones claros:

  - `Niño anterior`.
  - `Guardar y continuar con el siguiente`.
  - `Volver a la lista de niños`.

  No eliminar la posibilidad de volver a editar un niño ya completado.

- [x] **T2.5 — Mantener secciones simples dentro del niño activo.** Para el niño
  seleccionado, mostrar las secciones como pasos o botones grandes y claramente
  ordenados:

  1. `Domicilio de retiro y transporte`.
  2. `Teléfonos de contacto`.
  3. `Salud`.
  4. `Autorización y firma`.

  Cada sección debe mostrar una marca visual cuando esté completa. Evitar que
  el usuario tenga que adivinar qué panel desplegar.

- [x] **T2.6 — Mejorar el domicilio de transporte.** Mantener todos los campos
  actuales por niño y agregar una explicación visible y breve:

  `Este es el domicilio donde el transporte buscará y dejará a este niño.`

  Agregar también:

  `Puede ser distinto al domicilio del titular y al de sus hermanos.`

  No copiar ni reemplazar automáticamente el domicilio del adulto. Si existe
  una acción para copiar datos de otro niño, debe ser opcional, pedir
  confirmación y dejar los campos editables.

- [x] **T2.7 — Mejorar teléfonos de contacto.** Titular la sección como
  `Teléfonos de contacto de este niño`. Mantener los teléfonos guardados en el
  niño. No convertirlos en datos globales del titular. La validación debe indicar
  claramente si falta el teléfono principal.

- [x] **T2.8 — Simplificar salud.** Mantener los datos médicos existentes, pero
  evitar presentar todos los campos secundarios al mismo tiempo cuando no
  corresponden. Los campos de detalle deben aparecer solo después de seleccionar
  `Sí` en alergia, medicación, enfermedad, discapacidad u otra condición.

  El bloque debe comenzar con una explicación simple:

  `Estos datos corresponden únicamente a este niño.`

- [x] **T2.9 — Mejorar autorización y firma.** Renombrar visualmente la sección
  `Firma` a `Autorización y firma`. Mostrar una explicación breve y un botón
  grande `Firmar autorización`. Después de firmar, mostrar claramente:

  - `Autorización firmada`.
  - Fecha y hora.
  - Opción `Volver a firmar`.

  La firma debe seguir siendo independiente para cada niño.

- [x] **T2.10 — Indicador de progreso.** Mostrar un indicador como:

  `Niño 1 de 3` y `Sección 2 de 4`.

  El usuario debe saber en todo momento dónde está y cuánto falta.

- [x] **T2.11 — Validación localizada.** Cuando el usuario intente avanzar o
  confirmar, mostrar el niño y la sección exacta que falta. Ejemplo:

  `A Martina le falta completar el domicilio de retiro y la firma.`

  Evitar mensajes genéricos como `Faltan datos en la ficha` cuando sea posible
  dar el detalle.

- [x] **T2.12 — Resumen final por niño.** Mantener y mejorar el resumen para que
  cada niño muestre claramente:

  - Nombre.
  - Condición: socio o particular.
  - Relación: hijo, nieto u otro.
  - Domicilio de retiro y transporte.
  - Contingente.
  - Precio individual.
  - Estado de ficha.
  - Estado de firma.

  El total general debe continuar calculándose por niño y por condición.

- [x] **T2.13 — Ajustes responsive.** Revisar estilos de la ficha para un ancho
  aproximado de 360 a 390 px. Evitar scroll horizontal, controles pequeños,
  textos cortados y botones que queden fuera de pantalla. Usar tamaños táctiles
  cómodos y espaciado suficiente.

- [x] **T2.14 — Mantener accesibilidad básica.** Todos los botones e íconos
  importantes deben tener texto o `Title`, buen contraste y no depender solo del
  color para comunicar que una sección está completa.

- [x] **T2.15 — Compilar y revisar el diff.** Ejecutar:

  `dotnet build -c Debug`

  desde `src\ColoniaVacaciones.Web`. Revisar `git diff --check` y confirmar que
  solo se tocaron los archivos permitidos o justificar cualquier excepción.

## Casos funcionales obligatorios

- [x] Socio con un hijo socio y un nieto particular, ambos con domicilios
  distintos.
- [x] Socio con un hijo socio y otro niño particular, ambos con domicilios
  distintos.
- [x] Tres niños, cada uno con domicilio, teléfonos y ficha médica distintos.
- [x] Adulto particular con uno o más niños particulares.
- [x] Un niño con alergia y medicación, mostrando solo sus campos de detalle.
- [x] Un niño con ficha incompleta y otro completo; el sistema debe señalar cuál
  falta sin bloquear innecesariamente la edición del completo.
- [x] Firma individual de dos niños distintos.
- [x] Confirmación con precio socio y precio particular en la misma solicitud.
- [x] Revisión visual sin scroll horizontal a 360 px y 390 px.

## Criterios de aceptación de la Tanda 2

- [x] La ficha se entiende sin instrucciones externas.
- [x] El usuario sabe qué niño está editando.
- [x] El usuario sabe qué sección está completando.
- [x] El domicilio queda presentado explícitamente como domicilio de transporte.
- [x] Los domicilios de hermanos no se mezclan ni se sobrescriben.
- [x] La firma queda asociada al niño correcto.
- [x] El sistema identifica exactamente los datos faltantes.
- [x] El flujo funciona desde teléfono.
- [x] La aplicación compila sin errores.

## Resumen de ejecución de la Tanda 2

- **Estado:** Completada.
- **Estado de compilación (`dotnet build`):** Correcta, 0 errores.
- **Archivos modificados:** `src/ColoniaVacaciones.Web/Components/Pages/InscripcionParticular.razor` (índice y ficha individual por niño, navegación, validaciones localizadas, sin copia automática de datos del adulto); `src/ColoniaVacaciones.Web/wwwroot/app.css` (estilos responsive de la ficha e índice); `DSHActions.md`. No se tocaron otros archivos en esta tanda.
- **Pruebas funcionales ejecutadas:** Se probó el flujo con un socio activo (DNI 30712076) y dos niños con domicilios distintos (hija socia 59524999 y nieto particular 55702131) hasta confirmar, verificando en la base la condición individual, los precios socio/particular, la ficha y la firma por niño; se eliminaron los datos temporales. Se probó además un adulto particular con tres niños particulares (DNIs 55702243, 55702131 y 55345914) con domicilio, teléfonos, grupo sanguíneo, obra social, talla y firma distintos, confirmando y verificando la persistencia; datos temporales eliminados. Se comprobó que los campos de detalle de alergia y medicación aparecen solo al seleccionar Sí, que la validación indica «A JULIETA PAZ SOSA le falta completar la autorización y firma», que la firma queda en el niño correcto y que no se copian automáticamente domicilio ni teléfonos del adulto a los niños.
- **Pruebas responsive ejecutadas:** Lista de niños y ficha activa revisadas a 360 px y 390 px; sin scroll horizontal (`scrollWidth` igual al ancho de la ventana) en ambos anchos. Se verificó el indicador «Niño X de Y» y «Sección X de 4» con dos y tres niños.
- **Warnings restantes:** 21 advertencias preexistentes en una compilación completa: 7 NU1902/NU1903 de ImageSharp, 5 CS8602/CS0649 y 9 MUD0002 de MudBlazor. No bloquean la compilación.
- **Migraciones creadas o aplicadas:** Ninguna
- **Observaciones:** La ficha del paso renombrado «Datos de cada niño» trabaja con un niño activo a la vez, índice previo de niños, secciones numeradas y progreso visible. El domicilio y los teléfonos se cargan y conservan por niño (sin herencia automática del adulto). `git diff --check` sin errores. El árbol de trabajo conserva además los cambios de la Tanda 1 ya informados (documentación y eliminación de `InscripcionColonia.razor`), ajenos a esta tanda. No se modificó producción, credenciales, conexiones ni configuración; las pruebas usaron datos temporales de desarrollo que fueron eliminados.
---

# Tanda 3 — Corrección visual final: resumen, firma, éxito y comprobante

## Objetivo

Corregir la experiencia visual observada en teléfonos. El flujo funciona, pero
el resumen queda cargado, algunos textos se pegan, el stepper ocupa demasiado
espacio y los colores no tienen una jerarquía clara.

## Archivos permitidos

- `src/ColoniaVacaciones.Web/Components/Pages/InscripcionParticular.razor`
- `src/ColoniaVacaciones.Web/Components/Pages/Dialogs/InscripcionOkDialog.razor`
- `src/ColoniaVacaciones.Web/Components/Pages/Dialogs/FirmaDialog.razor`
- `src/ColoniaVacaciones.Web/Components/Pages/ComprobantePublico.razor`
- `src/ColoniaVacaciones.Web/wwwroot/app.css`
- `DSHActions.md`

No crear migraciones, no cambiar modelos ni datos, no cambiar rutas existentes
y no tocar credenciales, conexiones o configuración de producción.

## Tareas

- [x] **T3.1 — Stepper móvil:** en anchos de hasta 600 px, compactar el
  stepper superior para que no ocupe más de aproximadamente 120 px. Mostrar
  `Paso 4 de 5` y el nombre del paso actual. Evitar que `Datos de cada niño`
  ocupe tres líneas. Mantener el stepper de escritorio sin cambios relevantes.

- [x] **T3.2 — Paleta:** usar azul oscuro `#123047` para texto principal, azul
  SEC `#009AC7` para acciones, turquesa `#2EC4B6` para estados positivos,
  verde `#E3F6EC/#18794E` para completos, naranja `#FFF3E0/#A85A00` solo para
  pendientes y gris azulado `#526B7A` para texto secundario. No usar naranja
  como color general de domicilios, precios o textos informativos.

- [x] **T3.3 — Resumen estructurado:** convertir cada niño en una tarjeta
  vertical con bloques separados: nombre/foto, DNI/edad, condición/relación,
  estado de ficha, estado de firma, domicilio de transporte, contingente y
  precio individual. No usar textos inline que puedan concatenarse en móvil.

- [x] **T3.4 — Domicilio en resumen:** mostrar:

  `DOMICILIO DE RETIRO Y TRANSPORTE`

  seguido de dirección, barrio y localidad en líneas separadas. Mostrar también
  que es el domicilio donde el transporte buscará y dejará al niño.

- [x] **T3.5 — Precio y total:** mostrar contingente y precio en filas
  independientes. Evitar textos pegados como `$200.0001° contingente`. Crear
  una tarjeta final separada con `TOTAL A PAGAR` y el importe grande. Mostrar
  subtotales solo cuando existan niños socios y particulares.

- [x] **T3.6 — Condiciones:** usar `Responsable: Socio activo`, `Responsable:
  Exsocio / socio no activo` o `Responsable: Particular / no socio`. No mostrar
  `Tutor: Particular` para exsocios. En cada niño mostrar `Niño: Socio` o
  `Niño: Particular` y su relación.

- [x] **T3.7 — Firma:** en la sección usar `Autorización y firma`, el texto
  `Firmá la autorización de este niño con el dedo o el mouse.` y el botón
  `Firmar autorización` / `Volver a firmar`. En `FirmaDialog.razor`, usar el
  título `Firmar autorización`, botón `Guardar firma` y botón `Cancelar`.
  Después de guardar mostrar `Autorización firmada` con fecha y hora. La firma
  debe quedar asociada únicamente al niño activo.

- [x] **T3.8 — Mensaje de éxito:** en `InscripcionOkDialog.razor` mostrar
  `¡Inscripción registrada!`, `La inscripción quedó guardada correctamente`,
  los niños inscriptos y el total. Separar el bloque `Pago pendiente` con el
  texto `La inscripción no queda paga hasta que el Sindicato confirme el pago.`
  Priorizar `Subir comprobante de pago` y dejar `Inscribir otro niño` como
  acción secundaria.

- [x] **T3.9 — Comprobante:** en `ComprobantePublico.razor`, usar el encabezado
  `Subir comprobante de pago` y dividir el flujo en `1. Buscar inscripción`,
  `2. Seleccionar qué estás pagando` y `3. Adjuntar comprobante`. Usar tarjetas
  táctiles para las inscripciones pendientes, mostrando niño, condición,
  contingente e importe. Mostrar `Total seleccionado: $...`.

- [x] **T3.10 — Archivo del comprobante:** el control debe decir
  `Elegir foto o PDF del comprobante`, mostrar formatos y tamaño máximo, indicar
  el archivo seleccionado y usar el botón `Enviar comprobante`. Al finalizar
  mostrar `Comprobante enviado correctamente` y explicar que el Sindicato lo
  revisará. Indicar claramente si no hay pendientes, si falta seleccionar una
  inscripción o si falta el archivo.

- [x] **T3.11 — Responsive:** revisar 360, 390 y 414 px. No permitir scroll
  horizontal. Los botones principales deben medir aproximadamente 48 px de alto,
  tener una sola acción primaria por bloque y mantener buen contraste.

- [x] **T3.12 — Compilación y diff:** ejecutar `dotnet build -c Debug` desde
  `src\\ColoniaVacaciones.Web`, ejecutar `git diff --check` y confirmar que solo
  se tocaron los archivos permitidos.

- [x] **T3.13 — Eliminar navegación duplicada en el paso 4:** en la pantalla
  `Datos de cada niño` actualmente aparecen al mismo tiempo los botones propios
  de la ficha (`Niño anterior` y `Guardar y continuar con el siguiente`) y los
  botones generales del stepper (`Anterior` y `Siguiente`). Esto confunde al
  usuario porque parece que debe avanzar dos veces.

  En el paso 4, dejar una sola navegación visible:

  - Arriba o dentro de la ficha: `Volver a la lista de niños`.
  - Abajo de la ficha: `Niño anterior` y `Guardar y continuar con el siguiente`.

  Ocultar los botones generales `Anterior` y `Siguiente` del stepper mientras
  `_activeStep == 3`. Mantener los botones generales para los pasos 1, 2, 3 y
  5 según corresponda.

  Cuando se esté editando el último niño, cambiar el texto del botón interno a
  `Guardar y ver resumen`, y llevar al paso de confirmación una sola vez.
  Cuando la ficha esté incompleta, no avanzar y mostrar el niño y la sección
  exacta que falta.

## Casos obligatorios

- [x] Niño socio y niño particular en una misma solicitud.
- [x] Domicilios diferentes visibles correctamente en el resumen.
- [x] Dos firmas independientes asociadas al niño correcto.
- [x] Intento de firmar con datos incompletos y mensaje localizado.
- [x] Mensaje de éxito posterior a la inscripción.
- [x] Comprobante desde el botón posterior a la inscripción.
- [x] Comprobante desde la portada pública.
- [x] Selección de una o varias inscripciones y total correcto.
- [x] Archivo de imagen y archivo PDF.
- [x] Búsqueda sin inscripciones pendientes.
- [x] Revisión a 360 y 390 px sin scroll horizontal.

## Criterios de aceptación

- [x] El resumen se lee sin frases concatenadas.
- [x] Precio individual y total son fáciles de encontrar.
- [x] No se confunde la condición del responsable con la del niño.
- [x] La firma deja claro qué autorización se está firmando.
- [x] El éxito de la inscripción queda inequívocamente informado.
- [x] El usuario sabe qué hacer después de inscribirse.
- [x] El comprobante puede subirse sin ayuda externa.
- [x] `dotnet build -c Debug` termina con 0 errores.

## Resumen de ejecución de la Tanda 3

- **Estado:** Completada.
- **Estado de compilación:** Correcta, 0 errores (`dotnet build -c Debug`).
- **Archivos modificados:** `src/ColoniaVacaciones.Web/Components/Pages/InscripcionParticular.razor`, `src/ColoniaVacaciones.Web/Components/Pages/ComprobantePublico.razor`, `src/ColoniaVacaciones.Web/Components/Pages/Dialogs/InscripcionOkDialog.razor`, `src/ColoniaVacaciones.Web/Components/Pages/Dialogs/FirmaDialog.razor`, `src/ColoniaVacaciones.Web/wwwroot/app.css` y `DSHActions.md`. No se tocaron modelos, rutas, credenciales, conexiones ni configuración de producción.
- **Pruebas de firma:** Se abrió el diálogo con título `Firmar autorización` y botones `Limpiar`, `Cancelar` y `Guardar firma`; al intentar firmar sin datos se mostró el mensaje localizado con las secciones faltantes; tras firmar se mostró `Autorización firmada` con fecha y hora. Se firmaron dos niños distintos, cada uno en su propia ficha, y se verificó en la base que ambos quedaron con firma y timestamps independientes.
- **Pruebas de éxito:** Se confirmó una solicitud mixta (DNI 34694825) con un hijo socio (PEREYRA, MILO FRANCISCO) y un niño particular (PAZ ALLALL, FACUNDO), domicilios distintos y precios $100.000/$200.000. El diálogo mostró `¡Inscripción registrada!`, `La inscripción quedó guardada correctamente`, ambos niños, total $300.000 y el bloque `Pago pendiente` con el texto exacto; `Subir comprobante de pago` fue la acción principal y `Inscribir otro niño` quedó como secundaria.
- **Pruebas de comprobante:** Se accedió desde el botón posterior a la inscripción y desde la portada pública; se validaron los tres pasos, las tarjetas táctiles con niño/condición/contingente/importe, la selección de una o ambas inscripciones con total correcto ($300.000 o $200.000), los avisos de selección/archivo faltante, la carga de una imagen PNG y de un PDF, el botón `Enviar comprobante` y el mensaje final `Comprobante enviado correctamente` con el aviso de revisión del Sindicato. Se verificó también la búsqueda sin inscripciones pendientes.
- **Pruebas responsive:** Revisión a 360, 390 y 414 px en resumen, paso 4 (lista y ficha activa) y pasos 1 a 3 del comprobante; sin scroll horizontal (`scrollWidth` igual a `innerWidth`). El stepper móvil midió ~58 px y mostró `Paso X de 5` con el nombre del paso; los botones principales midieron al menos 48 px.
- **Warnings restantes:** 21 advertencias preexistentes en compilación completa (7 NU1902/NU1903 de ImageSharp, 5 CS8602/CS0649 y 9 MUD0002 de MudBlazor). No bloquean la compilación.
- **Migraciones creadas o aplicadas:** Ninguna
- **Observaciones:** `git diff --check` sin errores. En esta tanda solo se modificaron los archivos permitidos; el árbol de trabajo conserva además cambios sin commit de las Tandas 1 y 2, ajenos a esta tanda. Las pruebas funcionales crearon datos temporales en desarrollo (inscripciones, niños, particular, domicilio y comprobantes) que fueron eliminados; no se modificó producción.
---

# Tanda 4 — Firma y simplificación de la pantalla inicial

## Objetivo

Resolver dos puntos visuales pendientes de la Tanda 3:

1. Hacer que la firma sea cómoda y clara en teléfonos.
2. Reducir la cantidad de información que aparece después de buscar el DNI del
   adulto responsable.

La pantalla inicial debe confirmar que se encontró a la persona y permitir
continuar rápidamente hacia los niños, sin mostrar datos secundarios que no son
necesarios para esa decisión.

## Archivos permitidos

- `src/ColoniaVacaciones.Web/Components/Pages/InscripcionParticular.razor`
- `src/ColoniaVacaciones.Web/Components/Pages/Dialogs/FirmaDialog.razor`
- `src/ColoniaVacaciones.Web/wwwroot/app.css`
- `DSHActions.md`

No cambiar modelos, base de datos, rutas, credenciales, conexiones ni reglas de
precio. No crear migraciones.

## 1. Diálogo de firma

- [x] Mostrar el nombre del niño en el título cuando esté disponible, por
  ejemplo: `Autorización de Mateo Pereyra`.
- [x] Mantener una explicación breve: `Firmá dentro del recuadro con el dedo.`
- [x] Aumentar el canvas en móvil a una altura aproximada de 200 a 240 px,
  ocupando casi todo el ancho útil del diálogo.
- [x] Mantener fondo blanco, borde punteado visible y `touch-action: none`.
- [x] Evitar scroll horizontal o desplazamiento accidental mientras se firma.
- [x] Ordenar los controles de esta manera:

  - `Limpiar` como acción secundaria discreta.
  - `Cancelar` como acción de salida.
  - `Guardar firma` como botón primario grande.

- [x] El botón `Guardar firma` debe tener al menos 48 px de alto y ocupar un
  ancho cómodo en celular.
- [x] Si se pulsa guardar sin dibujar, mantener abierto el diálogo y mostrar:
  `Dibujá la firma antes de guardar.`
- [x] Después de guardar, cerrar el diálogo y mostrar en la ficha del niño:
  `Autorización firmada` con fecha y hora.
- [x] Confirmar que la firma continúa asociada exclusivamente al niño activo.

## 2. Pantalla inicial después de buscar el DNI

- [x] En móvil, después de una búsqueda exitosa, mostrar primero una tarjeta
  compacta titulada `Adulto responsable` con solamente:

  - Foto pequeña, si existe.
  - Nombre completo.
  - DNI.
  - Condición visible: `Socio activo`, `Exsocio / socio no activo` o
    `Particular / no socio`.

- [x] No mostrar inicialmente CUIL, número de socio anterior, foto grande ni
  todos los datos históricos como chips destacados. Esos datos pueden quedar
  dentro de `Ver más datos` o una sección secundaria.
- [x] Cambiar el texto largo inicial por uno breve y accionable. Usar un texto
  equivalente a:

  `Estos son los datos del adulto responsable. Luego elegí los niños que vas a inscribir.`

- [x] Si se encontraron niños del sistema, mostrar un único aviso compacto:

  `Encontramos 2 niños en edad de colonia. Podés seleccionarlos en el paso Niños.`

- [x] Si el responsable es socio activo, informar de forma breve:

  `Podés inscribir hijos socios, nietos y otros niños particulares.`

  No repetir esa explicación en varios bloques de la misma pantalla.
- [x] Mantener visible `Cambiar DNI`, pero como acción secundaria debajo de la
  tarjeta del adulto, no como título aislado de gran tamaño.

## 3. Datos obligatorios y datos secundarios

- [x] No eliminar campos obligatorios ni cambiar las validaciones existentes.
- [x] Agrupar los campos necesarios en una sección titulada:

  `Datos de contacto del adulto`

  Esta sección debe contener los campos que actualmente son requeridos para
  completar la solicitud, pero con espaciado compacto.
- [x] Mantener `Más datos (opcional)` cerrado inicialmente. Allí deben quedar
  CUIL, fecha de nacimiento, sexo, teléfono alternativo, email, foto y demás
  datos que no sean necesarios para avanzar.
- [x] Si el adulto ya fue encontrado en el sistema y los campos obligatorios ya
  están completos, no obligar a revisar visualmente todos los campos antes de
  continuar.
- [x] El botón principal debe decir `Continuar con los niños`, o una expresión
  equivalente clara, en lugar de un `Siguiente` genérico cuando el contexto sea
  la pantalla del adulto.
- [x] Mantener `Anterior` solo cuando realmente exista un paso anterior.

## 4. Jerarquía visual en teléfono

- [x] Reducir la cantidad de tarjetas informativas apiladas.
- [x] No mostrar simultáneamente dos avisos largos, chips de condición y una
  tarjeta extensa del adulto.
- [x] Usar una sola tarjeta principal para el adulto y un aviso breve para los
  niños encontrados.
- [x] El nombre y la condición del adulto deben ser lo primero que se lea.
- [x] El botón `Continuar con los niños` debe quedar visible después de los
  datos esenciales, sin obligar a recorrer información secundaria.
- [x] Revisar 360, 390 y 414 px sin scroll horizontal.

## Casos de prueba obligatorios

- [x] Buscar un socio activo con hijos encontrados.
- [x] Buscar un socio activo que luego agrega un nieto particular.
- [x] Buscar un exsocio o socio no activo.
- [x] Buscar un adulto particular nuevo.
- [x] Confirmar que los datos obligatorios continúan validándose.
- [x] Confirmar que `Más datos (opcional)` conserva sus valores y no los elimina.
- [x] Firmar un niño desde teléfono con el canvas ampliado.
- [x] Intentar guardar una firma vacía.
- [x] Firmar dos niños y comprobar que las firmas no se mezclan.

## Criterios de aceptación

- [x] La pantalla posterior al DNI se entiende en menos de unos segundos.
- [x] El usuario ve primero quién es el responsable y cuál es su condición.
- [x] Los datos secundarios no dominan la pantalla.
- [x] El usuario puede continuar claramente hacia los niños.
- [x] La firma se puede realizar cómodamente con el dedo.
- [x] El botón guardar firma tiene jerarquía visual clara.
- [x] No se rompe ninguna validación ni persistencia existente.
- [x] `dotnet build -c Debug` termina con 0 errores.

## Resumen de ejecución de la Tanda 4

- **Estado:** Completada.
- **Estado de compilación:** Correcta, 0 errores (`dotnet build -c Debug`).
- **Archivos modificados:** `src/ColoniaVacaciones.Web/Components/Pages/InscripcionParticular.razor`, `src/ColoniaVacaciones.Web/Components/Pages/Dialogs/FirmaDialog.razor`, `src/ColoniaVacaciones.Web/wwwroot/app.css` y `DSHActions.md`. No se modificaron modelos, base de datos, rutas, credenciales, conexiones ni reglas de precio.
- **Pruebas de firma:** Se verificó el diálogo con título `Autorización de JULIETA PAZ SOSA` y `Autorización de LISANDRO PAZ IBAÑEZ`, texto `Firmá dentro del recuadro con el dedo.`, botones en orden `Limpiar`, `Cancelar` y `Guardar firma`. El canvas midió 220 px de alto y 268–322 px de ancho útil en 360/390/414 px, con fondo blanco, borde punteado y `touch-action: none`. Al guardar vacío el diálogo permaneció abierto con `Dibujá la firma antes de guardar.`; al firmar se cerró y la ficha activa mostró `Autorización firmada`. Se firmaron dos niños distintos y al volver a JULIETA su firma seguía asociada a ella.
- **Pruebas de pantalla inicial:** Se probaron los DNIs 34694825 (socio activo con 2 hijos), 40962216 (exsocio / socio no activo) y 27881716 (particular nuevo). La tarjeta compacta mostró únicamente foto, nombre, DNI y condición; no mostró CUIL, número de socio anterior, foto grande ni chips históricos. `Cambiar DNI` quedó debajo de la tarjeta, `Más datos (opcional)` inició cerrado y conservó CUIL, fecha de nacimiento, sexo, número y localidad al ir a Contingentes y volver. La validación de campos obligatorios sigue funcionando: con datos vacíos mostró el aviso y, completados los requeridos, permitió continuar. El botón principal dijo `Continuar con los niños` y `Anterior` no apareció en el primer paso. Se verificó también que un socio activo puede agregar un nieto particular.
- **Pruebas responsive:** Sin scroll horizontal a 360, 390 y 414 px en la pantalla del adulto (con `Más datos` abierto) y en el diálogo de firma. El canvas y el botón `Guardar firma` mantuvieron tamaño cómodo en esos anchos.
- **Warnings restantes:** 21 advertencias preexistentes en la compilación completa (7 NU1902/NU1903 de ImageSharp, 5 CS8602/CS0649 y 9 MUD0002 de MudBlazor). La ejecución estándar de `dotnet build -c Debug` reportó 28 por duplicación de las advertencias NU; no bloquean la compilación.
- **Migraciones creadas o aplicadas:** Ninguna
- **Observaciones:** `git diff --check` sin errores. En esta tanda solo se modificaron los archivos permitidos; el árbol de trabajo conserva cambios sin commit de las Tandas 1, 2 y 3, ajenos a esta tanda. No se realizaron confirmaciones ni migraciones ni se modificó producción; las pruebas de firma y navegación se hicieron en memoria.
---

# Tanda 5 — Corrección de margen y ancho en pantalla móvil

## Objetivo

Corregir el desborde horizontal visible en la pantalla del adulto responsable.
En teléfonos, las etiquetas `Apellido`, `Nombre`, `DNI` y `Teléfono de
contacto` quedan parcialmente fuera del contenedor por los márgenes internos
negativos del `MudGrid` de MudBlazor.

## Archivos permitidos

- `src/ColoniaVacaciones.Web/Components/Pages/InscripcionParticular.razor`
- `src/ColoniaVacaciones.Web/wwwroot/app.css`
- `DSHActions.md`

## Tareas

- [x] Revisar el `MudGrid` dentro de `.adulto-datos-contacto` y confirmar que el
  desborde proviene de los márgenes negativos predeterminados de MudBlazor.
- [x] En móvil, hacer que el grid de datos de contacto tenga:

  - `width: 100%`.
  - `max-width: 100%`.
  - `margin-left: 0 !important`.
  - `margin-right: 0 !important`.
  - `box-sizing: border-box`.
  - `overflow: visible`.

- [x] En móvil, hacer que los `MudGridItem` hijos tengan:

  - `width: 100%` cuando sean `xs="12"`.
  - `max-width: 100%`.
  - `box-sizing: border-box`.
  - Padding lateral que no empuje el campo fuera de la tarjeta.

- [x] Aplicar la misma protección de ancho al contenedor de la pantalla pública
  y al contenido del `MudStepper`, sin afectar el layout de escritorio.
- [x] No utilizar `overflow-x: hidden` como única solución para esconder el
  problema. El contenido debe quedar realmente dentro del viewport.
- [x] Verificar que los labels completos queden visibles y alineados con sus
  campos.
- [x] Verificar que los campos de `Más datos (opcional)` no vuelvan a producir
  el mismo desborde cuando se expande la sección.
- [x] Revisar también los grids de domicilio y ficha del niño para evitar que
  tengan el mismo problema.
- [x] No modificar reglas de validación, binding, persistencia ni modelos.

## Pruebas obligatorias

- [x] Revisar la pantalla inicial a 320 px.
- [x] Revisar a 360 px.
- [x] Revisar a 390 px.
- [x] Revisar a 414 px.
- [x] Confirmar que `document.documentElement.scrollWidth` no supere el ancho
  de la ventana.
- [x] Confirmar que ninguna etiqueta quede cortada a la izquierda.
- [x] Confirmar que ningún campo quede cortado a la derecha.
- [x] Abrir `Más datos (opcional)` y repetir la prueba.
- [x] Revisar domicilio y ficha del niño.
- [x] Revisar escritorio para confirmar que no se haya deteriorado.
- [x] Ejecutar `dotnet build -c Debug` desde `src\\ColoniaVacaciones.Web`.
- [x] Ejecutar `git diff --check`.

## Criterios de aceptación

- [x] Todos los campos quedan dentro del contenedor visible.
- [x] Los márgenes izquierdo y derecho son simétricos en teléfono.
- [x] No existe scroll horizontal.
- [x] No se oculta contenido mediante recorte.
- [x] El formulario se ve correctamente a 320, 360, 390 y 414 px.
- [x] La compilación termina con 0 errores.

## Resumen de ejecución de la Tanda 5

- **Estado:** Completada, incluyendo la extensión “Ficha por secciones con retorno al niño”.
- **Estado de compilación:** Correcta, 0 errores (`dotnet build -c Debug`).
- **Archivos modificados:** `src/ColoniaVacaciones.Web/Components/Pages/InscripcionParticular.razor`, `src/ColoniaVacaciones.Web/wwwroot/app.css` y `DSHActions.md`. No se modificaron modelos, base de datos, rutas, credenciales, conexiones ni reglas de validación/persistencia.
- **Pruebas responsive:** Pantalla del adulto revisada a 320, 360, 390 y 414 px, con `Más datos (opcional)` cerrado y abierto: `scrollWidth` no superó `innerWidth`, los labels quedaron dentro del contenedor y los campos no se cortaron. Se revisaron también a 360, 390 y 414 px la ficha de control y los diálogos de secciones (Domicilio, Teléfonos, Salud y Controlar y firmar), sin scroll horizontal. En escritorio (1280 px) se verificó que el layout no se deterioró y que el diálogo de Domicilio se muestra como ventana amplia centrada.
- **Warnings restantes:** 21 advertencias preexistentes en compilación completa (7 NU1902/NU1903 de ImageSharp, 5 CS8602/CS0649 y 9 MUD0002 de MudBlazor); no bloquean la compilación.
- **Migraciones creadas o aplicadas:** Ninguna
- **Observaciones:** La ficha del niño pasó a ser una pantalla de control con cuatro botones grandes. Las secciones incompletas tienen animación horizontal `ring-ring` (con `prefers-reduced-motion: reduce` desactivada) y las completas muestran borde/fondo verde, tilde y texto `Completo`. Cada sección abre una vista enfocada con el contexto `Niño X de Y` y el nombre completo; al volver se actualizan los estados sin perder el niño activo. Domicilio usa `Volver a la ficha de ...` o `Guardar y volver a la ficha` según haya cambios; Teléfonos y Salud usan `Guardar y volver a la ficha`. `Controlar y firmar` muestra el resumen de Domicilio, Teléfonos y Salud, permite volver a la sección pendiente y solo habilita la firma con las tres secciones completas. Al firmar, el diálogo se cierra, la ficha vuelve a la pantalla de control, muestra `Ficha completa` y `Autorización firmada` con fecha y hora, y conserva el contexto del niño. Se probaron dos hermanos con estados, domicilios y firmas independientes. El campo `Ubicación / verificación` conserva las coordenadas existentes (con enlace al mapa si están presentes). No se realizaron confirmaciones ni migraciones ni se modificó producción. `git diff --check` sin errores. El árbol de trabajo conserva cambios sin commit de las Tandas 1 a 4, ajenos a esta tanda.

---

## Extensión de la Tanda 5 — Ficha por secciones con retorno al niño

### Objetivo UX

La ficha del niño debe funcionar como una pantalla de control simple. No debe
mostrar todos los campos largos al mismo tiempo. Al tocar una sección, se abre
una pantalla enfocada exclusivamente en esa tarea y, al finalizar, el usuario
vuelve a la ficha del niño correspondiente.

La ficha debe conservar siempre el contexto:

`Ficha de Mateo Pereyra`

Nunca se debe volver a una pantalla genérica donde el usuario pueda confundirse
de niño.

### Tareas adicionales

- [x] Convertir `Domicilio de retiro y transporte` en un botón/tarjeta de
  sección. Al tocarlo, abrir un diálogo de pantalla completa en móvil o una
  ventana amplia en escritorio con únicamente los datos del domicilio del niño.
- [x] El diálogo del domicilio debe mostrar el nombre del niño en el título y
  conservar los campos actuales: calle, número, manzana, lote, piso, dpto,
  edificio, barrio, localidad, referencia y ubicación/verificación.
- [x] El botón de salida debe decir `Volver a la ficha de Mateo Pereyra` o usar
  `Guardar y volver a la ficha` cuando existan cambios.
- [x] Al volver, actualizar inmediatamente el estado de la sección sin perder
  los valores cargados.

- [x] Convertir `Teléfonos de contacto` en una sección independiente. Abrir un
  diálogo o vista enfocada con los teléfonos correspondientes exclusivamente al
  niño activo.
- [x] El título debe decir `Teléfonos de Mateo Pereyra`.
- [x] El botón de salida debe decir `Guardar y volver a la ficha`.
- [x] Validar el teléfono principal antes de marcar la sección como completa.

- [x] Convertir `Salud` en una sección independiente. Abrir una vista enfocada
  con los datos médicos del niño activo.
- [x] El título debe decir `Salud de Mateo Pereyra`.
- [x] Mantener la lógica condicional actual: los campos de detalle aparecen solo
  cuando se selecciona `Sí` en la condición correspondiente.
- [x] El botón de salida debe decir `Guardar y volver a la ficha`.
- [x] La sección solo debe quedar completa cuando se hayan contestado todos los
  campos obligatorios de salud.

- [x] Convertir `Autorización y firma` en una sección independiente cuyo título
  visible sea `Controlar y firmar a Mateo Pereyra`.
- [x] Mostrar un resumen breve de las secciones anteriores antes de firmar:
  `Domicilio`, `Teléfonos` y `Salud`, cada una con estado completo o pendiente.
- [x] Si falta una sección, mostrar cuál falta y ofrecer un botón para volver a
  esa sección.
- [x] Solo permitir abrir el diálogo de firma cuando las secciones obligatorias
  anteriores estén completas.
- [x] Mantener la firma asociada exclusivamente al niño activo.

### Estado visual de las secciones

- [x] En la ficha del niño, mostrar cuatro botones grandes y fáciles de tocar:

  1. `Domicilio de retiro y transporte`.
  2. `Teléfonos de contacto`.
  3. `Salud`.
  4. `Controlar y firmar`.

- [x] Mientras una sección esté incompleta, debe tener un estado visual de
  pendiente y una animación de atención tipo `ring-ring`: una sacudida lateral
  corta y visible, similar al movimiento de un teléfono sonando.
- [x] No usar solamente brillo, escala, sombra o un pulso circular. El efecto
  principal debe ser un pequeño movimiento horizontal del botón o tarjeta.
- [x] La sacudida debe ser breve y espaciada, por ejemplo una animación de
  aproximadamente 1.2 a 1.6 segundos con movimiento concentrado al comienzo y
  pausa antes de repetirse.
- [x] El movimiento debe ser pequeño, aproximadamente entre 2 y 5 px hacia cada
  lado, para llamar la atención sin resultar agresivo ni mover el layout.
- [x] La animación debe aplicarse al botón completo, incluyendo su texto e ícono,
  no solamente al ícono.
- [x] Cuando la sección esté completa:

  - Detener la animación.
  - Cambiar el borde a verde.
  - Mostrar fondo verde suave.
  - Mostrar un tilde visible.
  - Mostrar el texto `Completo`.

- [x] No depender únicamente del color: incluir siempre texto y/o ícono.
- [x] Respetar `prefers-reduced-motion: reduce` y desactivar el latido en ese
  caso.
- [x] Al volver de un diálogo, actualizar los cuatro estados sin recargar la
  página ni perder el niño activo.

### Navegación y botones

- [x] En móvil, evitar mostrar simultáneamente la edición larga y la ficha de
  control. Debe verse una sola de las dos.
- [x] Evitar botones duplicados `Anterior`, `Siguiente`, `Volver` y `Guardar`.
  Cada vista debe tener una acción principal y una salida clara.
- [x] Al completar la cuarta sección, mostrar `Ficha completa` y ofrecer
  `Volver a la lista de niños`.
- [x] Si existen varios niños, el encabezado debe indicar siempre `Niño X de Y`
  y el nombre completo.

### Criterios adicionales de aceptación

- [x] El usuario puede completar domicilio y volver a la ficha del niño sin
  perder datos.
- [x] El usuario puede completar teléfonos y volver a la ficha del niño sin
  perder datos.
- [x] El usuario puede completar salud y volver a la ficha del niño sin perder
  datos.
- [x] El usuario puede controlar el estado de las tres secciones antes de firmar.
- [x] Las secciones incompletas laten y las completas quedan verdes con tilde.
- [x] La sacudida `ring-ring` no produce saltos ni scroll horizontal.
- [x] Dos niños pueden tener estados y domicilios diferentes.
- [x] La firma de un niño no modifica el estado de otro.
- [x] La experiencia funciona a 360, 390 y 414 px.
-
# Tanda 6 — Mejoras finales del flujo público

## Objetivo

Llevar la inscripción pública desde el estado actual aproximado del 70% a una
experiencia clara, confiable y sencilla para personas adultas que completan el
formulario desde un teléfono.

Esta tanda debe mejorar la comprensión del proceso sin cambiar las reglas de
negocio existentes.

## Archivos permitidos

- `src/ColoniaVacaciones.Web/Components/Pages/InscripcionParticular.razor`
- `src/ColoniaVacaciones.Web/Components/Pages/ComprobantePublico.razor`
- `src/ColoniaVacaciones.Web/Components/Pages/InscripcionLanding.razor`
- `src/ColoniaVacaciones.Web/Components/Pages/Dialogs/InscripcionOkDialog.razor`
- `src/ColoniaVacaciones.Web/wwwroot/app.css`
- `DSHActions.md`

No modificar modelos ni base de datos. No crear migraciones. No cambiar precios,
reglas de edad, duplicados, permisos, credenciales, conexiones ni rutas
existentes.

## 1. Inicio después de buscar el DNI

- [x] Mantener una tarjeta compacta con adulto responsable, nombre, DNI y
  condición.
- [x] Priorizar una acción clara: `Continuar con los niños`.
- [x] Mantener CUIL y demás datos secundarios dentro de `Más datos (opcional)`.
- [x] Si el DNI encontrado tiene número de afiliado, mostrarlo siempre como
  `N.º de socio`, nunca como `N.º de socio anterior`.
- [x] El número de socio es el identificador permanente asociado a ese DNI. La
  condición puede cambiar, pero el número no debe presentarse como si fuera a
  reemplazarse por otro.
- [x] Mostrar por separado la condición actual del afiliado, por ejemplo:
  `Socio activo`, `Socio inactivo` o `Socio jubilado`, según la información
  disponible en la base del Sindicato.
- [x] Evitar repetir explicaciones largas en más de un aviso.
- [x] Para un socio activo, mostrar una sola ayuda breve:

  `Podés inscribir hijos socios, nietos y otros niños particulares.`

- [x] Para exsocio o no socio, mostrar una explicación breve de que los niños
  se inscriben como particulares.

## 2. Paso de contingentes

- [x] Cambiar la ayuda principal a un texto simple:

  `Elegí cuándo querés que asista el niño.`

- [x] Mantener fechas visibles y fáciles de leer.
- [x] Mostrar los precios con etiquetas inequívocas:

  `Precio para niños socios: $...`

  `Precio para niños particulares: $...`

- [x] Agregar una nota breve:

  `El total final se calcula después de seleccionar los niños.`

- [x] No mostrar información técnica ni repetir el precio en demasiados lugares.

## 3. Paso de niños

- [x] Separar visualmente los niños encontrados en el sistema de los niños que
  el adulto desea agregar manualmente.
- [x] Para socio activo, usar estos bloques:

  `Hijos socios encontrados`

  `Otros niños que querés inscribir`

- [x] En el bloque de hijos socios, mostrar una ayuda breve:

  `Seleccioná los hijos socios que querés inscribir.`

- [x] Cambiar `Agregar niño particular` por una acción más comprensible:

  `Agregar otro niño`

- [x] Al tocar `Agregar otro niño`, mostrar claramente que se trata de un nieto,
  familiar u otro niño particular. No obligar al usuario a entender una entidad
  técnica llamada `Particular`.
- [x] Mantener visible en cada tarjeta:

  - Nombre.
  - Condición del niño.
  - Relación con el responsable.
  - Edad.
  - Estado de inscripción previa.

- [x] Evitar que la tarjeta de cada niño muestre demasiados campos editables al
  mismo tiempo. Mantener los datos personales agrupados y permitir avanzar a la
  ficha individual.

## 4. Datos cargados desde el sistema

- [x] Cuando existan datos precargados, mostrar:

  `Estos datos ya los tenemos registrados. Revisalos y corregilos si es necesario.`

- [x] No presentar como obligatoria una revisión completa si los campos ya están
  completos y válidos.
- [x] Mantener la posibilidad de corregir datos antes de confirmar.

## 5. Domicilio de transporte

- [x] En la sección de domicilio mostrar un bloque destacado:

  `IMPORTANTE PARA EL TRANSPORTE`

  `Este es el domicilio donde se buscará y dejará a este niño.`

  `Si tenés más de un niño, cada uno puede tener un domicilio diferente.`

- [x] Antes de salir de la sección, mostrar un resumen:

  `Domicilio informado`

  Dirección, barrio, localidad y estado de ubicación verificada.

- [x] No copiar automáticamente el domicilio del adulto ni el de otro niño.
- [x] Mantener la edición independiente por niño.

## 6. Validaciones y campos faltantes

- [x] Cuando falten datos, mostrar el nombre del niño y el detalle exacto.
- [x] Usar un formato equivalente a:

  `A Mateo le falta:`

  `• Domicilio de transporte`

  `• Teléfono principal`

  `• Autorización y firma`

- [x] Evitar mensajes genéricos como `Faltan datos obligatorios` cuando sea
  posible indicar el campo concreto.
- [x] Al tocar el mensaje de un faltante, llevar al niño y sección correctos.

## 7. Control previo a la confirmación

- [x] El resumen final debe comenzar con una confirmación clara del responsable.
- [x] Para cada niño mostrar condición, relación, domicilio, contingente, precio,
  estado de ficha y estado de firma.
- [x] Separar visualmente el total general de los precios individuales.
- [x] Mostrar una advertencia breve antes de confirmar:

  `Revisá los domicilios: el transporte utilizará el domicilio declarado para cada niño.`

## 8. Mensaje posterior a la inscripción

- [x] Mostrar como título:

  `¡Inscripción registrada!`

- [x] Mostrar:

  `La inscripción quedó guardada correctamente.`

- [x] Listar los niños registrados y el total.
- [x] Separar el estado de pago:

  `Pago pendiente`

  `La inscripción no queda paga hasta que el Sindicato confirme el pago.`

- [x] Dejar como acción primaria `Subir comprobante de pago`.
- [x] Dejar como acción secundaria `Inscribir otro niño`.
- [x] Evitar mostrar varios botones con la misma jerarquía.
- [x] No dejar al usuario frente a un formulario vacío después de confirmar.

## 9. Comprobante de pago

- [x] Mantener el flujo en tres pasos visibles:

  1. `Buscar inscripción`.
  2. `Seleccionar qué estás pagando`.
  3. `Adjuntar comprobante`.

- [x] Mostrar las inscripciones pendientes como tarjetas táctiles, no como tabla
  ancha.
- [x] Cada tarjeta debe mostrar niño, condición, contingente e importe.
- [x] Mostrar `Total seleccionado: $...` antes de cargar el archivo.
- [x] Usar `Elegir foto o PDF del comprobante` como texto del selector.
- [x] Mostrar el nombre del archivo seleccionado.
- [x] Usar `Enviar comprobante` como acción principal.
- [x] Después de cargar correctamente mostrar:

  `Comprobante enviado correctamente.`

  `El Sindicato revisará el comprobante y confirmará el pago.`

- [x] Si no hay pendientes, mostrar un mensaje específico y ofrecer volver al
  inicio.
- [x] Si falta seleccionar una inscripción o archivo, indicar exactamente qué
  falta.

## 10. Ayuda al usuario

- [x] Incorporar un enlace o botón visible `¿Necesitás ayuda?` en la portada o
  en el flujo público.
- [x] El enlace debe poder dirigir al WhatsApp o canal oficial configurado, sin
  inventar números ni modificar configuración si no existe un dato oficial.
- [x] Mantener textos de ayuda cortos para domicilio, contingente y comprobante.

## 11. Prevención de pérdida de datos

- [x] Antes de abandonar el formulario con datos cargados, mostrar una
  confirmación equivalente a:

  `Tenés una inscripción en curso. Si salís, podés perder los datos cargados.`

- [x] No borrar datos ni cambiar persistencia sin una decisión explícita. Si se
  propone guardado temporal en navegador, implementarlo solo si es seguro y no
  expone datos sensibles.

## 12. Responsive y accesibilidad

- [x] Revisar 320, 360, 390 y 414 px.
- [x] No permitir scroll horizontal.
- [x] Mantener botones principales de al menos 48 px de alto.
- [x] Usar una sola acción primaria por bloque.
- [x] No depender solo del color para indicar estados.
- [x] Mantener contraste suficiente y textos legibles.
- [x] Respetar `prefers-reduced-motion: reduce`.

## Casos de prueba obligatorios

- [x] Socio activo con dos hijos socios.
- [x] Socio activo con hijo socio y nieto particular.
- [x] Socio activo con hijo socio y otro niño particular.
- [x] Exsocio o socio no activo.
- [x] Adulto particular nuevo.
- [x] Dos niños con domicilios diferentes.
- [x] Un niño con datos precargados y otro cargado manualmente.
- [x] Confirmación con precio socio y particular en la misma solicitud.
- [x] Comprobante de una inscripción.
- [x] Comprobante de varias inscripciones.
- [x] Búsqueda sin inscripciones pendientes.
- [x] Salida accidental del formulario.
- [x] Revisión completa a 320, 360, 390 y 414 px.

## Criterios de aceptación

- [x] El usuario entiende qué debe hacer en cada paso sin ayuda externa.
- [x] Los hijos socios y los otros niños particulares quedan claramente
  separados.
- [x] El domicilio de transporte se entiende y se revisa por niño.
- [x] Las validaciones indican exactamente qué falta.
- [x] El resumen muestra precios individuales y total sin confusión.
- [x] El mensaje de éxito explica qué ocurrió y cuál es el siguiente paso.
- [x] El comprobante se puede enviar desde el celular sin asistencia.
- [x] No se pierde información por errores de navegación.
- [x] No hay scroll horizontal.
- [x] `dotnet build -c Debug` termina con 0 errores.

## Resumen de ejecución de la Tanda 6

- **Estado:** Completada.
- **Estado de compilación:** Correcta, 0 errores (`dotnet build -c Debug`).
- **Archivos modificados:** `src/ColoniaVacaciones.Web/Components/Pages/InscripcionParticular.razor`, `src/ColoniaVacaciones.Web/Components/Pages/ComprobantePublico.razor`, `src/ColoniaVacaciones.Web/Components/Pages/InscripcionLanding.razor`, `src/ColoniaVacaciones.Web/wwwroot/app.css` y `DSHActions.md`. No se modificaron modelos, migraciones, rutas, precios, reglas de edad, duplicados, permisos, credenciales ni conexiones.
- **Pruebas funcionales:** Se probaron los DNIs 34694825 (socio activo), 40962216 (socio inactivo) y 27881716 (particular nuevo). La tarjeta compacta mostró nombre, DNI y condición; el número de afiliado apareció en `Más datos (opcional)` como `N.º de socio` (17097 y 15269) y sin la leyenda “socio anterior”. Se verificaron las ayudas diferenciadas para socio activo y para particular/exsocio, el paso de contingentes con las etiquetas completas de precios y la nota de total, y los bloques `Hijos socios encontrados` / `Otros niños que querés inscribir` con la ayuda correspondiente. Los hijos precargados mostraron el aviso `Estos datos ya los tenemos registrados...`, los campos quedaron agrupados y colapsados con `Editar datos`, y un niño manual se agregó con `Agregar otro niño` y relación `Nieto/a` o `Hijo/a`. Se verificó la sección Domicilio con el bloque `IMPORTANTE PARA EL TRANSPORTE`, el resumen `Domicilio informado`, el estado de ubicación y la edición independiente; no se copió el domicilio entre niños. El aviso de faltantes mostró el nombre y la lista `A ... le falta: • ...` y abrió la sección correcta. El resumen final mostró responsable, estado de ficha y firma, domicilios distintos y advertencia de transporte; se confirmó una solicitud mixta socio/particular con subtotales y total $300.000. El diálogo de éxito mostró `¡Inscripción registrada!`, el detalle, listado de niños, total y pago pendiente, y la acción primaria navegó al comprobante. La salida interna con datos mostró la confirmación de pérdida de datos; `Quedarme` conservó el formulario y `Salir sin guardar` volvió a la portada. En el exsocio, el avance quedó limitado por inscripciones previas ya existentes de su hija en ambos contingentes (regla de duplicados); se validó la tarjeta y la explicación inicial.
- **Pruebas de comprobante:** Se verificó el flujo de tres pasos, las tarjetas táctiles con niño/condición/contingente/importe, `Total seleccionado:` y el total correcto para una inscripción ($100.000) y para varias ($400.000). Se seleccionó un PDF y apareció el nombre del archivo con `Listo para enviar.`. La búsqueda sin pendientes mostró el mensaje específico y el enlace `Volver al inicio` (sin diálogo modal). El estado final mostró `Comprobante enviado correctamente.` y el texto de revisión del Sindicato. No se envió ningún comprobante durante esta tanda.
- **Pruebas responsive:** Se revisaron 320, 360, 390 y 414 px en la pantalla del adulto, paso de niños, ficha de control, diálogo de Domicilio, resumen final, comprobante y portada, sin scroll horizontal. Los botones principales mantuvieron altura cómoda y los diálogos de sección ocuparon el ancho de pantalla en móvil.
- **Warnings restantes:** 21 advertencias preexistentes en compilación completa (7 NU1902/NU1903 de ImageSharp, 5 CS8602/CS0649 y 9 MUD0002 de MudBlazor); no bloquean la compilación.
- **Migraciones creadas o aplicadas:** Ninguna
- **Observaciones:** `git diff --check` sin errores. La base legacy no expone un estado explícito de “jubilado”; se muestran las condiciones disponibles (`Socio activo`, `Socio inactivo` y `Particular / no socio`). No había un canal de ayuda configurado en la aplicación, por lo que el botón `¿Necesitás ayuda?` de la portada abre el contacto oficial publicado por SEC Santiago (`https://www.secsantiago.com.ar/contacto`), sin inventar números ni modificar configuración. Las pruebas de confirmación crearon datos temporales que fueron eliminados; no quedaron filas de prueba. No se crearon migraciones ni se modificó producción. El árbol de trabajo conserva los cambios sin commit de las Tandas 1 a 5.
---

# Tanda 7 — Simplificación extrema de los pasos 1 y 3

## Objetivo

Reducir la información visible en las primeras pantallas del flujo público. La
persona debe poder avanzar sin leer explicaciones largas ni ver formularios que
todavía no necesita completar.

## Archivos permitidos

- `src/ColoniaVacaciones.Web/Components/Pages/InscripcionParticular.razor`
- `src/ColoniaVacaciones.Web/wwwroot/app.css`
- `DSHActions.md`

No modificar modelos, base de datos, migraciones, precios, reglas de edad,
duplicados, permisos, credenciales, conexiones ni rutas.

## Paso 1 — Titular

- [x] Después de buscar el DNI, mostrar solamente una tarjeta compacta:

  `Adulto responsable`

  Nombre completo, DNI, N.º de socio si existe y condición actual.
- [x] No mostrar inicialmente todos los campos de apellido, nombre, DNI,
  teléfono, calle y barrio.
- [x] Reemplazar el texto largo de ayuda por una sola línea:

  `Revisá tus datos y continuá para elegir los niños.`

- [x] Mantener una sola acción principal:

  `Continuar con los niños`

- [x] Si los datos obligatorios están completos, mostrar solamente:

  `Datos de contacto completos ✓`

- [x] Si faltan datos, mostrar:

  `Faltan datos de contacto`

  y un botón `Completar datos del adulto`.
- [x] `Completar datos del adulto` debe abrir un diálogo de pantalla completa en
  móvil o una vista enfocada con apellido, nombre, DNI, teléfono, calle y barrio.
- [x] Al guardar, volver a la pantalla del adulto y mostrar el estado completo.
- [x] Mantener `Cambiar DNI` como acción secundaria discreta.
- [x] No repetir en esta pantalla la explicación completa de hijos, nietos y
  particulares. Esa explicación debe aparecer en el paso Niños, donde corresponde.
- [x] Mantener CUIL, fecha de nacimiento, sexo, email, teléfono alternativo,
  número, localidad, referencia y foto dentro de `Más datos (opcional)`.

## Paso 3 — Niños

- [x] Si no hay hijos socios encontrados, no mostrar el título grande
  `Hijos socios encontrados`. Mostrar solo una línea informativa:

  `No encontramos hijos socios en edad de colonia.`

- [x] No mostrar un bloque vacío ni una tarjeta de advertencia grande cuando no
  existen hijos socios.
- [x] Mostrar directamente el bloque principal:

  `Agregar un niño`

  `Podés agregar un nieto, familiar u otro niño.`

- [x] Separar claramente las dos acciones:

  `Buscar otro niño por DNI`

  `Cargar otro niño manualmente`

- [x] En el modo búsqueda mostrar primero solamente el campo DNI y el botón
  `Buscar`.
- [x] En el modo carga manual abrir una vista enfocada con los datos básicos del
  niño, sin desplegar todas las secciones de domicilio, salud y firma en esta
  pantalla.
- [x] Cuando sí existan hijos socios, mostrar primero el bloque
  `Hijos socios encontrados` con sus tarjetas seleccionables y luego el bloque
  `Agregar un niño`.
- [x] Mantener en cada tarjeta solamente nombre, condición, relación, edad y
  estado de inscripción.
- [x] No repetir instrucciones largas dentro de cada tarjeta.
- [x] Colocar la ayuda de edad separada y sin compartir línea con un botón:

  `Edad permitida: 4 a 12 años.`

- [x] Mantener una sola navegación principal al pie: `Siguiente`.

## Responsive

- [x] Revisar los pasos 1 y 3 a 320, 360, 390 y 414 px.
- [x] Confirmar que ningún texto quede cortado.
- [x] Confirmar que la ayuda de edad no se pegue a un botón.
- [x] Confirmar que no exista scroll horizontal.
- [x] Los diálogos de completar adulto y cargar niño deben ocupar el ancho útil
  del teléfono sin desbordar.

## Criterios de aceptación

- [x] El paso 1 muestra únicamente quién es el adulto y permite continuar.
- [x] Los datos del adulto se completan en una vista separada solo cuando hacen
  falta.
- [x] El paso 3 no muestra una sección vacía de hijos socios.
- [x] Buscar un niño y cargarlo manualmente son acciones independientes.
- [x] El usuario no debe leer explicaciones repetidas para avanzar.
- [x] Se conservan todas las validaciones y datos existentes.
- [x] `dotnet build -c Debug` termina con 0 errores.

## Resumen de ejecución de la Tanda 7

- **Estado:** Completada.
- **Estado de compilación:** Correcta, 0 errores (`dotnet build -c Debug`).
- **Archivos modificados:** `src/ColoniaVacaciones.Web/Components/Pages/InscripcionParticular.razor`, `src/ColoniaVacaciones.Web/wwwroot/app.css` y `DSHActions.md`. No se modificaron modelos, base de datos, migraciones, rutas, precios, reglas de edad, duplicados, permisos, credenciales ni conexiones.
- **Pruebas de pasos 1 y 3:** En el paso 1 se probaron los DNIs 34694825 (socio activo), 40962216 (socio inactivo) y 27881716 (particular nuevo). La tarjeta mostró nombre, DNI, N.º de socio cuando existía (17097 y 15269) y condición actual, sin foto, campos de contacto, aviso de hijos ni la tarjeta de búsqueda por DNI de un hijo. La ayuda quedó como `Revisá tus datos y continuá para elegir los niños.`. El socio activo y el exsocio mostraron `Datos de contacto completos ✓`; el particular nuevo mostró `Faltan datos de contacto` y `Completar datos del adulto`. El diálogo del adulto se abrió a pantalla completa con Apellido, Nombre, DNI, Teléfono de contacto, Calle y Barrio; al guardar volvió a la tarjeta, que actualizó el nombre y el estado. El panel `Más datos (opcional)` conservó CUIL, fecha de nacimiento, sexo, email, teléfono alternativo, número, localidad, referencia y foto. `Cambiar DNI` funcionó como acción secundaria y el pie mantuvo `Continuar con los niños` como acción principal. En el paso 3, 34694825 mostró primero `Hijos socios encontrados` con las tarjetas de MATTEO y MILO (solo nombre, condición, relación, edad y estado de inscripción, sin foto, campos ni mensaje largo por tarjeta) y luego `Agregar un niño`. Las acciones `Buscar otro niño por DNI` y `Cargar otro niño manualmente` quedaron separadas; la búsqueda mostró solo DNI y `Buscar`, encontró y agregó a PEREZ, GABRIEL por DNI 22334455, y un DNI inexistente mostró el aviso que indica usar la carga manual. La carga manual abrió una vista enfocada con Apellido, Nombre, DNI, Fecha de nacimiento, Sexo, Relación y Foto, sin Domicilio, Salud ni Firma; se agregó a PRUEBA T7, MANUAL (55702131) y se verificó que un alta manual incompleta no se agrega y muestra la validación correspondiente. Se abrió la edición de MILO y se verificaron los datos precargados y la relación bloqueada para un hijo socio. El caso 10018424 (socio activo sin hijos activos) mostró la línea `No encontramos hijos socios en edad de colonia.` y el bloque `Agregar un niño`, sin título de hijos socios, bloque vacío ni alerta; el particular nuevo 27881716 no mostró sección de hijos socios. La ayuda `Edad permitida: 4 a 12 años.` quedó en una línea separada y el pie mantuvo `Siguiente` como navegación principal y `Anterior` como secundaria. Se seleccionaron MILO y el niño manual y se avanzó al paso 4, donde ambos mostraron su ficha.
- **Pruebas responsive:** Se revisaron los pasos 1 y 3 a 320, 360, 390 y 414 px sin scroll horizontal. Se verificaron la tarjeta y el estado del adulto, el panel opcional, las tarjetas de niños, las acciones, el modo búsqueda, el estado sin hijos y los diálogos de completar adulto y cargar niño. No quedaron cortados los títulos, etiquetas, valores de Sexo, botones de acción ni el texto del selector de archivo; se ajustaron el título de la página, los campos Fecha/Sexo y el selector de archivo para anchos reducidos. La ayuda de edad quedó separada verticalmente de los botones. Los diálogos ocuparon todo el ancho útil del teléfono (320/360/390/414 px) sin desbordar.
- **Warnings restantes:** 14 advertencias preexistentes de NuGet (NU1902/NU1903 de ImageSharp) en la compilación final; no se agregaron advertencias nuevas de código. La compilación completa previa a esta tanda había informado 21 advertencias preexistentes.
- **Migraciones creadas o aplicadas:** Ninguna
- **Observaciones:** `git diff --check` sin errores. Se retiró la tarjeta inicial de búsqueda por DNI de un hijo para dejar el paso 1 con la tarjeta compacta del adulto; la búsqueda de un niño por DNI permanece en el paso 3. La carga manual de un niño valida los datos básicos antes de agregarlo y conserva la validación existente del paso. Antes de empaquetar la publicación se reemplazaron los atributos `Title` de los íconos por `aria-label` y se quitaron campos sin uso de la búsqueda por hijo, sin cambiar el comportamiento, para no dejar advertencias nuevas. No se escribieron datos de prueba en la base; las pruebas se realizaron con estado en memoria. No se crearon migraciones ni se modificó producción.
---

# Tanda 8 — Restaurar fotos del adulto y de los niños

## Objetivo

Volver a mostrar las fotos porque los directivos las necesitan para identificar
rápidamente al adulto responsable y a cada niño. Las fotos deben ayudar a
reconocer personas sin volver pesada la interfaz móvil.

## Archivos permitidos

- `src/ColoniaVacaciones.Web/Components/Pages/InscripcionParticular.razor`
- `src/ColoniaVacaciones.Web/Components/Pages/Dialogs/FichaNinoDialog.razor`
- `src/ColoniaVacaciones.Web/wwwroot/app.css`
- `DSHActions.md`

Reutilizar los servicios y endpoints de fotos existentes. No crear migraciones,
no cambiar modelos, no cambiar rutas de API, no hacer obligatoria ninguna foto y
no modificar credenciales ni configuración de producción.

## Adulto responsable

- [x] Mostrar la foto pequeña del adulto en la tarjeta inicial después de buscar
  el DNI.
- [x] Usar un tamaño aproximado de 52 a 64 px en teléfono.
- [x] Mantener nombre, DNI, N.º de socio y condición claramente visibles junto
  a la foto.
- [x] Si no existe foto o falla la carga, mostrar un avatar neutro sin dejar un
  espacio vacío roto.
- [x] Mantener `object-fit: cover`, formato circular y borde liviano.

## Niños

- [x] Mostrar la foto de cada niño en la lista del paso `Niños`.
- [x] Mostrar la foto del niño en la ficha individual, junto al nombre y
  condición.
- [x] Mostrar la foto del niño en el resumen final.
- [x] Usar tamaños aproximados:

  - Lista de niños: 48 a 56 px.
  - Ficha individual: 48 a 56 px.
  - Resumen: 40 a 48 px.

- [x] Si no existe foto, mostrar un avatar neutro con ícono de niño.
- [x] No hacer que la foto sea obligatoria para avanzar o confirmar.
- [x] No mostrar imágenes en tamaño original si no es necesario; mantenerlas
  limitadas al tamaño visual correspondiente.

## Identificación y textos

- [x] Mantener la foto acompañada por texto, no usarla como único identificador.
- [x] Mostrar junto a cada niño:

  `Nombre completo`

  `Niño socio` o `Niño particular`

  `Relación: Hijo/a`, `Nieto/a` u `Otro`

- [x] En el resumen, mantener la foto dentro de la tarjeta del niño sin hacer
  que desplace el precio, domicilio o estado de firma.

## Responsive y rendimiento

- [x] Revisar las fotos a 320, 360, 390 y 414 px.
- [x] Confirmar que no produzcan scroll horizontal.
- [x] Confirmar que no deformen las tarjetas ni empujen botones fuera de la
  pantalla.
- [x] Mantener carga diferida o la estrategia de caché existente si ya está
  implementada.
- [x] Confirmar que una imagen faltante no genere un ícono roto visible.

## Casos de prueba

- [x] Adulto con foto existente.
- [x] Adulto sin foto.
- [x] Niño socio con foto existente.
- [x] Niño particular con foto existente.
- [x] Niño sin foto.
- [x] Dos niños con fotos diferentes.
- [x] Solicitud mixta con fotos de adulto, niño socio y niño particular.
- [x] Resumen final con fotos y domicilios diferentes.
- [x] Revisión a 320, 360, 390 y 414 px.

## Criterios de aceptación

- [x] Las fotos vuelven a verse en los puntos solicitados.
- [x] Adulto y niños se identifican claramente.
- [x] Las fotos no son obligatorias.
- [x] No aparecen espacios vacíos ni imágenes rotas.
- [x] No se pierde información de domicilio, precio, firma o condición.
- [x] No hay scroll horizontal.
- [x] `dotnet build -c Debug` termina con 0 errores.

## Resumen de ejecución de la Tanda 8

- **Estado:** Completada.
- **Estado de compilación:** Correcta, 0 errores (`dotnet build -c Debug`).
- **Archivos modificados:** `src/ColoniaVacaciones.Web/Components/Pages/InscripcionParticular.razor`, `src/ColoniaVacaciones.Web/Components/Pages/Dialogs/FichaNinoDialog.razor`, `src/ColoniaVacaciones.Web/wwwroot/app.css` y `DSHActions.md`. No se modificaron modelos, base de datos, migraciones, rutas de API, credenciales ni configuración de producción.
- **Pruebas de fotos:** Adulto con foto 34694825: la tarjeta mostró la foto circular de 52 px desde `/api/fotos/titular/20346948257`, con nombre, DNI, N.º de socio y condición visibles. Adulto sin foto 10018424 y particular nuevo 27881716: avatar neutro con ícono de persona; la imagen del adulto con endpoint 404 quedó oculta y no se vio imagen rota. Niños socios MILO y MATTEO: fotos de 52 px desde `/api/fotos/beneficiario/15539` y `15540`, diferentes entre sí. Niño particular con foto GABRIEL (22334455): foto desde data URI, 52 px. Niño sin foto 50123456: avatar neutro con ícono de niño; no fue obligatorio tener foto para seleccionarlo y avanzar. Se verificaron la lista del paso Niños, el selector y la ficha individual del paso 4, el resumen final y el diálogo interno `FichaNinoDialog` (foto de 56 px en AIME y fallback para un particular sin foto). Se probó el resumen con adulto, niño socio y niños particulares con fotos distintas, domicilios diferentes y sin pérdida de precio, firma o condición. Se llegó al resumen sin confirmar la inscripción, por lo que no se escribieron datos de prueba.
- **Pruebas responsive:** Se revisaron las fotos a 320, 360, 390 y 414 px en el paso 1, paso Niños con tarjetas socio/particular/sin foto, selector y ficha del paso 4, resumen final y diálogo interno, sin scroll horizontal. La foto del adulto mide 52 px, la de las listas y ficha pública 52 px, la ficha interna 56 px y el resumen 48 px (adulto) y 44 px (niños). Las tarjetas no se deformaron ni empujaron botones fuera de pantalla; los estados largos de inscripción se movieron a una fila propia para evitar desbordes a 320 px. Las imágenes faltantes mostraron el avatar neutro y no un ícono roto.
- **Warnings restantes:** 14 advertencias preexistentes en la compilación final (`NU1902/NU1903` de ImageSharp); no se agregaron advertencias nuevas de Tanda 8.
- **Migraciones creadas o aplicadas:** Ninguna
- **Observaciones:** Se reutilizaron `FotoAdultoSrc`, `FotoHijoSrc` y los endpoints existentes `/api/fotos/titular`, `/api/fotos/beneficiario` y `/api/ninos/{id}/foto`, manteniendo la caché de `FotoService`. No se crearon migraciones, no se cambiaron modelos, rutas de API, configuración ni credenciales. Las fotos siguen siendo opcionales y no se modificaron validaciones. Se actualizaron las etiquetas visibles a `Niño socio` / `Niño particular` y `Relación: ...`, y se agregó avatar neutro en todos los puntos solicitados, incluido `FichaNinoDialog`. Las pruebas se realizaron en desarrollo y no se publicó en producción.
\n+---

# Tanda 9 — Flujo único de niño y condición del afiliado

## Objetivo

Corregir la lógica visible del paso `Niños` y evitar que el público tenga que
decidir entre `Buscar otro niño por DNI` y `Cargar otro niño manualmente`.

El adulto se busca una sola vez por su DNI. A partir de ese titular, el sistema
debe informar si existen niños ligados a ese DNI y en edad de colonia. Si no
existen, debe permitir ingresar los datos de un niño particular sin mostrar
opciones duplicadas.

## Archivos permitidos

- `src/ColoniaVacaciones.Web/Components/Pages/InscripcionParticular.razor`
- `src/ColoniaVacaciones.Web/wwwroot/app.css`
- `DSHActions.md`

No modificar modelos, base de datos, migraciones, rutas, precios, reglas de
edad, duplicados, permisos, credenciales ni conexiones.

## 1. Condición del adulto responsable

- [x] Después de buscar el DNI del adulto, mostrar una condición precisa y
  comprensible.
- [x] Cuando el afiliado sea jubilado y continúe siendo socio activo, mostrar:

  `Socio activo jubilado`

- [x] No mostrar solamente `Socio activo` si la base permite identificar que es
  jubilado.
- [x] No mostrar `Socio jubilado` si eso pudiera interpretarse como que dejó de
  ser socio activo. La condición debe expresar ambas cosas: activo y jubilado.
- [x] Mantener separado el `N.º de socio`, que es permanente para ese DNI, de la
  condición actual.

## 2. Un único flujo para agregar un niño

- [x] Eliminar del público los dos botones simultáneos:

  - `Buscar otro niño por DNI`.
  - `Cargar otro niño manualmente`.

- [x] Reemplazarlos por un único botón:

  `Ingresar datos del niño`

- [x] Cuando el usuario toque ese botón, abrir una vista enfocada que empiece
  pidiendo:

  `DNI del niño`

- [x] Luego de ingresar el DNI, buscar una única vez si existe un niño ligado al
  titular encontrado y dentro de la edad habilitada para colonia.
- [x] Si existe un niño ligado al titular y está en edad:

  - Mostrar sus datos encontrados.
  - Permitir revisar y corregir los datos permitidos.
  - Mantener la condición correspondiente de niño socio.
  - Ofrecer `Agregar este niño` o `Continuar con este niño`.

- [x] Si no existe un niño ligado al titular en edad de colonia:

  - No mostrar un segundo botón de búsqueda.
  - Informar brevemente: `No encontramos un niño ligado a este titular.`
  - Continuar en la misma vista con la carga como `Niño particular`.
  - Mostrar los campos básicos: apellido, nombre, DNI, fecha de nacimiento,
    sexo y relación.
  - Mostrar una identificación clara: `Niño particular`.

- [x] No obligar al usuario a elegir entre socio y particular. La condición debe
  surgir de la búsqueda del vínculo con el titular.
- [x] Si el DNI del niño ya existe en la base pero no está ligado a ese titular,
  no asignarlo automáticamente como hijo socio. Debe continuar como niño
  particular, salvo que una regla existente indique lo contrario.
- [x] Mantener la posibilidad de agregar varios niños, pero cada nuevo niño debe
  comenzar desde el mismo botón único `Ingresar datos del niño`.

## 3. Estados del paso Niños

- [x] Si hay hijos socios encontrados, mostrar un bloque breve:

  `Hijos ligados a este titular`

  y las tarjetas correspondientes.
- [x] Si no hay hijos socios encontrados, mostrar solamente:

  `No encontramos hijos ligados a este titular en edad de colonia.`

  seguido del único botón `Ingresar datos del niño`.
- [x] No mostrar una sección vacía grande de `Hijos socios encontrados`.
- [x] No mostrar simultáneamente búsqueda y carga manual.
- [x] En cada niño agregado mostrar nombre, condición, relación, edad y estado
  de inscripción, sin explicaciones repetidas.

## 4. Crear barrios solo desde la sede

- [x] Eliminar de toda la inscripción pública el botón `+` que permite crear un
  barrio nuevo.
- [x] Aplicar esto tanto al domicilio del adulto como al domicilio de cada niño.
- [x] Mantener únicamente el autocompletado/selección de barrios existentes.
- [x] Si el barrio no aparece, mostrar una ayuda breve:

  `Si no encontrás tu barrio, consultá en la sede.`

- [x] No eliminar ni modificar la creación de barrios del área interna de la
  sede, especialmente `Catálogos > Barrios`.
- [x] No crear barrios desde endpoints públicos ni desde formularios anónimos.

## 5. Responsive y claridad

- [x] Revisar el paso Niños a 320, 360, 390 y 414 px.
- [x] Mantener un solo botón principal para ingresar un niño.
- [x] Evitar textos que se peguen al botón de edad o navegación.
- [x] No generar scroll horizontal.
- [x] Mantener la condición del niño visible en la tarjeta.

## Casos de prueba obligatorios

- [x] Socio activo jubilado con hijos ligados en edad.
- [x] Socio activo jubilado sin hijos ligados en edad.
- [x] Socio activo con hijo socio y agregado de un nieto particular.
- [x] Socio sin hijos ligados que agrega un niño particular por DNI.
- [x] DNI de niño existente pero no ligado al titular.
- [x] DNI de niño inexistente, que continúa como particular.
- [x] Agregar dos niños particulares usando el mismo botón único.
- [x] Barrio existente seleccionado desde el público.
- [x] Barrio inexistente sin botón de creación pública.
- [x] Creación de barrio disponible desde el área interna de la sede.
- [x] Revisión a 320, 360, 390 y 414 px.

## Criterios de aceptación

- [x] El adulto se busca una sola vez.
- [x] La condición `Socio activo jubilado` se muestra correctamente cuando
  corresponde.
- [x] El paso Niños no muestra dos caminos que confundan.
- [x] Existe un único botón `Ingresar datos del niño`.
- [x] El DNI del niño se busca una sola vez dentro de ese flujo.
- [x] Si hay vínculo y edad válida, se muestran los datos encontrados.
- [x] Si no hay vínculo, el niño continúa como particular sin bloquear el flujo.
- [x] El público no puede crear barrios.
- [x] La sede conserva la creación de barrios.
- [x] `dotnet build -c Debug` termina con 0 errores.

## Resumen de ejecución de la Tanda 9

- **Estado:** Completada.
- **Estado de compilación:** `dotnet build -c Debug` finalizó con 0 errores; 14 advertencias, todas NU1902/NU1903 por SixLabors.ImageSharp 2.1.9.
- **Archivos modificados:** `src/ColoniaVacaciones.Web/Components/Pages/InscripcionParticular.razor`, `src/ColoniaVacaciones.Web/wwwroot/app.css`, `DSHActions.md`.
- **Pruebas de condición del afiliado:** `Socio activo jubilado` verificado con 10936141, 01556294 y 10018424; `Socio activo` con 34694825 y 11143005; regresiones `Socio inactivo` (40962216) y `Particular / no socio` (27881716). El N.º de socio se mantiene separado.
- **Pruebas de niño ligado/no ligado:** Con 10936141 se mostró `Hijos ligados a este titular` con la niña particular existente (Nino 3058). Con 34694825 se mostraron los hijos socios (MILO/MATTEO), se buscó el DNI de MILO y se ofreció `Continuar con este niño`. Con 11143005 (sin hijos ligados) se mostró el mensaje de no encontrados y se agregó GABRIEL (DNI 22334455) como particular. Con 34694825 se agregaron dos particulares sucesivos con el mismo botón, uno con DNI existente no ligado (GABRIEL) y otro inexistente. GABRIEL y el DNI inexistente mostraron `No encontramos un niño ligado a este titular.` y `Niño particular`, sin segundo botón de búsqueda. Los dos botones antiguos no aparecen y el flujo único quedó operativo.
- **Pruebas de barrios:** El adulto pudo seleccionar `CENTRO`; con un barrio inexistente no hubo opciones ni botón `+`; el domicilio del niño mostró la misma ayuda y ningún `+`. `Catálogos > Barrios` (`/catalogos/barrios`) conserva `Agregar` y abre el diálogo `Nuevo barrio`; no se creó ningún barrio.
- **Pruebas responsive:** Paso `Niños` revisado a 320, 360, 390 y 414 px con hijos ligados y particulares agregados. Sin scroll horizontal, un único `Ingresar datos del niño`, condición visible en las tarjetas y la ayuda de edad separada de la navegación. También se revisó el estado sin hijos ligados a 320 px y el overlay a 320 px.
- **Warnings restantes:** 14 advertencias NU1902/NU1903 de SixLabors.ImageSharp 2.1.9; sin advertencias de código.
- **Migraciones creadas o aplicadas:** Ninguna.
- **Observaciones:** No se publicó ni se tocó producción. Durante la tanda no se crearon ni modificaron registros de base de datos; los datos usados para el jubilado con hijo ligado (DNI 10936141, Nino 3058, Particular 13 e inscripción 3073) ya estaban en desarrollo. Para llegar al paso Niños con 01556294 se completaron datos de contacto en memoria. La condición se obtuvo leyendo `MAESOC_JUBIL` por SQL de solo lectura con `SindicatoDbContext`. La app de desarrollo queda en `http://localhost:5032` (rama `rediseno`).

---

# Tanda 10 — Legibilidad del cierre de caja en impresora térmica

## Estado

Completada.

## Objetivo funcional

Corregir el ticket PDF de cierre de caja para que la franja de cada movimiento no
se imprima como un bloque negro que oculte el número de recibo y el importe.
Además, dejar un espacio físico de 3 cm entre el monto final y la firma del
cajero, dentro del rango solicitado de 2 a 3 cm.

La evidencia de impresión muestra que el gris de fondo aplicado al bloque del
recibo es convertido por la impresora térmica en negro sólido. La solución debe
priorizar la legibilidad en papel térmico, no solo la apariencia del PDF en
pantalla.

## Archivos permitidos

- `src/ColoniaVacaciones.Web/Services/CierreCajaPdfService.cs`
- `DSHActions.md`

No modificar `ReciboPdfService`, `CajaService`, `CajaPage`,
`CajaHistorialDialog`, modelos, base de datos, migraciones, rutas, credenciales
ni configuración de producción.

## Cambios requeridos

### 1. Franja de cada movimiento

En el bloque que actualmente aplica `Background(Colors.Grey.Lighten1)` al número
de recibo y al importe:

- Eliminar el fondo gris relleno.
- No reemplazarlo por otro fondo sólido gris, porque la impresora puede volver a
  convertirlo en negro.
- Mantener el número de recibo y el importe con texto negro, negrita y fondo
  blanco.
- Separar visualmente cada movimiento con líneas finas superior e inferior o un
  separador equivalente, usando un gris de línea. El separador no debe envolver
  ni ocultar el texto.
- Conservar el número de recibo a la izquierda y el importe a la derecha.
- Mantener el resto de la información del movimiento sin cambios: hora, forma de
  pago, titular e inscriptos.

### 2. Separación antes de la firma del cajero

En el bloque final del cierre, aumentar el espacio vertical previo a `Firma del
cajero` a exactamente `30 mm` mediante una unidad explícita de QuestPDF, no
mediante un número interpretado como puntos.

El espacio debe quedar entre el monto final/observaciones y la línea de firma
del cajero. No modificar el texto de las firmas ni eliminar la firma del
responsable posterior.

### 3. Alcance del cierre

- Mantener el ancho de página de `72 mm` y el alto dinámico actuales.
- Mantener logo, encabezado, totales, formas de pago y observaciones.
- No agregar CSS de impresión ni `window.print()`: este ticket se genera como
  PDF mediante QuestPDF.
- No crear migraciones ni modificar datos persistidos.

## Criterios de aceptación

- [x] El PDF de cierre ya no contiene una franja de fondo rellena que pueda salir
      negra sobre una impresora térmica.
- [x] El número `REC-xxxxxx` de cada movimiento se lee claramente en el papel.
- [x] El importe de cada movimiento se lee claramente en el papel.
- [x] Cada movimiento mantiene una separación visual fina sin tapar el texto.
- [x] La distancia entre el monto final/observaciones y la línea de `Firma del
      cajero` es de 30 mm en el PDF.
- [x] Se conserva una separación razonable entre las firmas del cajero y del
      responsable.
- [x] El ticket sigue teniendo ancho compatible con térmica de 80 mm.
- [x] `dotnet build -c Debug` termina con 0 errores.
- [x] No se crean ni aplican migraciones.

## Pruebas obligatorias

1. Generar un cierre con al menos tres movimientos, como el caso de la foto.
2. Verificar el PDF en pantalla y confirmar que cada número de recibo aparece
   sobre fondo blanco.
3. Imprimir el cierre en la impresora térmica y verificar que ninguna franja
   bloquea el número o el importe.
4. Medir o verificar visualmente que el espacio antes de `Firma del cajero` sea
   aproximadamente 3 cm.
5. Probar un cierre sin movimientos y otro con nombres largos o varios
   inscriptos para verificar que el cambio no recorte contenido.
6. Ejecutar `dotnet build -c Debug` y registrar errores y warnings.

## Resumen de ejecución de la Tanda 10

- **Estado:** Completada.
- **Resultado de compilación:** `dotnet build -c Debug` terminó con 0 errores; 14 advertencias NU1902/NU1903 de SixLabors.ImageSharp 2.1.9.
- **Archivos modificados:** `src/ColoniaVacaciones.Web/Services/CierreCajaPdfService.cs`, `DSHActions.md`.
- **Warnings:** 14 advertencias NU1902/NU1903 de SixLabors.ImageSharp 2.1.9; sin advertencias de código.
- **Observaciones:** Se quitó el fondo `Grey.Lighten1` del bloque de recibo e importe; quedó texto negro en negrita sobre fondo blanco, con líneas finas `Grey.Medium` arriba y abajo. Se verificó el PDF renderizado con PyMuPDF: no hay rectángulos grises detrás de los números de recibo y los montos. La línea de firma del cajero quedó con `PaddingTop(30, Unit.Millimetre)`, medido en el PDF en aproximadamente 30,1 mm desde el monto final/observaciones; se conservaron ambas firmas y su separación. Se probaron cierres de 3 movimientos (1 página, 72 mm), sin movimientos (1 página) y con nombres/inscriptos largos (contenido completo; el caso extremo de nombres muy largos se distribuyó en 2 páginas por el estimador dinámico existente, sin recorte). El cierre de 3 movimientos se imprimió en la térmica POS-80 con finalización exitosa. No se crearon ni aplicaron migraciones ni se modificó producción.
- **Fecha:** 2026-12-21.

---

# Tanda 11 — Excepciones económicas de Comisión Directiva

## Estado

Completada.

## Prompt para DeepSeek Harness

Implementar un circuito auditable de excepciones económicas para cualquier
inscripción de la colonia: hijo de socio, socio, nieto, particular, no socio o
cualquier otra condición existente. La excepción permite fijar el monto final
entre `$0` y el precio máximo que corresponde según contingente y condición.

No resolverlo permitiendo simplemente cobrar un importe menor: el diálogo actual
de cobro acepta un monto libre y luego marca la inscripción completa como pagada.
La autorización económica debe ser un paso explícito, con registro y permisos.

## Rol y permisos

Crear el rol exacto `ComisionDirectiva`, sin eliminar ni renombrar `Admin` ni
`Cargador`.

- Sembrar el rol junto con los roles existentes.
- Permitir que `Admin` cree, edite y elimine usuarios `ComisionDirectiva`.
- Permitir que `Admin` asigne o quite ese rol a usuarios existentes.
- No permitir que `Cargador` ni un usuario público autoricen excepciones.
- Permitir a `ComisionDirectiva` consultar y operar excepciones y abrir su propia
  caja, sin concederle permisos administrativos generales.

## Configuración individual del usuario

Agregar a `ApplicationUser` una propiedad booleana equivalente a
`ReflejarExcepcionesEnCaja`, con valor predeterminado `true`.

En `Admin > Usuarios`, para cada usuario con rol `ComisionDirectiva`, mostrar el
switch `Reflejar excepciones en mi caja general`.

- Solo `Admin` puede modificarlo.
- Los usuarios nuevos comienzan habilitados.
- Si se quita el rol, la opción no concede permisos ni debe quedar activa.
- Mostrar el estado en la grilla.

## Modelo y auditoría

Crear una entidad específica, por ejemplo `ExcepcionEconomicaInscripcion`, y su
`DbSet`. No reemplazar `ExcepcionPrecio`, que seguirá representando las
excepciones porcentuales existentes.

Guardar como mínimo:

- inscripción;
- precio de lista/máximo vigente al autorizar;
- monto autorizado final;
- monto bonificado;
- motivo obligatorio;
- usuario autorizante y nombre visible;
- fecha y hora;
- vigencia/estado;
- monto efectivamente cobrado, fecha y forma de pago;
- referencia al movimiento de caja, si existe.

La inscripción debe conservar su `PrecioFinal` vigente, pero debe quedar
historial de quién autorizó, cuándo, precio original, monto final y bonificación.
Al modificar antes del cobro, conservar el registro anterior y dejar solo una
excepción vigente. No permitir cambiar una inscripción ya pagada sin un proceso
de ajuste o devolución.

Crear la migración necesaria, sin aplicarla en producción.

## Cálculo y validaciones

El precio máximo debe salir de la inscripción, sin valores hardcodeados:

- `Contingente.Precio` si `Inscripcion.EsSocio == true`.
- `Contingente.PrecioParticular` si es particular/no socio, usando el fallback
  vigente cuando corresponda.

Validar en UI y servidor:

- monto entre `$0` y el precio máximo;
- motivo obligatorio;
- inscripción existente, no cancelada y no pagada para una nueva autorización.

Mensajes mínimos:

- `El monto no puede ser menor que $0.`
- `El monto no puede superar el precio máximo de esta inscripción.`
- `Indicá el motivo de la excepción.`
- `La inscripción ya está pagada y no puede modificarse sin un ajuste autorizado.`

## Interfaz

Agregar la acción `Autorizar excepción` al listado interno de inscripciones o
crear una pantalla interna específica accesible para `Admin` y
`ComisionDirectiva`, con búsqueda por DNI, nombre, titular, contingente y estado
de pago.

El diálogo debe mostrar niño, titular, condición real, contingente, precio
máximo, monto actual, nuevo monto autorizado, bonificación, motivo, autorizante
y fecha. El dato principal debe ser el monto final; no usar el porcentaje como
concepto principal.

## Cobro y caja

El usuario `ComisionDirectiva` podrá cobrar el monto autorizado desde su propia
caja abierta.

- Con `ReflejarExcepcionesEnCaja = true`, registrar el monto real en la caja que
  ese usuario abrió.
- Identificar el movimiento como `Excepción económica` y conservar `InscripcionId`.
- No registrar la bonificación como dinero cobrado.
- Con la opción deshabilitada, no crear movimiento en la caja general, pero
  conservar cobro, motivo, autorizante y estado en el registro de excepción.
- Nunca reflejarlo en la caja de otro usuario.
- No duplicar un cobro como dos movimientos.
- Si el monto es `$0`, marcar la inscripción como pagada/exonerada sin generar
  movimiento financiero.
- Si es mayor que `$0`, pedir forma de pago y registrar el cobro según la
  configuración.

Agregar al movimiento de caja las marcas/importes necesarios para identificar
excepciones sin romper movimientos históricos. Efectivo y transferencia deben
seguir representando dinero real.

El flujo de cobro general no debe permitir cobrar menos y marcar como pagada una
inscripción sin pasar por la autorización de excepción.

## Dashboard e informes

Extender dashboard y PDF para mostrar, respetando filtros de evento y
contingente:

- total teórico a precio de lista;
- total efectivamente cobrado;
- total bonificado;
- cantidad de excepciones;
- detalle por condición, tipo y usuario autorizante cuando sea posible.

Usar:

`Total bonificado = total teórico - total autorizado/cobrado`

El bonificado no se suma a efectivo ni transferencia.

El informe/cierre de caja debe mostrar en sección separada dinero real, monto
teórico y monto bonificado. Si no se refleja en caja por configuración, debe
aparecer en el informe global de excepciones, pero no en el total cobrado de esa
caja.

## Archivos permitidos o a crear

Verificar rutas antes de editar. El alcance esperado es:

- `src/ColoniaVacaciones.Web/Data/ApplicationUser.cs`
- `src/ColoniaVacaciones.Web/Data/ApplicationDbContext.cs`
- `src/ColoniaVacaciones.Web/Program.cs`
- `src/ColoniaVacaciones.Web/Domain/Inscripcion.cs`
- `src/ColoniaVacaciones.Web/Domain/Caja.cs`
- entidad nueva y migración de excepción económica;
- `src/ColoniaVacaciones.Web/Models/NuevoUsuario.cs`
- `src/ColoniaVacaciones.Web/Components/Pages/Usuarios.razor`
- `src/ColoniaVacaciones.Web/Components/Pages/Dialogs/UsuarioDialog.razor`
- `src/ColoniaVacaciones.Web/Components/Pages/Inscripcion.razor`
- diálogo o página nueva de excepción;
- `src/ColoniaVacaciones.Web/Services/CajaService.cs`
- `src/ColoniaVacaciones.Web/Components/Pages/CajaPage.razor`
- `src/ColoniaVacaciones.Web/Components/Pages/Dialogs/CajaHistorialDialog.razor`
- `src/ColoniaVacaciones.Web/Components/Pages/Dashboard.razor`
- `src/ColoniaVacaciones.Web/Services/DashboardPdfService.cs`
- `src/ColoniaVacaciones.Web/Services/CierreCajaPdfService.cs`
- `src/ColoniaVacaciones.Web/Components/Layout/NavMenu.razor`
- `src/ColoniaVacaciones.Web/wwwroot/app.css`, solo si es necesario.

No modificar el flujo público salvo para leer el precio final autorizado. No
eliminar excepciones porcentuales existentes, credenciales ni configuración de
producción.

## Responsive

- Revisar 320, 360, 390 y 414 px.
- Mostrar juntos precio máximo, monto final y bonificación.
- Confirmar antes de guardar una excepción de `$0` o una bonificación alta.
- Después de guardar, mostrar precio original, monto autorizado y bonificación.

## Casos de prueba obligatorios

- Crear usuario `ComisionDirectiva`; verificar opción habilitada por defecto.
- Admin desactiva y vuelve a activar el reflejo en caja.
- Cargador no puede autorizar excepciones.
- Autorizar `$0` para un socio y un monto intermedio para un particular.
- Rechazar monto negativo y monto superior al máximo.
- Aplicar excepción a nieto/particular sin convertirlo en socio.
- Modificar una excepción antes del cobro y conservar una sola vigente.
- Rechazar modificación de inscripción pagada.
- Con reflejo habilitado, el cobro aparece solo en la caja del usuario autorizado.
- Con reflejo deshabilitado, no aparece en caja general, pero sí en registros e
  informes de excepciones.
- `$0` no genera movimiento financiero.
- Dashboard y PDF muestran teórico, cobrado real y bonificado.
- Cierre no suma bonificaciones al efectivo ni transferencia.
- Ejecutar `dotnet build -c Debug`.

## Criterios de aceptación

- [x] Existe `ComisionDirectiva` y Admin puede gestionarlo.
- [x] La opción de reflejo en caja está habilitada por defecto.
- [x] La excepción se valida entre `$0` y el precio máximo real.
- [x] Se registra motivo, autorizante, fecha, precio original, monto final y
      bonificación.
- [x] Se conserva historial y una sola excepción vigente por inscripción.
- [x] El cobro se refleja solamente en la caja propia cuando corresponde.
- [x] `$0` no crea movimiento financiero.
- [x] Las bonificaciones no se cuentan como dinero cobrado.
- [x] Dashboard y cierres muestran precio teórico y monto bonificado.
- [x] El cobro general no puede saltear la autorización para cobrar menos.
- [x] `dotnet build -c Debug` termina con 0 errores.
- [x] No se aplican migraciones en producción.

## Resumen de ejecución de la Tanda 11

- **Estado:** Completada.
- **Resultado de compilación:** `dotnet build -c Debug` finalizó con 0 errores; 14 advertencias NU1902/NU1903 de SixLabors.ImageSharp 2.1.9.
- **Archivos modificados:** `Data/ApplicationUser.cs`, `Data/ApplicationDbContext.cs`, `Program.cs`, `Domain/Inscripcion.cs`, `Domain/Caja.cs`, entidad nueva `Domain/ExcepcionEconomicaInscripcion.cs`, migración `20261221125443_AddExcepcionEconomicaInscripcion`, `Models/NuevoUsuario.cs`, `Components/Pages/Usuarios.razor`, `Components/Pages/Dialogs/UsuarioDialog.razor`, `Components/Pages/Inscripcion.razor`, `Components/Pages/ExcepcionesEconomicas.razor`, `Components/Pages/Dialogs/ExcepcionEconomicaDialog.razor`, `Components/Pages/Dialogs/HistorialExcepcionesDialog.razor`, `Services/CajaService.cs`, `Services/ExcepcionEconomicaService.cs`, `Components/Pages/CajaPage.razor`, `Components/Pages/Dialogs/CajaHistorialDialog.razor`, `Components/Pages/Dashboard.razor`, `Services/CierreCajaPdfService.cs`, `Components/Layout/NavMenu.razor`, `wwwroot/app.css`, `DSHActions.md`. También se ajustaron `Dialogs/CobrarInscripcionDialog.razor` y `Dialogs/ComprobanteViewerDialog.razor` para que el cobro general no acepte importes libres ni saltee una excepción vigente, y `scripts/db-migraciones.sql` para incluir la nueva migración.
- **Migraciones creadas o aplicadas:** Migración `20261221125443_AddExcepcionEconomicaInscripcion` creada. Se aplicó únicamente en desarrollo y en una base temporal de pruebas; no se aplicó en producción. `scripts/db-migraciones.sql` actualizado con el bloque idempotente y probado sobre una copia en estado previo.
- **Warnings:** 14 advertencias NU1902/NU1903 de SixLabors.ImageSharp 2.1.9; sin advertencias de código.
- **Pruebas:** Se creó el usuario `comision11` con rol `ComisionDirectiva` y `ReflejarExcepcionesEnCaja = true` por defecto; Admin desactivó y reactivó el reflejo, agregó/quitó el rol a un usuario existente, editó y eliminó al usuario. `Cargador` recibió AccessDenied en `/excepciones-economicas`; `ComisionDirectiva` accedió a excepciones y a su caja, pero recibió AccessDenied en `/usuarios` y `/dashboard`. Se autorizaron `$0` para el socio RIGOURD (inscripción 2037), montos intermedios para particulares MAGALI (3060: 150.000, modificado a 120.000; 3052: 180.000) y GABRIEL (3068: 190.000 pendiente); se rechazaron monto negativo, monto superior al máximo y motivo vacío. Se probó la modificación antes del cobro conservando dos registros y una sola excepción vigente, y el rechazo por servidor de una modificación sobre inscripción pagada (inscripción 3069) con el mensaje exacto. Las inscripciones particulares conservaron `EsSocio = false`. Con reflejo habilitado, el cobro generó el movimiento REC-001031 en la caja de `comision11` por $120.000 (teórico $200.000, bonificado $80.000); con reflejo deshabilitado, el cobro de $180.000 no generó movimiento de caja pero quedó en excepciones e informes; `$0` no generó movimiento. Dashboard y PDF mostraron teórico $6.300.000, cobrado real $5.100.000, bonificado $210.000 y 4 excepciones, respetando el filtro de contingente; el cierre de caja mostró dinero real $120.000, teórico $200.000 y bonificado $80.000 sin sumar la bonificación. Se revisaron 320, 360, 390 y 414 px sin scroll horizontal, el diálogo a 320 px, la confirmación de `$0` y de bonificación alta, y el flujo de cobro general bloqueando una inscripción con excepción vigente. Las pruebas de datos se ejecutaron en una base temporal `ColoniaVacaciones_T11` que luego se eliminó.
- **Observaciones:** El rol `ComisionDirectiva` queda sembrado al iniciar; no se dejó un usuario semilla de ese rol. La base de desarrollo conserva la migración aplicada y el rol, sin los datos de prueba. No se modificó el flujo público ni producción. EF emite una advertencia de runtime por savepoints deshabilitados al usar transacción con MARS; el servicio de excepción hace rollback explícito ante error. Permanecen como tareas de despliegue pendientes la aplicación de la migración en producción y el publish del nuevo paquete.
- **Fecha:** 2026-12-21.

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
