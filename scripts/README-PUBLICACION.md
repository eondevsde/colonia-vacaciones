# Publicación — Colonia de Vacaciones 2027

Guía para publicar la aplicación en el servidor con el subdominio
**`colonia.secsantiago.com.ar`**.

---

> **REGLA DE ORO — PRODUCCIÓN:** no publicar, migrar ni cambiar producción sin
> preguntar al usuario al menos **2 veces** (idealmente 3) y obtener
> confirmación explícita. Antes de confirmar, informar alcance, migraciones
> pendientes, backup, impacto y rollback. Primero preguntar, después trabajar.

> **Datos de producción (14/12/2026)**: SQL `192.168.1.240,1430` usuario `sqladmin`;
> el publish ya trae `appsettings.json` y `appsettings.Production.json` apuntando ahí.
> El evento 2027 se crea/verifica con `_scripts\evento-2027.sql`.
>
> **Estado (21/12/2026):** T11 y T12 están publicadas en producción con el paquete
> autocontenido. La base quedó con 29 migraciones. El backup de la app previa es
> `colonia_ANTES_T11T12_20261221_1215`. Tanda 13 está pendiente de publicar.
## 1. Preparar el paquete

En la PC de desarrollo, desde la raíz del proyecto:

```powershell
powershell -ExecutionPolicy Bypass -File .\scripts\publicar.ps1
```

Esto genera:

- `publish\` → la aplicación lista para IIS.
- `publish-colonia.zip` → el mismo contenido comprimido para copiar al servidor.

> Nota: el script ajusta `web.config` agregando
> `ASPNETCORE_FORWARDEDHEADERS_ENABLED=true` y la app ya no hace redirección
> HTTPS→HTTP cuando corre en Producción (evita un bucle detrás de IIS).

---

## 2. Base de datos

La aplicación necesita **dos bases** en el servidor SQL:

| Base | Uso | Acceso |
|---|---|---|
| `ColoniaVacaciones` | Datos de la app (se crea/actualiza con el script) | Escritura |
| `Sindicato` | Socios e hijos (solo lectura) | Lectura |

### Crear / actualizar el esquema

Ejecutar **una sola vez** (es idempotente, se puede repetir sin daño):

```powershell
sqlcmd -S 192.168.1.240,1430 -U sqladmin -P "Clave" -d master -i _scripts\db-migraciones.sql
```

El script **crea la base si no existe** (`CREATE DATABASE ColoniaVacaciones`)
y después aplica las migraciones. Hay que ejecutarlo conectado a `master`
(o sin `-d`), porque hace `USE ColoniaVacaciones`.

### Conexiones

Revisar `appsettings.Production.json` (va incluido en `publish\`):

```json
"DefaultConnection": "Server=192.168.1.240,1430;Database=ColoniaVacaciones;User ID=sqladmin;Password=...;TrustServerCertificate=True;Encrypt=True;MultipleActiveResultSets=True;",
"SindicatoConnection": "Server=192.168.1.240,1430;Database=Sindicato;User ID=sqladmin;Password=...;TrustServerCertificate=True;Encrypt=True;MultipleActiveResultSets=True;"
```

Cambiar usuario/contraseña por los del servidor de producción.
La app crea sola los roles, el usuario `admin` y los catálogos base al iniciar
(ver `Program.cs`), y también crea el administrador inicial si no existe.

**Importante**: cambiar la contraseña de `admin` desde el sistema
(Usuarios) una vez publicada.

---

## 3. Servidor web (IIS)

### Requisitos

> **Si en el servidor solo hay .NET 10 (Hosting Bundle 10)** y no querés instalar
> .NET 8: usá `publish-colonia-autocontenido.zip` (incluye el runtime .NET 8
> dentro del paquete, no requiere instalar nada más que el Hosting Bundle de
> .NET 10 / módulo ANCM). Es más grande (~72 MB) pero funciona igual.
> El ZIP normal (`publish-colonia.zip`) es framework-dependent y necesita el
> **Hosting Bundle de .NET 8**.

1. **IIS** instalado.
2. **.NET 8 — Hosting Bundle** instalado
   (buscar "ASP.NET Core Runtime 8 Hosting Bundle" en microsoft.com).
   Después de instalarlo, reiniciar IIS (`iisreset`).
3. **URL Rewrite** (opcional, para redirigir http→https).
4. Copiar y descomprimir `publish-colonia.zip`, por ejemplo en:

   ```
   C:\inetpub\colonia
   ```

### Crear el sitio (Administrador de IIS o PowerShell como administrador)

| Campo | Valor |
|---|---|
| Nombre | `Colonia` |
| Grupo de aplicaciones | `ColoniaPool` — **.NET CLR: Sin código administrado** |
| Ruta física | `C:\inetpub\colonia` |
| Enlace (binding) | **https**, puerto 443, nombre de host `colonia.secsantiago.com.ar` |
| Certificado | el de `colonia.secsantiago.com.ar` |

```powershell
# Ejecutar en PowerShell como Administrador
Import-Module WebAdministration

New-WebAppPool -Name "ColoniaPool"
Set-ItemProperty IIS:\AppPools\ColoniaPool -Name managedRuntimeVersion -Value ""

New-Website -Name "Colonia" -PhysicalPath "C:\inetpub\colonia" `
            -ApplicationPool "ColoniaPool" -Port 443 -SSL -HostHeader "colonia.secsantiago.com.ar"

# (opcional) redirigir http → https
New-Website -Name "Colonia-HTTP" -PhysicalPath "C:\inetpub\colonia" `
            -ApplicationPool "ColoniaPool" -Port 80 -HostHeader "colonia.secsantiago.com.ar"
```

### Permisos de carpeta

El App Pool (identidad `IIS AppPool\ColoniaPool`) necesita **lectura** sobre
`C:\inetpub\colonia`:

```powershell
icacls "C:\inetpub\colonia" /grant "IIS AppPool\ColoniaPool:(OI)(CI)RX" /T
```

### Firewall

Abrir los puertos 80 y 443 en el servidor (si hay firewall de Windows):

```powershell
New-NetFirewallRule -DisplayName "Colonia HTTPS" -Direction Inbound -Protocol TCP -LocalPort 443 -Action Allow
New-NetFirewallRule -DisplayName "Colonia HTTP"  -Direction Inbound -Protocol TCP -LocalPort 80  -Action Allow
```

---

## 4. Red y DNS

1. **DNS** (registro A — ya configurado por el sindicato):

   | Tipo | Nombre | Valor |
   |---|---|---|
   | A | `colonia` | `181.105.98.73` |

   Verificar:

   ```powershell
   nslookup colonia.secsantiago.com.ar
   ```

2. **Router / firewall perimetral**: el tráfico que llega al puerto **443**
   (y 80 si se usa redirección) para `colonia.secsantiago.com.ar` tiene que llegar
   a este servidor (por ejemplo `192.168.1.112`). Si el equipo que hoy atiende
   80/443 es otro (hoy responde 404), hay que:
   - redirigir esos puertos a la PC de la app, o
   - poner un **proxy inverso** en ese equipo para `colonia.secsantiago.com.ar`
     → `http://192.168.1.112:5032`.

3. **Certificado HTTPS**: se puede emitir gratis con **win-acme** (Let's Encrypt):

   ```powershell
   # descargar win-acme y ejecutar:
   .\wacs.exe
   # elegir: crear certificado para colonia.secsantiago.com.ar → enlazar a IIS → instalar tarea de renovación
   ```

   Requiere que el puerto 80 esté accesible desde internet para la validación.

---

## 5. Verificación

Con la app publicada:

- https://colonia.secsantiago.com.ar/inscripcion-colonia
- https://colonia.secsantiago.com.ar/inscripcion-colonia/formulario
- https://colonia.secsantiago.com.ar/inscripcion-colonia/comprobante

Y en la PC local (antes de publicar):

```powershell
dotnet run --no-build --no-launch-profile --urls "http://0.0.0.0:5032"
```

---

## 6. Blanquear datos de inscripción (para empezar de cero)

El script [`blanquear-inscripciones.sql`](blanquear-inscripciones.sql) borra
**solo**:

- Movimientos de caja y cajas.
- Comprobantes de pago.
- Inscripciones.
- Niños y sus enfermedades (la ficha se carga de nuevo al inscribir).

**No toca** eventos, contingentes, barrios, enfermedades, tipos de excepción,
particulares, transportes, usuarios/roles.

Uso:

1. **Hacer backup** de la base `ColoniaVacaciones`:

   ```powershell
   sqlcmd -S 192.168.1.240,1430 -U sqladmin -P "Clave" -d ColoniaVacaciones -Q "BACKUP DATABASE ColoniaVacaciones TO DISK='C:\Backups\ColoniaVacaciones_antes_blanquear.bak' WITH INIT"
   ```

2. Editar el script y cambiar `@Confirmar = 0` por `@Confirmar = 1`.
3. Ejecutar:

   ```powershell
   sqlcmd -S 192.168.1.240,1430 -U sqladmin -P "Clave" -d ColoniaVacaciones -i _scripts\blanquear-inscripciones.sql
   ```

4. El script reinicia los contadores, así los recibos vuelven a empezar en
   `REC-000001`.

---

## 7. Notas

- Las fotos de socios e hijos vienen del file server del sindicato
  (`Carnet:FotosUrl` / `Carnet:FotosRuta` en `appsettings.Production.json`).
  Verificar que el servidor de producción tenga acceso a esa ruta.
- Los comprobantes y fotos de niños particulares se guardan **en la base**
  (`ColoniaVacaciones`), por eso conviene un backup periódico.
- La versión de **ImageSharp** en el proyecto es 2.1.9 (licencia Apache 2.0)
  para poder publicar en Release sin licencia comercial.
- Registrar el sitio en IIS con **AspNetCoreModuleV2** (se instala con el
  Hosting Bundle).
