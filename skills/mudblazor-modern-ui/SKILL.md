---
name: mudblazor-modern-ui
description: Construye interfaces web modernas, limpias y responsivas en Blazor utilizando MudBlazor con estética SaaS contemporánea. Activar al crear páginas, dashboards, formularios o componentes visuales.
---

# Guía de Diseño Moderno con MudBlazor

## 1. Sistema de Diseño y Estética (Anti-Material Clásico)
- **Superficies y Bordes:** Evita sombras pesadas (`Elevation="4"` o superior). Usa `Elevation="0"` con bordes sutiles (`Outlined="true"` o clases como `border-solid border mud-border-lines-default`) y bordes redondeados amplios (`rounded-lg` o `BorderRadius` en `MudTheme` de `12px`).
- **Espaciado Generoso:** Prioriza el aire visual. Usa `MudStack` con `Spacing="4"` o `Spacing="6"` y paddings amplios (`pa-6`, `pa-8`) dentro de las tarjetas (`MudPaper`, `MudCard`).
- **Jerarquía Tipográfica:** Combina títulos con alto contraste (`Typo.h4` o `Typo.h5` con peso semibold) y subtítulos en color secundario (`Color.Secondary` o clase `mud-text-secondary`).

## 2. Reglas Estrictas de Componentes
- **Componentes Nativos Primero:** Nunca uses `<button>`, `<input>` o `<table>` HTML planos si existe su equivalente en MudBlazor (`MudButton`, `MudTextField`, `MudDataGrid`).
- **Layout Responsivo:** Estructura las vistas principales con `MudContainer MaxWidth="MaxWidth.ExtraLarge"` y rejillas fluidas (`MudGrid` + `MudItem xs="12" md="6" lg="4"`).
- **Inputs Modernos:** Usa siempre `Variant="Variant.Outlined"` y `Margin="Margin.Dense"` en campos de texto (`MudTextField`, `MudSelect`) para lograr formularios compactos y limpios.
- **Estados de UI:** Toda vista que cargue datos debe implementar estados explícitos usando `MudSkeleton` para carga y un componente centrado con icono (`MudIcon`) y botón de acción para estados vacíos.

## 3. Personalización y CSS
- Utiliza las clases de utilidad nativas de MudBlazor (`d-flex`, `align-center`, `justify-space-between`, `gap-4`) antes de escribir CSS personalizado.
- Si necesitas estilos específicos sobre componentes de MudBlazor, recuerda que el aislamiento CSS de Blazor requiere el selector `::deep`.
