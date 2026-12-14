# Certificados con win-acme — agregar un subdominio nuevo

Guía repetible para cuando se crea un subdominio (ej. `colonia.secsantiago.com.ar`)
y hay que incorporarlo al certificado HTTPS con **win-acme** (WACS) versión 2.2.9.x.

---

## Antes de empezar

1. **DNS**: el subdominio debe resolver a la IP pública del servidor.
   ```
   nslookup colonia.secsantiago.com.ar
   ```
   Tiene que devolver la IP pública del servidor (ej. `181.105.98.73`).

2. **IIS**: el sitio del subdominio ya debe existir y estar funcionando en HTTP
   (puerto 80). Ejemplo: sitio `Colonia`, binding `http://colonia.secsantiago.com.ar`.

3. **Puerto 80 accesible desde internet** (para la validación `http-01`, que es
   la que win-acme usa por defecto). Si el router/firewall no lleva el puerto 80
   a este servidor, la validación va a fallar; en ese caso se usa validación
   por **DNS manual** (ver más abajo).

4. **Win-acme**: si ya tiene otros certificados (menú "A: Manage renewals"),
   **no hace falta borrar nada**. Para sumar un subdominio se crea un
   certificado nuevo que incluya TODOS los nombres que debe cubrir.

---

## Pasos en win-acme (menú principal)

```
N: Create certificate (default settings)
M: Create certificate (full options)
R: Run renewals
A: Manage renewals
O: More options...
Q: Quit
```

### 1) Crear el certificado

El camino usado habitualmente es el simple **`N`**:

```
N: Create certificate (default settings)
```

1. Elegí el número del sitio IIS (ej. `30` para `colonia`).
2. win-acme muestra el/los binding(s) — si figura `colonia.secsantiago.com.ar`,
   presioná **Enter** (o `A`) y confirmá con `y`.
3. Correo de contacto, TOS (`Y`).
4. win-acme valida por http-01, instala el certificado en el sitio (binding
   https 443) y crea la renovación automática.

> **Requisito**: el sitio ya debe tener el binding **http 80** con el nombre de
> host del subdominio. Si en la lista aparece otro host (ej. `secsantiago.com.ar`),
> abortá, agregá el binding correcto en IIS y repetí.

Si preferís el detalle completo: escribí **`M`** (full options).

### 2) Nombres de host (Host(s))

Cargá **todos** los nombres que querés que cubra el certificado, separados por
enter/coma según pida win-acme. Por ejemplo:

```
secsantiago.com.ar
www.secsantiago.com.ar
colonia.secsantiago.com.ar
```

- Si querés **un solo certificado** para todo el dominio (recomendado): listá
  todos.
- Si querés un certificado **solo para el subdominio**: poné únicamente
  `colonia.secsantiago.com.ar`.

Terminá la lista dejando vacío y presionando Enter.

### 3) Validación

Elegí la validación (normalmente **[http-01]**).

- **Si el puerto 80 llega al servidor**: usá `[http-01]`. Es automática.
- **Si no llega**: elegí **DNS manual (TXT)** — win-acme te muestra un registro
  TXT que tenés que cargar en el panel de baehost (DNS), esperás unos minutos
  y continuás. Es la opción que no depende de puertos.

> Con `http-01`, win-acme crea un archivo temporal dentro de la carpeta del
> sitio en IIS y Let's Encrypt lo pide por `http://colonia.secsantiago.com.ar/.well-known/acme-challenge/...`.

### 4) Instalación / binding

- **Store**: Windows Certificate Store (por defecto).
- **Instalación**: **IIS** → elegí el sitio del subdominio (ej. `Colonia`) y el
  nombre de host `colonia.secsantiago.com.ar`. win-acme agrega el binding
  **https / 443** con el certificado.
- Aceptá los términos (TOS).

### 5) Renovación automática

win-acme crea una **tarea programada** para renovar antes del vencimiento.
Para verla: abrir una consola nueva y ejecutar `wacs.exe` → **A: Manage renewals**
(debe aparecer el certificado nuevo).

---

## Verificar

```
https://colonia.secsantiago.com.ar
```

- Debe cargar sin advertencia de certificado.
- En IIS: sitio → Enlaces → debe estar el **https 443** con el certificado.
- Si da error de certificado: revisar que el binding tenga el host header
  correcto (`colonia.secsantiago.com.ar`) y el certificado elegido.

---

## Si ya existía un certificado con los mismos nombres

Lo normal es que el certificado viejo siga en su sitio y el nuevo cubra todos
los nombres. En IIS cada sitio puede usar el certificado que quieras.

Para **eliminar** un certificado anterior (opcional):
`wacs.exe` → **A** → elegir el certificado → **Delete**.

---

## Notas para la app (ASP.NET Core detrás de IIS)

- El `web.config` del ZIP ya tiene `ASPNETCORE_FORWARDEDHEADERS_ENABLED=true`.
- El certificado lo maneja **IIS** (ANCM); la app no necesita configurar HTTPS.
- Si `http-01` falla porque la app intercepta `/.well-known`, usar validación
  **DNS manual** o pedir el certificado antes de publicar el sitio.

