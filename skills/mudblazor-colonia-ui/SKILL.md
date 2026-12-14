---
name: mudblazor-colonia-ui
description: Desarrollo de portal moderno, cálido y móvil-primero en Blazor con MudBlazor para inscripción de niños a colonia de vacaciones sindical.
---

# Reglas de Diseño UI - Portal Colonia de Vacaciones

## 1. Estética y Paleta de Verano (Anti-Corporativo)
- **Atmósfera:** Amigable, luminosa y moderna. Evita tonos grises oscuros o diseños rígidos de oficina.
- **Colores:** Usa una paleta vibrante pero limpia (ej. Azul Cielo / Turquesa como `Primary`, Naranja cálido o Amarillo Sol como `Secondary`, y fondos claros `#F8FAFC` con tarjetas blancas `#FFFFFF`).
- **Tarjetas Suaves:** Usa `MudPaper` con `Elevation="0"`, bordes sutiles (`border-solid border mud-border-lines-default`) y `Class="rounded-xl pa-6"`.

## 2. Arquitectura del Flujo de Inscripción (UX Mobile-First)
Los afiliados se inscribirán principalmente desde el celular. Nunca hagas un formulario largo de una sola página.
- **Flujo por Pasos (`MudStepper`):** Divide la inscripción en 4 etapas claras:
  1. **Validación del Socio:** Búsqueda por DNI o N° de Afiliado + selección del contingente/turno.
  2. **Datos del Niño/a:** Nombre, edad, grupo etario asignado automáticamente y talle de remera.
  3. **Ficha Médica y Autorizaciones:** Alergias, grupo sanguíneo, si sabe nadar (`MudSwitch`), obra social y subida de certificado médico/autorización (`MudFileUpload`).
  4. **Confirmación y Comprobante:** Resumen visual en tarjetas y botón de descarga/envío de comprobante.
- **Múltiples Hijos:** Permite agregar más de un hijo en la misma sesión mediante un botón `+ Agregar otro hijo/a` que despliegue tarjetas colapsables (`MudExpansionPanels`) con el resumen de cada niño cargado.

## 3. Reglas Técnicas de MudBlazor y C#
- **Inputs Limpios:** Usa siempre `Variant="Variant.Outlined"` y `Margin="Margin.Dense"` en `MudTextField`, `MudDatePicker` y `MudSelect`.
- **Feedback Visual:** Usa `MudAlert` con `Severity.Info` para recordar requisitos (ej. apto físico, autorización firmada) y `MudChip` de colores para indicar el estado del cupo (ej. *Cupos disponibles*, *Últimos lugares*).
- **Validación:** Implementa `FluentValidation` o `DataAnnotations` con mensajes claros en español neutro/rioplatense dentro de `MudForm`.
- **Componentes Nativos:** Prohibido usar HTML crudo (`<input>`, `<button>`, `<table>`). Usa exclusivamente componentes de MudBlazor (`MudButton`, `MudGrid`, `MudStack`).
