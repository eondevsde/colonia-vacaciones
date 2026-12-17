# Cola de ejecución para DeepSeek Harness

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

- [ ] **Paso 1 - Revisión técnica:** leer `CONTEXTO.md`, revisar el estado del
  repositorio y analizar las páginas y componentes actuales de inscripción
  pública antes de editar.

- [ ] **Paso 2 - Estructura de la experiencia:** definir e implementar una
  navegación mobile-first con una acción principal por pantalla, progreso
  visible, textos simples y mensajes claros de campos pendientes.

- [ ] **Paso 3 - Solicitud y niños:** permitir que una solicitud contenga uno o
  varios niños, con condición individual: hijo de socio o niño particular.
  Permitir explícitamente el caso de socio que inscribe hijos, nietos y otros
  niños particulares en la misma solicitud.

- [ ] **Paso 4 - Ficha individual:** organizar la ficha de cada niño por
  secciones claras: datos del niño, domicilio de retiro y transporte, contactos,
  salud y autorización/firma. No tratar el domicilio como un dato común de toda
  la familia.

- [ ] **Paso 5 - Domicilio y transporte:** mostrar una explicación visible de
  que el domicilio informado es donde el transporte buscará y dejará a ese
  niño. Permitir domicilios distintos para hermanos y mantener cada dirección,
  barrio, localidad, referencia y coordenadas asociadas al niño correcto.

- [ ] **Paso 6 - Resumen:** mostrar antes de confirmar, por cada niño, su
  condición, relación, domicilio de transporte, contingente, precio y estado de
  ficha/firma. Mostrar el total calculado y distinguir precio socio de precio
  particular.

- [ ] **Paso 7 - Validación responsive:** revisar el flujo en ancho de teléfono,
  evitar formularios saturados y confirmar que los controles principales sean
  fáciles de tocar y leer.

- [ ] **Paso 8 - Compilación:** ejecutar `dotnet build` desde el proyecto
  `src\ColoniaVacaciones.Web` y corregir todos los errores de compilación.

- [ ] **Paso 9 - Revisión final:** comprobar que no se hayan modificado datos,
  credenciales o configuración de producción fuera del alcance aprobado.

## Criterios de aceptación

- [ ] El usuario puede completar la inscripción desde un teléfono sin necesitar
  conocer previamente si debe elegir socio o particular.
- [ ] Un socio puede agregar en la misma solicitud un hijo socio, un nieto y un
  niño particular.
- [ ] Cada niño puede tener un domicilio de transporte diferente.
- [ ] Cada niño puede tener contactos, salud y firma independientes.
- [ ] El resumen muestra condición y precio por niño.
- [ ] La interfaz identifica claramente qué dato falta completar.
- [ ] No hay errores de compilación.

## Resumen de ejecución

- **Estado de compilación (`dotnet build`):** Pendiente
- **Archivos creados:** Pendiente
- **Archivos modificados:** Pendiente
- **Pruebas ejecutadas:** Pendiente
- **Warnings restantes:** Pendiente
- **Migraciones creadas o aplicadas:** Ninguna sin autorización explícita
- **Observaciones técnicas:** Pendiente

