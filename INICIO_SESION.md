# INICIO DE SESIÓN — Colonia de Vacaciones 2027

Este archivo es el **punto de entrada** para retomar el trabajo en una sesión nueva.
No hace falta reconstruir el historial de conversación: leer estos archivos en orden.

Preparado: **2026-12-17**.
Repositorio local: `C:\Proyectos\Colonia de Vacaciones`.
Rama de trabajo: **`rediseno`**.
Último commit de código: **`01d7058`** (la documentación de este handoff se agregó en un commit posterior).

## Lectura recomendada, en este orden

1. **`INICIO_SESION.md`** — este archivo.
2. **`CONTEXTO.md`** — estado del sistema, stack, base de datos, credenciales, funcionalidades, reglas de negocio, migraciones, datos de prueba y gotchas.
3. **`BITACORA.md`** — tablero de tareas e historial; las filas 149–164 y el tramo 2026-12-16/17 concentran lo último.
4. **`InstruccionesGPT.md`** — rol, prioridades de producto y reglas de coordinación.
5. **`DSHActions.md`** — cola de tareas del próximo objetivo. **Está sin ejecutar**: las tareas siguen desmarcadas.
6. **`PUBLICACION.md`** y **`scripts/README-PUBLICACION.md`** — solo si se va a publicar en producción.

## Estado actual

- La app de desarrollo se ejecuta en **Development** y responde en `http://localhost:5032`.
- La **producción** (`https://colonia.secsantiago.com.ar`) sigue con la versión publicada el **2026-12-14**. Los cambios de la rama `rediseno` **no están publicados**: faltan las migraciones 25–28 y los cambios de UI de los últimos días.
- La app debe iniciarse con `ASPNETCORE_ENVIRONMENT=Development`; si se ejecuta desde el código fuente en Production, no cargan los assets de MudBlazor.
- El bloque de trabajo reciente incluyó:
  - Recibo y cierre de caja térmicos de 72 mm de ancho útil (papel de 80 mm), logo +30 %, letras más grandes y sombreado visible.
  - Importes sin cortes de línea y tablas sin scroll horizontal desde 1024 px.
  - Reimpresión del recibo PDF desde el historial de cajas.
  - Formulario público de particulares simplificado para celular: titular con 6 campos visibles, teléfonos unificados, ficha del niño más simple, un único par Anterior/Siguiente y modal de faltantes con icono y botón para volver a la sección.
  - Aviso al intentar firmar sin trazo.
  - Encabezado de inscripción particular compacto y claro: **Tutor: Socio activo / Niño: Particular**.
- **Próximo objetivo pendiente:** implementar lo indicado en **`DSHActions.md`** (flujo público que permita inscribir en una misma solicitud hijos socios, nietos y otros particulares, con condición individual). No está iniciado.

## Prueba rápida: autorización de edad para Admin

En la base de desarrollo (legacy `Sindicato`, sin inscripción 2027):

- **1º contingente (04/01/2027–15/01/2027):**
  - Niño: **OLIVERA SALOMON, GABRIEL DE MARIA**
  - DNI: **59641722**
  - Nacimiento: **05/01/2023**
  - Padre/tutor: SALOMON, CAROLINA SOLEDAD — DNI 30627226 — socio activo N° 17274
  - Tiene 3 años al inicio del contingente y cumple 4 el 05/01/2027.
- **2º contingente (18/01/2027–29/01/2027):**
  - Niña: CARRILLO, NICOL AITANA — DNI 59639996 — nacida 19/01/2023
  - Padre: CARRILLO, JOSE ANGEL — DNI 31305131 — socio activo N° 13833

Pasos en desarrollo:

1. Iniciar sesión como `admin` (o `cargador` según el caso).
2. Ir a `/inscripcion` → solapa **Socios (DNI del niño)** → buscar **59641722** → **Inscribir** → **1º contingente**.
3. Con Admin aparece **“Requiere autorización”** y el botón **Autorizar esta excepción**. Si la solicitud la hizo un Cargador, Admin la ve en la solapa **Autorizaciones de edad (N)** y puede **Autorizar** o **Rechazar**.

Importante: **`/inscripcion-colonia/particular?dni=...` es el formulario público de particulares**, no la pantalla de autorización de edad. El niño 59641722 es hijo de una socia activa y se inscribe por el flujo **socio** interno.

## Comandos

```powershell
cd "C:\Proyectos\Colonia de Vacaciones\src\ColoniaVacaciones.Web"
$env:ASPNETCORE_ENVIRONMENT='Development'
dotnet run --no-launch-profile --urls "http://0.0.0.0:5032"
```

Compilar:

```powershell
cd "C:\Proyectos\Colonia de Vacaciones\src\ColoniaVacaciones.Web"
dotnet build -c Debug
```

## Reglas para la próxima sesión

- No cambiar datos, credenciales ni configuración de **producción** sin autorización explícita.
- No marcar tareas de `DSHActions.md` como hechas sin ejecutarlas y compilar.
- Antes de tocar código, leer `CONTEXTO.md` y el estado de `DSHActions.md`.
- Para publicar, seguir `PUBLICACION.md`; la producción actual está desactualizada.

## Frase sugerida para la nueva sesión

> Leé primero `C:\Proyectos\Colonia de Vacaciones\INICIO_SESION.md` y después los archivos que indica, en ese orden. Continuá desde el estado actual; no publiques en producción sin que te lo pida. La próxima tarea es la de `DSHActions.md`.
