---
name: certificado-win-acme
description: Emitir o renovar el certificado HTTPS de un subdominio de secsantiago.com.ar con win-acme (WACS 2.2.9.x) en el servidor IIS. Usar cuando se crea un subdominio nuevo o se agrega un host a un certificado existente.
---

# Certificado HTTPS de un subdominio (win-acme)

Procedimiento probado en el servidor de `secsantiago.com.ar` (win-acme 2.2.9.1701,
sitio IIS "colonia" → `https://colonia.secsantiago.com.ar`).

## 0. Requisitos previos

1. **DNS**: el subdominio debe resolver a la IP pública del servidor.
   ```powershell
   nslookup colonia.secsantiago.com.ar
   ```
   Ojo con el dominio: el que existe es **`secsantiago.com.ar`** (con `.ar`); el `.com` sin `.ar` no resuelve.
2. **Binding HTTP en IIS**: el sitio del subdominio **debe tener** un binding
   `http / 80` con **Nombre de host = el subdominio**.
   Sin eso, win-acme (incluso leyendo bindings de IIS) no ve el nombre de host.
   Para agregarlo: IIS → sitio → Enlaces → Agregar → http, 80, host.
3. **Puerto 80 accesible desde internet** hacia el servidor. Si no lo está,
   usar validación **DNS manual (TXT)**.
4. No hace falta borrar certificados ni renovaciones existentes.

## 1. Crear el certificado (camino usado habitualmente)

En el servidor, como administrador, ejecutar `wacs.exe`. En el menú principal:

```
N: Create certificate (default settings)
```

1. **Site(s)**: elegir el número del sitio IIS (ej. `30` para `colonia`).
2. **Bindings**: aparece el host del binding (ej. `1: colonia.secsantiago.com.ar`).
   Presionar **Enter** (o `A`) para tomar todos; confirmar con `y`.
3. **Correo de contacto**: el del sindicato.
4. Aceptar **TOS** (`Y`).

win-acme valida por **http-01 (SelfHosting)**, guarda el certificado en
`WebHosting`, agrega el binding **https 443** al sitio (activa SNI si hacía
falta), crea la **tarea programada de renovación** y programa la próxima.

> Si en la lista de bindings aparece un host distinto al esperado (p. ej.
> `secsantiago.com.ar` en el sitio `colonia`), **abortar** (`C` o `Ctrl+C`),
> agregar el binding correcto en IIS y repetir.

## 2. Verificar

```powershell
# Desde cualquier PC
Invoke-WebRequest https://colonia.secsantiago.com.ar -UseBasicParsing -TimeoutSec 15
```

- En IIS → sitio → **Enlaces**: debe verse `https ... 443 colonia.secsantiago.com.ar`.
- `wacs.exe` → **A: Manage renewals**: el certificado nuevo y la renovación programada.

## 3. Alternativa si falla http-01

Ejecutar `wacs.exe` → **M** (full options):

1. **Host(s)**: cargar manualmente el subdominio (y los que deba cubrir).
2. **Binding identifiers**: `1` (Read bindings from IIS) → elegir el binding.
3. **Validación**: **DNS manual (TXT)** — te muestran un registro TXT; cargarlo en el
   panel DNS de baehost (o el proveedor del dominio), esperar unos minutos y continuar.
4. **Instalación**: IIS → sitio correspondiente.

## 4. Si el certificado cubre varios hosts

Para un certificado que cubra `secsantiago.com.ar`, `www...` y el subdominio:
en la lista de bindings elegir **todos** los hosts (`1,2`), o en el paso de
selección de sitios elegir múltiples sitios; o en `M` cargar los nombres a mano.
Un certificado SAN sirve para todos los bindings.

## Gotchas

- El "Found 22 files older than 120 days..." es solo un aviso; no afecta.
- win-acme escucha en el puerto 80 durante la validación **SelfHosting**: no debe
  haber otro proceso usando ese puerto en ese momento (IIS puede compartir el
  puerto con el módulo ANCM en sitios ASP.NET Core).
- Si el validador de IIS intercepta `/.well-known`, usar DNS TXT.
- La app ASP.NET Core no necesita configurar HTTPS: lo maneja IIS. El publish ya
  incluye `ASPNETCORE_FORWARDEDHEADERS_ENABLED=true`.
- Para eliminar un certificado viejo (opcional): `wacs.exe` → **A** → elegir →
  Delete.
