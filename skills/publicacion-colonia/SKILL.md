---
name: publicacion-colonia
description: Publicar o actualizar la app Colonia de Vacaciones en IIS (ZIP autocontenido para servidor con .NET 10, conexiones SQL de producción 192.168.1.240,1430, base, evento 2027, certificado HTTPS y diagnóstico de 500.30). Usar al preparar una nueva versión o al tocar el servidor de producción.
---

# Publicación en producción — Colonia de Vacaciones

> **REGLA DE ORO — PRODUCCIÓN:** no publicar, migrar ni cambiar producción sin
> preguntar al usuario al menos **2 veces** (idealmente 3) y obtener
> confirmación explícita. Antes de confirmar, informar alcance, migraciones
> pendientes, backup, impacto y rollback. Primero preguntar, después trabajar.

## Datos de producción (referencia; última verificación 2026-12-14)

| Dato | Valor |
|---|---|
| URL | https://colonia.secsantiago.com.ar |
| IIS | sitio **30 "colonia"**, ruta física `C:\inetpub\colonia` |
| Binding | https 443 `colonia.secsantiago.com.ar`, certificado Let's Encrypt (win-acme) |
| SQL | `192.168.1.240,1430`, usuario `sqladmin`, clave `<clave>` |
| Bases | `ColoniaVacaciones` (app), `Sindicato` (legacy solo lectura) |
| Servidor | **.NET 10** únicamente → usar ZIP autocontenido |
| App Pool | "Sin código administrado" |

El proyecto de desarrollo apunta a `DIEGOHP` (Windows auth); **el publish pisa**
`appsettings.json` y `appsettings.Production.json` con la conexión de producción.

> T11/T12 están publicadas en producción desde el 2026-12-21; la migración de
> T11 está aplicada y el rol `ComisionDirectiva` quedó sembrado. Tanda 13 está
> pendiente de publicar.

## Publicar

```powershell
cd "C:\Proyectos\Colonia de Vacaciones"
powershell -ExecutionPolicy Bypass -File .\scripts\publicar.ps1 -Autocontenido
```

Genera `publish-colonia-autocontenido.zip` (subir este) y `publish-colonia.zip`
(necesita Hosting Bundle .NET 8). El publish incluye `_scripts\`, web.config con
`ASPNETCORE_ENVIRONMENT=Production` y forwarded headers, y conexiones de producción
en los dos appsettings.

## Base de datos

```powershell
# Esquema (crea la base si no existe; idempotente). Conectarse a master.
sqlcmd -S 192.168.1.240,1430 -U sqladmin -P '<clave>' -d master -i .\scripts\db-migraciones.sql

# Evento 2027 + contingencias (idempotente)
sqlcmd -S 192.168.1.240,1430 -U sqladmin -P '<clave>' -d ColoniaVacaciones -i .\scripts\evento-2027.sql

# Blanquear SOLO inscripciones (cambiar @Confirmar=1 antes)
sqlcmd -S 192.168.1.240,1430 -U sqladmin -P '<clave>' -d ColoniaVacaciones -i .\scripts\blanquear-inscripciones.sql
```

El script de esquema incluye las migraciones hasta T11 (29 en total); la
migración de T11 es `20261221125443_AddExcepcionEconomicaInscripcion`.

La app, al arrancar, siembra roles (`Admin`, `Cargador`, `ComisionDirectiva`) y
usuarios (`admin` / `Colonia2027!`, `cargador` / `Cargador2027!`), enfermedades,
tipos de excepción, grupos de edad y barrios si faltan. **Cambiar la clave de
admin en producción.**

## Subir la app

1. Detener el App Pool del sitio.
2. Borrar/reemplazar el contenido de la carpeta del sitio con el ZIP (debe quedar
   `web.config` en la raíz, no dentro de una subcarpeta).
3. Iniciar el App Pool.

## Certificado de un subdominio

Ver el skill `certificado-win-acme`: `wacs.exe` → `N` → número de sitio →
elegir el binding (solo si el binding HTTP con ese host ya existe en IIS) →
email → TOS. Queda el binding https 443 y la renovación automática.

## Diagnóstico

- **500.30** → activar `stdoutLogEnabled="true"` en `web.config`, crear `logs`,
  reciclar pool, leer `logs\stdout_*.log` o Visor de eventos (origen IIS
  AspNetCore Module V2). Causas típicas: SQL inalcanzable, permisos de carpeta,
  .NET equivocado. Alternativa: `scripts\verificar-dotnet.ps1`.
- **Datos "fantasma"** (muestra inscripciones que no están en la base): revisar
  la **ruta física real** del sitio (`Get-Website`), las conexiones de
  `appsettings`/`appsettings.Production.json` y las variables de entorno del
  App Pool. El publish actual fuerza la conexión de producción.
- **"Todos los hijos ya están inscriptos" sin inscripciones**: faltaban
  evento/contingentes. Verificar `SELECT * FROM Eventos; SELECT * FROM Contingentes;`
  y correr `evento-2027.sql`. El código ya muestra un mensaje correcto cuando no
  hay contingencias.
- **La app muestra año 2026** sin evento: el año sale del evento cargado; sin
  evento usa el año actual. Crear el evento 2027.
- **Montos**: formato con espacio y sin decimales (`$ 100 000`) mediante
  `Formatos.Monto` en `src\ColoniaVacaciones.Web\Formatos.cs` + cultura global.

## Notas técnicas

- **ImageSharp** está en 2.1.9 (licencia Apache) porque la 3.2.0 exige licencia
  comercial para compilar en Release.
- `Program.cs` solo hace redirección HTTPS en Development (evita bucle detrás de
  IIS); en producción el HTTPS lo maneja IIS.
- La app no ejecuta migraciones automáticamente al arrancar: correr
  `db-migraciones.sql` antes de subir una versión con cambios de esquema.
- El evento de producción se creó con los datos de desarrollo: 1º contingente
  04–15/01/2027 cupo 50 y 2º 18–29/01/2027 cupo 100, $100.000 socio /
  $200.000 particular.
