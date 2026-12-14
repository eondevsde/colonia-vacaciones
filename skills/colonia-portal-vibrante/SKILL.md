---
name: colonia-portal-vibrante
description: Estética "verano vibrante" inspirada en Magali para el portal de la Colonia: hero con sol y nubes animadas, tarjetas de contingente con color, gradientes y tipografía redondeada. Usar en páginas públicas/portal de inscripción.
---

# Portal Colonia — Verano Vibrante (inspirado en Magali)

## 1. Hero con vida
Degradé azul→turquesa→verde, sol radiante y nubes que se desplazan. Título en Baloo 2, subtítulo blanco.

```razor
<div class="portal-hero">
    <div class="portal-hero-sun"></div>
    <div class="portal-hero-cloud c1"></div>
    <div class="portal-hero-cloud c2"></div>
    <MudStack Spacing="2" Style="position:relative; z-index:1;">
        <MudText Typo="Typo.h2" Class="hero-title">Inscripción a la Colonia</MudText>
        <MudText Typo="Typo.subtitle1" Class="hero-sub">Verano @_anioEvento · Inscribí a uno o más hijos en pocos pasos ✨</MudText>
    </MudStack>
</div>
```

```css
.portal-hero { position: relative; overflow: hidden; border-radius: 28px; padding: 44px 40px;
    background: linear-gradient(135deg, #0EA5E9 0%, #14B8A6 55%, #10B981 100%);
    box-shadow: 0 26px 60px rgba(14,165,233,.30); }
.portal-hero-sun { position: absolute; top: -46px; right: 30px; width: 170px; height: 170px; border-radius: 50%;
    background: radial-gradient(circle, #FFF3B0 0%, #FCD34D 42%, rgba(252,211,77,0) 70%);
    animation: cfFlota 6s ease-in-out infinite; }
.portal-hero-cloud { position: absolute; background: rgba(255,255,255,.55); border-radius: 999px; filter: blur(1px); }
.portal-hero-cloud.c1 { width: 130px; height: 36px; top: 26px; left: -30px; animation: cfNube 26s linear infinite; }
.portal-hero-cloud.c2 { width: 90px; height: 26px; bottom: 22px; right: 22%; opacity: .45; animation: cfNube 38s linear infinite reverse; }
@keyframes cfFlota { 0%,100% { transform: translateY(0); } 50% { transform: translateY(-12px); } }
@keyframes cfNube { 0% { transform: translateX(-40px); } 100% { transform: translateX(720px); } }
@media (prefers-reduced-motion: reduce) { .portal-hero-sun, .portal-hero-cloud { animation: none !important; } }
```

## 2. Tarjetas de contingente con color
Blancas, borde suave, 20px, hover que eleva, puntito de color según cupo y `MudChip` de estado.

```razor
<div class="contingente-card">
    <div class="d-flex justify-space-between align-center">
        <div class="d-flex align-center gap-2">
            <span class="contingente-dot" style="background:@ColorCupoHex(c);"></span>
            <MudText Typo="Typo.subtitle1">@c.Nombre</MudText>
        </div>
        <MudChip T="string" Color="@ColorCupo(c)" Size="Size.Small" Variant="Variant.Filled">@TextoCupo(c)</MudChip>
    </div>
    <MudText Typo="Typo.body2" Color="Color.Secondary">@c.FechaInicio.ToShortDateString() al @c.FechaFin.ToShortDateString()</MudText>
</div>
```

```css
.contingente-card { background: #fff; border: 1px solid #D9EBF5; border-radius: 20px; padding: 18px; height: 100%;
    transition: transform .18s ease, box-shadow .18s ease; }
.contingente-card:hover { transform: translateY(-3px); box-shadow: 0 16px 34px rgba(14,165,233,.16); }
.contingente-dot { display: inline-block; width: 12px; height: 12px; border-radius: 50%; }
```

Estados de cupo: verde `#10B981` (disponible), ámbar `#F59E0B` (últimos lugares), rojo `#EF4444` (sin cupo).

## 3. Reglas
- Hero siempre con título `Typo.h2` (Baloo 2) y subtítulo blanco.
- Cards con `Elevation="0"`, borde `#D9EBF5`, radio 20px.
- Usar emojis temáticos con moderación (☀️ ✨) para dar calidez.
- Respetar `prefers-reduced-motion`.
- Combinar con el tema `colonia-theme` y las reglas `mudblazor-colonia-ui` / `mudblazor-modern-ui`.
