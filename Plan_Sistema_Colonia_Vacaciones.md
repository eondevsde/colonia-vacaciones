# Plan — Sistema de Inscripción para la Colonia de Vacaciones (Sindicato)

> **Fecha del plan:** 2026-11-19
> **Destinatario:** Administración del Sindicato / Área de la Colonia de Vacaciones
> **Alcance:** Documento de plan completo (arquitectura, modelo de datos, módulos, pantallas y fases de construcción).

---

## 1. Objetivo

Construir una aplicación web para gestionar la **inscripción a la Colonia de Vacaciones** del Sindicato, con los siguientes objetivos centrales:

1. **Evento configurable por año** (en este caso, contingencia 2027): aceptar o no particulares, cantidad de contingencias y cupo máximo por contingente.
2. **Inscripción de niños** que provienen de dos fuentes:
   - **Socios:** datos leídos de la tabla `fotos_.socflia` de la base `sindicato` (con foto).
   - **Particulares (no socios):** desde una base propia reutilizable entre contingentes.
3. **Transporte en minibús**, con asignación de niños por barrio/zona.
4. **Datos de salud y observaciones** por niño (enfermedades, alergias, medicación, etc.).
5. **Excepciones de precio** para ciertos usuarios (hasta el 100% de descuento).
6. **Panel de configuración** que deje parametrizar todo lo anterior sin tocar código.

---

## 2. Decisiones confirmadas

| Tema | Decisión |
|---|---|
| Tecnología | .NET (C#) + SQL Server + **MudBlazor** + **Entity Framework Core** |
| Base de datos existente | `sindicato` dentro del servidor `DIEGOHP` (desarrollo), tabla `fotos_.socflia` |
| Plataforma | Aplicación **web en internet**, publicada como subdominio de `secsantiago.com.ar` |
| Hosting | **Servidor propio con IP pública + IIS ya funcionando** (15.º subdominio). Se desarrolla en local y luego se publica a producción |
| Dispositivos | Debe funcionar **en modo celular** (diseño responsive con MudBlazor) |
| Primera entrega | Documento de plan completo |

**Recomendación de versión:** .NET 8 (LTS) o .NET 9, **Blazor Web App** (modo interactivo Server o WebAssembly) con **MudBlazor** para los componentes visuales y **EF Core** para el acceso a datos. Para usuarios y roles, **ASP.NET Core Identity**.

---

## 3. Arquitectura general

```
┌──────────────────────────────────────────────────────────────┐
│  Usuarios del Sindicato (navegador web)                       │
└───────────────────────────┬──────────────────────────────────┘
                            │ HTTPS
┌───────────────────────────▼──────────────────────────────────┐
│  Aplicación Web (Blazor + MudBlazor)                          │
│   - Login / Roles (Identity)                                  │
│   - Panel Configuración   - Inscripción   - Transporte        │
│   - ABMs (Particulares, Enfermedades, Barrios, Minibús, ...)  │
└───────────────┬───────────────────────────────┬──────────────┘
                │ EF Core (DbContext)           │ EF Core (DbContext)
                │                              │   solo lectura
┌───────────────▼───────────────┐   ┌──────────▼───────────────┐
│  BD propia: ColoniaVacaciones  │   │  BD existente: sindicato  │
│  (tablas nuevas)               │   │  (fotos_.socflia, socios) │
└───────────────────────────────┘   └──────────────────────────┘
```

### 3.1. Dos bases de datos, responsabilidades claras

- **`ColoniaVacaciones` (nueva, propia del sistema):** todo lo nuevo — configuración del evento, contingencias, inscripciones, particulares, enfermedades, barrios, transporte, asignaciones, excepciones de precio, usuarios.
- **`sindicato` (existente, de solo lectura):** únicamente para leer los hijos de los socios desde `fotos_.socflia` (y la foto). **Nunca se escribe** en la base del sindicato desde esta app.

> **Regla de oro:** el sistema nuevo no modifica la base `sindicato`. Los datos que necesite se **leen** (o se copian en el momento de la inscripción) y todo lo propio vive en `ColoniaVacaciones`.

### 3.2. Hosting y conectividad (decisión confirmada)

**Se usa servidor propio** con IP pública y un **IIS ya funcionando**, publicando la app como el **15.º subdominio de `secsantiago.com.ar`**. Flujo de trabajo:

1. Se desarrolla **en local** como si nada (el proyecto apunta al SQL de desarrollo `DIEGOHP`).
2. Se publica a **producción** en IIS bajo el subdominio correspondiente.

**Conectividad a la base:** como la app y el SQL Server conviven en la red/servidor del Sindicato, **la conexión a `sindicato` es directa** (cadena de conexión a SQL Server). No hace falta VPN ni replicación: la app lee `fotos_.socflia` en el mismo entorno.

**Configuración por entorno:** en desarrollo la base se llama `sindicato` en `DIEGOHP`; en producción la cadena debe apuntar a la base real del servidor productivo. Esto se resuelve con `appsettings.Development.json` / `appsettings.Production.json`, sin tocar código.

### 3.3. Requisito móvil (celular)

El sistema **debe usarse desde celular**. MudBlazor es responsive por defecto, así que la base está cubierta, pero hay que diseñar pensando en pantallas chicas:

- **Listas y tablas:** columnas adaptativas (se ocultan las menos importantes en pantalla chica) o vistas tipo tarjeta/listado.
- **Ventana de asignación niño→minibús:** modo móvil simplificado (listas con botones "Asignar"/"Quitar" en lugar de arrastrar).
- **Formularios:** de una columna en móvil y varias en escritorio.
- **Controles táctiles** grandes y accesibles para operar durante el ingreso de niños.

### 3.4. Relevamiento confirmado: esquema real de `sindicato` (Fase 0)

Conexión verificada con **autenticación de Windows** (`DIEGOHP\drop1`), sin necesidad de la contraseña de `sqladmin`. El esquema real (base `Sindicato`) es:

| Tabla | Rol | Filas | Columnas clave |
|---|---|---|---|
| `fotos_.maesoc` | **Socios** (titulares) | 27.924 | `MAESOC_CUIL` (float) / `MAESOC_CUIL_STR`, `MAESOC_APELLIDO`, `MAESOC_NOMBRE`, `MAESOC_TEL`, `MAESOC_TELCEL`, `MAESOC_FECHANAC`, `MAESOC_TIPODOC`, `MAESOC_NRODOC`, `MAESOC_SEXO`, domicilio (`MAESOC_BARRIO`, `MAESOC_CALLE`, `MAESOC_NROCALLE`, `MAESOC_PISO`, `MAESOC_DTO`, `MAESOC_CODPOS`) |
| `fotos_.socflia` | **Vínculo** socio → familiar | 15.978 | `SOCFLIA_CUIL` (float) / `CUIL_STR`, `SOCFLIA_CODFLIAR`, `SOCFLIA_ESTADO`, `SOCFLIA_PARENT` |
| `fotos_.maeflia` | **Familiares** (hijos/cónyuges) | 15.978 | `MAEFLIA_CODFLIAR`, `MAEFLIA_NRODOC`, `MAEFLIA_TIPODOC`, `MAEFLIA_APELLIDO`, `MAEFLIA_NOMBRE`, `MAEFLIA_FECNAC`, `MAEFLIA_SEXO`, `MAEFLIA_DISCAPAC`, `MAEFLIA_ESTUDIA`, `MAEFLIA_OBSERV` |

**Relación (join):**

```
maesoc.MAESOC_CUIL         =  socflia.SOCFLIA_CUIL          (socio)
socflia.SOCFLIA_CODFLIAR   =  maeflia.MAEFLIA_CODFLIAR       (familiar / hijo)
```

**Conclusiones importantes:**

1. **`socflia` NO trae la foto ni los nombres del niño**: es solo el vínculo. Los datos del niño están en `maeflia`; los del socio en `maesoc`.
2. **La foto NO está en la base** (no hay columna `image`/`varbinary` para socios/familia). Se obtiene de un **file server por URL** (ver sección 3.5): `titulares_{CUIL}.png` para socios y `Beneficiarios_{codFamiliar}.png` para hijos, con respaldo local en `App_Data\fotos`. El sistema de carnet (`carnet.Credencial.FotoKey`) está vacío (0 filas), así que no es la fuente.
3. **`maeflia` incluye cónyuges y otros familiares**, no solo niños. `SOCFLIA_PARENT` indica el parentesco: **`2` = hijo** (≈5.460 menores de 18), `3`/`4` = otros menores a cargo (nieto/dependiente), `1` = cónyuge, `5`/`6` = otros con fecha placeholder. Para la Colonia: `SOCFLIA_ESTADO = 1` (activo) + `SOCFLIA_PARENT IN (2,3,4)` + filtro por edad (`MAEFLIA_FECNAC`).
4. **Join por `float` (CUIL) funciona** (los CUIL de 11 dígitos son exactos), pero conviene usar las versiones string `CUIL_STR` / `MAESOC_CUIL_STR` para evitar ambigüedades.
5. El domicilio y los teléfonos del socio están en `maesoc` (un teléfono + un celular), no separados por padre/madre.

### 3.5. Obtención de fotos (confirmado)

Las fotos **no están en SQL**: vienen de una carpeta vía URL, con dos orígenes y el siguiente orden de búsqueda (replicado del `FotoService.cs` de SIGESWEB):

1. **Local primero** (lo que sube la sede): `{Carnet:FotosRuta}\titulares\{CUIL}.jpg` o `...\beneficiarios\{codFamiliar}.jpg`.
2. **File server** si no hay local: `{Carnet:FotosUrl}titulares_{CUIL}.png` o `Beneficiarios_{codFamiliar}.png`.

| Concepto | Valor |
|---|---|
| URL base (`Carnet:FotosUrl`) | `https://fileserver.secsantiago.com.ar/api/v1/download/` |
| Carpeta local (`Carnet:FotosRuta`) | dev: `C:\Proyectos\SIGESWEB\App_Data\fotos` · prod: `C:\SIGESWEB\App_Data\fotos` |
| Foto del **socio (titular)** | `titulares_{CUIL}.png` (CUIL solo dígitos) |
| Foto del **hijo (beneficiario)** | `Beneficiarios_{codFamiliar}.png` → **`codFamiliar = maeflia.MAEFLIA_CODFLIAR`** |

**Verificado en vivo:** ambas URLs responden **HTTP 200** y devuelven contenido **BMP** (magic `42 4D` = "BM", ~280–305 KB) aunque el nombre diga `.png`.

**Conversión y caché (necesario para web/móvil):** el BMP se convierte a **JPEG 320×320** (recorte al centro, calidad 82) con SixLabors.ImageSharp, y se cachea en memoria 12 h (máx. 3.000 fotos). Sin conversión, iOS/Chrome pueden no mostrar el BMP.

**En pantalla se muestran AMBAS fotos:** la del **hijo (beneficiario)** y la del **socio (titular)**, para reconocer tanto al menor como al adulto que lo retira.

**Estrategia para el nuevo sistema:** replicar la lógica de `FotoService` dentro de la app de la Colonia (local → file server → convertir → cachear), de modo autocontenido, sin depender de la API de SIGESWEB. (Alternativa: consumir `/api/carnet/mi-ficha/foto/{codFamiliar}` de SIGESWEB, pero acopla y agrega autenticación.)

---

## 4. Modelo de datos (entidades y relaciones)

Todas las tablas nuevas viven en `ColoniaVacaciones`. Convención: columnas de auditoría (`CreadoPor`, `CreadoEn`, `ModificadoPor`, `ModificadoEn`) en las tablas principales.

### 4.1. Entidades principales

| Entidad | Propósito | Campos clave |
|---|---|---|
| `Evento` | Configuración del año/contingencia | `Anio` (2027), `AceptaParticulares`, `CantidadContingentes`, `FechaApertura`, `FechaCierre`, `Estado` |
| `Contingente` | Cada turno/contingente del evento | `Numero/Nombre`, `FechaInicio`, `FechaFin`, `CupoMaximo`, `Estado` |
| `ExcepcionPrecio` | Rebaja de precio para ciertos usuarios | `PorcentajeDescuento` (0–100), `Motivo`, vínculo a socio o particular |
| `Particular` | No socios (padres/tutores/familias) reutilizables | `Apellido`, `Nombre`, `TipoDoc`, `NumDoc`, `Domicilio`, teléfonos, `Estado` |
| `Nino` | El menor inscripto (socio o particular) | `Origen` (Socio/Particular), legajo o ParticularId, `Apellido`, `Nombre`, `NumDoc`, `FechaNacimiento`, `Foto`, condiciones de salud |
| `Inscripcion` | La inscripción concreta de un niño en un contingente | `EventoId`, `ContingenteId`, `NinoId`, `EsSocio`, `PrecioFinal`, `Estado`, observaciones del momento |
| `Enfermedad` | ABM de enfermedades infantiles | `Nombre`, `Descripcion`, `Activo` |
| `NinoEnfermedad` | Relación niño ↔ enfermedad | `NinoId`, `EnfermedadId`, `Observaciones` |
| `Barrio` | ABM de barrios | `Nombre`, `Zona`, `Activo` |
| `Domicilio` | Dirección parametrizada | `BarrioId`, `Calle`, `Numero`, `Manzana`, `Lote`, `Piso`, `Dpto`, `Edificio` |
| `Minibus` | Transporte (ABM) | `Patente`, `Marca`, `Modelo`, `Capacidad`, `ChoferId`, `AyudanteId` |
| `PersonalTransporte` | Chofer y ayudante (misma tabla, por rol) | `Rol` (Chofer/Ayudante), `DNI`, `Apellido`, `Nombre`, `TelefonoCelular` |
| `UsuarioSistema` | Usuarios/roles del panel (Identity) | Login, roles (Admin, Operador, Transporte) |

### 4.2. Diagrama entidad-relación (resumen)

```mermaid
erDiagram
    EVENTO ||--o{ CONTINGENTE : "tiene"
    EVENTO ||--o{ EXCEPCION_PRECIO : "define"
    EVENTO ||--o{ INSCRIPCION : "recibe"
    CONTINGENTE ||--o{ INSCRIPCION : "contiene"
    EXCEPCION_PRECIO }o--o| PARTICULAR : "aplica a"
    PARTICULAR ||--o{ NINO : "inscribe"
    PARTICULAR ||--|| DOMICILIO : "vive en"
    DOMICILIO }o--|| BARRIO : "pertenece a"
    NINO ||--o{ INSCRIPCION : "se inscribe en"
    NINO ||--o{ NINO_ENFERMEDAD : "padece"
    ENFERMEDAD ||--o{ NINO_ENFERMEDAD : "clasifica"
    INSCRIPCION }o--|| MINIBUS : "asignada a"
    MINIBUS }o--|| PERSONAL_TRANSPORTE : "chofer"
    MINIBUS }o--o| PERSONAL_TRANSPORTE : "ayudante"
```

> Nota: `NINO` de origen **socio** referencia (solo lectura) al hijo en `maeflia` (vía `socflia.SOCFLIA_CODFLIAR`) y al socio en `maesoc` (vía `socflia.SOCFLIA_CUIL`); no es una FK física a la base del sindicato.

---

## 5. Módulos funcionales y pantallas

Mapeo directo de cada requisito a un módulo del sistema.

### Módulo 1 — Panel de Configuración del Evento
**Requisitos 1, 2, 3, 4, 5**

- Pantalla **"Evento"** con: año (2027), si acepta particulares (sí/no), cantidad de contingencias.
- Pantalla **"Contingencias"**: alta/baja/edición de cada contingente, con fecha y **cupo máximo**.
- Pantalla **"Excepciones de precio"**: cargar un usuario (socio por legajo o particular), porcentaje de descuento (p. ej. 100% = totalidad), motivo y vigencia.
- Reglas: al calcular el cupo ocupado se descuentan los anulados; el sistema no deja superar el `CupoMaximo`.

### Módulo 2 — Base de Inscriptos Particulares (ABM)
**Requisito 6**

- CRUD de particulares (no socios): datos personales, DNI, domicilio, teléfonos (padre/madre/otro), foto si aplica.
- **Reutilizable:** un particular cargado en 2027 queda disponible para futuras contingencias (con baja lógica, nunca se borra el histórico).

### Módulo 3 — Enfermedades Infantiles (ABM)
**Requisito 7**

- CRUD de enfermedades con nombre y descripción, con alta/baja lógica. Se asocian a cada niño (muchos a muchos) con observaciones por caso.

### Módulo 4 — Domicilio parametrizado
**Requisitos 8, 8.1, 8.2, 8.3**

- ABM **Barrios** (con zona opcional para agrupar transporte).
- Domicilio completo: **calle, número, manzana, lote, piso, dpto, edificio** + barrio.
- Teléfonos estructurados: **padre, madre, otro** (con nombre de contacto para "otro").
- Este detalle es clave porque **el retiro se hace desde el domicilio**.

### Módulo 5 — Observaciones / condiciones del niño
**Requisito 9, 9.1**

Dos niveles:
- **Persistentes (en `Nino`):** no sabe nadar, alergias, enfermedades crónicas.
- **Del momento (en `Inscripcion`):** está medicado (+ indicaciones), está lastimado (+ detalle), indicaciones para ese contingente.

Se presentan como campos con **checkboxes** + texto libre, y se imprimen en la ficha del niño y en la planilla del minibús (visibles para chofer/ayudante).

### Módulo 6 — Transporte (ABM)
**Requisito 10**

- ABM **Minibús**: patente, marca, modelo, capacidad.
- ABM **Chofer** y **Ayudante**: DNI, apellido, nombre, teléfono celular (misma estructura, rol distinto).
- Asignación de chofer y ayudante a cada minibús.

### Módulo 7 — Ventana de Asignación de niños a minibús
**Requisitos 11, 12**

- Pantalla de asignación: se elige un minibús y se le asignan niños, **filtrados por barrio/zona** (cada minibús cubre varios niños de un barrio o zona).
- Vista de dos paneles: niños sin asignar ↔ niños asignados, con arrastre o botones.
- Control de **capacidad** del minibús (no superar la capacidad).
- Permite reasignar y registrar fecha/orden de subida.

### Módulo 8 — Lectura de niños desde `sindicato`
**Requisito 13**

- Servicio **solo lectura** que consulta el trío `maesoc` → `socflia` → `maeflia` para listar los hijos de un socio (apellido/nombre/documento/fecha de nacimiento) y **copiar** esos datos al inscribir (snapshot), sin escribir nunca en la base del sindicato.
- **Foto:** se obtiene por `codFamiliar` (= `maeflia.MAEFLIA_CODFLIAR`) con la lógica de la sección 3.5: local `beneficiarios\{codFamiliar}.jpg` → file server `Beneficiarios_{codFamiliar}.png` → convertir BMP a JPEG 320×320 → cachear.
- **Ambas fotos:** en las pantallas de inscripción se muestran **dos fotos**: la del **hijo (beneficiario)** por `codFamiliar`, y la del **socio titular** por `SOCFLIA_CUIL` → `titulares_{CUIL}.png`, para reconocer al niño y al adulto que lo retira.

### Módulo 9 — Reportes y listados
- Inscriptos por contingente (con cupos ocupados/disponibles y excepciones aplicadas).
- Planilla de transporte por minibús (chofer, ayudante, capacidad, niños, orden por barrio, observaciones de salud).
- Listado por barrio/zona.
- Ficha del niño (**foto del niño + foto del titular** + alergias + medicación + contacto de emergencia).

---

## 6. Reglas de negocio clave

1. **Cupo:** `CupoOcupado ≤ CupoMaximo`; las anulaciones liberan cupo.
2. **Excepción de precio:** solo aplica a usuarios cargados en `ExcepcionPrecio`; el precio final se calcula al inscribir y queda grabado.
3. **No duplicados:** un niño no puede estar dos veces activo en el mismo contingente.
4. **Particular reutilizable:** búsqueda por DNI antes de crear uno nuevo.
5. **Capacidad del minibús:** no asignar más niños que la capacidad; aviso si se supera.
6. **Datos de menores:** acceso por roles; solo usuarios autorizados ven salud/datos personales.

---

## 7. Seguridad y roles

- **Login** con ASP.NET Core Identity (usuarios y contraseñas).
- **Roles sugeridos:**
  - **Administrador:** configuración del evento, excepciones, ABMs completos, usuarios.
  - **Operador de Inscripción:** inscripción, particulares, observaciones, asignaciones.
  - **Transporte:** solo minibuses/choferes/ayudantes y planillas de transporte.
- **HTTPS obligatorio** (nube), auditoría de cambios en tablas sensibles.
- **Datos personales de menores:** cumplir Ley 25.326 (protección de datos personales, Argentina); minimizar datos visibles y exportaciones.

---

## 8. Fases de construcción (cronograma sugerido)

| Fase | Entregable | Contenido |
|---|---|---|
| **0. Relevamiento** | ✅ Hecho (ver sección 3.4) | Esquema real de `maesoc`/`socflia`/`maeflia`, autenticación Windows verificada; falta ubicar el almacén de fotos |
| **1. Fundación** | Proyecto base | Solución Blazor + MudBlazor + EF Core, dos DbContext, Identity/roles, migraciones, seed de barrios/enfermedades |
| **2. Configuración** | Panel de evento | Evento, contingencias (cupo), excepciones de precio |
| **3. Catálogos (ABM)** | ABMs completos | Particulares, enfermedades, barrios, minibús, chofer/ayudante |
| **4. Inscripción** | Alta de niños | Lectura `socflia` (socios) + particulares; observaciones y enfermedades |
| **5. Transporte** | Asignación | Ventana niño→minibús por barrio/zona, control de capacidad |
| **6. Cierre** | Producción | Reportes, pruebas integrales, carga inicial, publicación en IIS (subdominio), capacitación |

---

## 9. Decisiones: resueltas y pendientes

### 9.1. Resueltas (relevamiento Fase 0)

1. **Esquema real:** `socflia` es la tabla de **vínculo** (esquema `fotos_`); los datos del socio están en `maesoc` y los del hijo en `maeflia`. Join: `maesoc.MAESOC_CUIL = socflia.SOCFLIA_CUIL` y `socflia.SOCFLIA_CODFLIAR = maeflia.MAEFLIA_CODFLIAR` (ver sección 3.4).
2. **Datos del socio:** están en `maesoc` (teléfono + celular, y domicilio completo: barrio, calle, nro, piso, dto). No hay teléfono separado padre/madre: es un dato del socio titular.
3. **Conectividad:** servidor propio + IIS (15.º subdominio de `secsantiago.com.ar`), conexión directa al SQL Server. Autenticación de Windows verificada (`DIEGOHP\drop1`).

### 9.2. Pendientes a confirmar

1. ~~Fotos de los hijos~~ **RESUELTO:** carpeta local + file server por URL (ver sección 3.5). Foto del hijo por `codFamiliar = maeflia.MAEFLIA_CODFLIAR`.
2. ~~Semántica de `socflia`~~ **Determinado empíricamente:** `SOCFLIA_ESTADO=1` = activo; `SOCFLIA_PARENT=2` = hijo, `3`/`4` = otros menores a cargo, `1` = cónyuge. Resta confirmar los rótulos exactos con quien conoce el sistema legado.
3. **Precios:** ¿monto base por contingente? ¿Las excepciones son solo 100% o también parciales?
4. **Edad mínima/máxima** por contingente.
5. **¿Un niño puede anotarse a más de un contingente por año?**
6. **Roles y usuarios:** ¿quiénes administran y quiénes solo operan?
7. **Flota por contingente:** ¿cada contingente tiene su propia flota de minibuses, o la flota es compartida?

---

## 10. Próximo paso sugerido

Pasar a la **Fase 1 (fundación)**: el relevamiento de la base ya está hecho (sección 3.4). Quedan dos confirmaciones rápidas —dónde están las fotos de los hijos y la semántica de `SOCFLIA_ESTADO`/`SOCFLIA_PARENT`—, pero **no bloquean** el armado del proyecto base (responsive, listo para celular) con la base de datos nueva y el panel de configuración del evento.
