---
name: colonia-theme
description: Tema MudTheme oficial del portal Colonia de Vacaciones (verano vibrante inspirado en Magali, bordes 20px, tipografías Baloo 2 / Nunito). Usar al definir o actualizar el MudThemeProvider.
---

# Tema Colonia de Vacaciones (verano vibrante)

Paleta saturada y cálida, tipografías redondeadas, bordes de 20px. Inspirado en la estética viva del proyecto Magali.

```csharp
private readonly MudTheme _coloniaTheme = new()
{
    PaletteLight = new PaletteLight()
    {
        Primary = "#0EA5E9",  PrimaryDarken = "#0284C7",  PrimaryLighten = "#7DD3FC",
        Secondary = "#F59E0B", SecondaryDarken = "#D97706", SecondaryLighten = "#FCD34D",
        Tertiary = "#14B8A6",
        Background = "#EAF6FF",
        Surface = "#FFFFFF",
        AppbarBackground = "#0EA5E9",
        AppbarText = "#FFFFFF",
        DrawerBackground = "#FFFFFF",
        TextPrimary = "#0F2A3D",
        TextSecondary = "#4B6B7F",
        ActionDefault = "#4B6B7F",
        Divider = "#D9EBF5",
        LinesDefault = "#D9EBF5",
        TableLines = "#E3F0F8",
        Error = "#EF4444",
        Info = "#38BDF8",
        Success = "#10B981",
        Warning = "#F59E0B"
    },
    LayoutProperties = new LayoutProperties() { DefaultBorderRadius = "20px" },
    Typography = new Typography()
    {
        Default = new DefaultTypography() { FontFamily = new[] { "Nunito", "Segoe UI", "sans-serif" } },
        H1 = new H1Typography() { FontFamily = new[] { "Baloo 2", "Nunito", "sans-serif" } },
        H2 = new H2Typography() { FontFamily = new[] { "Baloo 2", "Nunito", "sans-serif" } },
        H3 = new H3Typography() { FontFamily = new[] { "Baloo 2", "Nunito", "sans-serif" } },
        H4 = new H4Typography() { FontFamily = new[] { "Baloo 2", "Nunito", "sans-serif" } },
        H5 = new H5Typography() { FontFamily = new[] { "Baloo 2", "Nunito", "sans-serif" } },
        H6 = new H6Typography() { FontFamily = new[] { "Baloo 2", "Nunito", "sans-serif" } },
        Button = new ButtonTypography() { FontFamily = new[] { "Baloo 2", "Nunito", "sans-serif" } }
    }
};
```

## Tipografías
Se sirven localmente (copiadas de `C:\Proyectos\Magali\wwwroot\fonts\` a `wwwroot/fonts/`): `baloo-2.woff2`, `nunito.woff2`, `caveat.woff2`. Se declaran con `@font-face` en `wwwroot/app.css`. No requiere Google Fonts.
