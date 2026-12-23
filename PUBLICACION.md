# Publicación del sistema — Colonia de Vacaciones 2027

App **Blazor Web App (.NET 8)** + **MudBlazor** + **EF Core** + **SQL Server**,
publicada en IIS en **https://colonia.secsantiago.com.ar**.

> Guía ampliada y actualizada: [`scripts/README-PUBLICACION.md`](scripts/README-PUBLICACION.md).
> Certificados: [`scripts/CERTIFICADOS-win-acme.md`](scripts/CERTIFICADOS-win-acme.md).

> **REGLA DE ORO — PRODUCCIÓN:** no publicar, migrar ni cambiar producción sin
> preguntar al usuario al menos **2 veces** (idealmente 3) y obtener
> confirmación explícita. Antes de confirmar, informar alcance, migraciones
> pendientes, backup, impacto y rollback. Primero preguntar, después trabajar.

## Estado actual (2026-12-21)

| Dato | Valor |
|---|---|
| URL | https://colonia.secsantiago.com.ar |
| IIS | sitio **30 "colonia"**, carpeta `C:\inetpub\colonia` |
| Binding | https 443 `colonia.secsantiago.com.ar` (certificado win-acme) |
| SQL | `192.168.1.240,1430`, usuario `sqladmin`, bases `ColoniaVacaciones` + `Sindicato` |
| Servidor | tiene **.NET 10** (sin .NET 8) → usar ZIP **autocontenido** |
| Evento prod | 2027 con 2 contingencias (creado con `scripts/evento-2027.sql`) |
| Versión publicada | **2026-12-21**, con T11/T12. Tanda 13 pendiente de publicar. El publish de T11/T12 se desplegó con el paquete autocontenido |
| Esquema | **29 migraciones aplicadas** el 2026-12-21, incluida la de T11 |

## Paquetes

```powershell
# En la PC de desarrollo
powershell -ExecutionPolicy Bypass -File .\scripts\publicar.ps1 -Autocontenido
```

Genera:

- `publish\` / `publish-colonia.zip` → framework-dependent (necesita Hosting Bundle .NET 8).
- `publish-autocontenido\` / **`publish-colonia-autocontenido.zip`** → trae el runtime .NET 8;
  funciona con solo el Hosting Bundle de .NET 10 (el que tiene el servidor).

El script deja en el publish:

- `appsettings.json` y `appsettings.Production.json` con las conexiones de **producción**
  (el proyecto en desarrollo sigue con `DIEGOHP`).
- `web.config` con `ASPNETCORE_ENVIRONMENT=Production` y
  `ASPNETCORE_FORWARDEDHEADERS_ENABLED=true`.
- Carpeta `_scripts\` (SQL, guías, certificados).

## Base de datos

1. Backup.
2. `scripts\db-migraciones.sql` (crea la base si no existe y aplica las migraciones hasta T11, 29 en total,
   idempotente). Ejecutar conectado a `master`:
   ```
   sqlcmd -S 192.168.1.240,1430 -U sqladmin -P "..." -d master -i _scripts\db-migraciones.sql
   ```
3. `scripts\evento-2027.sql` si falta el evento/contingentes (idempotente).
4. `scripts\blanquear-inscripciones.sql` para borrar solo datos de inscripción
   (`@Confirmar = 1`).

## IIS

- App Pool: **"Sin código administrado"**.
- Ruta física: la carpeta donde se descomprime el ZIP (debe quedar `web.config` en la raíz).
- Permisos de lectura para el App Pool; escritura en `logs` si se activa stdout.

## Diagnóstico

- `scripts\verificar-dotnet.ps1`: versiones de .NET, Hosting Bundle, ANCM e IIS.
- 500.30 → activar `stdoutLogEnabled="true"`, mirar `logs\stdout_*.log` o Visor de eventos;
  causas típicas: base inalcanzable, permisos, .NET/Hosting Bundle incorrecto.
- Si sigue mostrando datos que no están en producción → revisar la **ruta física real**
  del sitio y que `web.config`/`appsettings` apunten al SQL correcto (el publish ya lo hace).

## Pendiente

- Subir manualmente el paquete de T13 `publish\publish-colonia-autocontenido.zip`
  (generado el 2026-12-21). No hay migraciones nuevas.
- Cambiar la contraseña de `admin` en producción.
- Verificar el estado del servidor antes de un nuevo despliegue.

Backup previo a la migración de T11: `ColoniaVacaciones_ANTES_T11_20261221_120454.bak` en la carpeta `Backup` del SQL Server de producción.
Backup de la app previa: `colonia_ANTES_T11T12_20261221_1215` en `C:\inetpub`.
