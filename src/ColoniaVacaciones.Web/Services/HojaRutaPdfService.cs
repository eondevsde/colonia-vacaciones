using QuestPDF.Fluent;
using QuestPDF.Helpers;
using QuestPDF.Infrastructure;

namespace ColoniaVacaciones.Web.Services;

public class HojaRutaDatos
{
    public string Contingente { get; set; } = "";
    public string Fechas { get; set; } = "";
    public string Barrio { get; set; } = "";
    public string? Minibus { get; set; }
    public string? Chofer { get; set; }
    public List<FilaNino> Paradas { get; set; } = new();
    public double DistanciaTotalKm { get; set; }
    public int TiempoEstimadoMin { get; set; }
}

public class HojaRutaPdfService
{
    private readonly IWebHostEnvironment _env;
    private byte[]? _logo;

    public HojaRutaPdfService(IWebHostEnvironment env) => _env = env;

    private byte[]? Logo
    {
        get
        {
            if (_logo is not null) return _logo;
            var path = Path.Combine(_env.WebRootPath ?? "wwwroot", "images", "logo_sec.png");
            if (File.Exists(path)) _logo = File.ReadAllBytes(path);
            return _logo;
        }
    }

    public byte[] Generar(HojaRutaDatos d)
    {
        QuestPDF.Settings.License = LicenseType.Community;
        var ahora = DateTime.Now;

        return Document.Create(container =>
        {
            container.Page(page =>
            {
                page.Size(PageSizes.A4);
                page.Margin(28);
                page.DefaultTextStyle(t => t.FontSize(8.5f));

                page.Header().Column(h =>
                {
                    h.Item().Row(row =>
                    {
                        if (Logo is not null)
                            row.ConstantItem(52).Image(Logo);

                        row.RelativeItem().PaddingLeft(10).Column(col =>
                        {
                            col.Item().Text("SINDICATO EMPLEADOS DE COMERCIO").Bold().FontSize(11.5f).FontColor(Colors.Blue.Darken3);
                            col.Item().Text($"HOJA DE RUTA - {d.Barrio.ToUpperInvariant()}").Bold().FontSize(12).FontColor(Colors.Blue.Darken2);
                            col.Item().Text($"{d.Contingente} · {d.Fechas}").FontSize(8).FontColor(Colors.Grey.Darken2);
                        });

                        row.ConstantItem(140).AlignRight().Column(col =>
                        {
                            col.Item().Text($"Emitido: {ahora:dd/MM/yyyy HH:mm}").Italic().FontSize(7.5f);
                            col.Item().Text($"Paradas: {d.Paradas.Count}").FontSize(7.5f);
                        });
                    });

                    h.Item().PaddingTop(6).Height(1).Background(Colors.Grey.Medium);
                });

                page.Content().PaddingTop(8).Column(col =>
                {
                    col.Item().Row(r =>
                    {
                        r.RelativeItem().Background(Colors.Grey.Lighten4).Padding(6).Column(c =>
                        {
                            c.Item().Text("RECORRIDO").Bold().FontColor(Colors.Blue.Darken3).FontSize(8.5f);
                            c.Item().Text($"Distancia estimada: {d.DistanciaTotalKm:0.0} km");
                            c.Item().Text($"Tiempo estimado: {d.TiempoEstimadoMin} min");
                        });

                        r.ConstantItem(10);

                        r.RelativeItem().Background(Colors.LightBlue.Lighten4).Padding(6).Column(c =>
                        {
                            c.Item().Text("VEHÍCULO / CHOFER").Bold().FontColor(Colors.Blue.Darken3).FontSize(8.5f);
                            c.Item().Text($"Minibús: {d.Minibus ?? "-"}");
                            c.Item().Text($"Chofer: {d.Chofer ?? "-"}");
                        });
                    });

                    col.Item().PaddingTop(8).Text("PARADAS (orden optimizado)").Bold().FontSize(9.5f).FontColor(Colors.Blue.Darken3);
                    col.Item().PaddingTop(1).Height(0.8f).Background(Colors.Grey.Lighten2);

                    col.Item().PaddingTop(3).Table(table =>
                    {
                        table.ColumnsDefinition(c =>
                        {
                            c.ConstantColumn(28);
                            c.RelativeColumn(3);
                            c.RelativeColumn(4);
                            c.RelativeColumn(2.2f);
                            c.ConstantColumn(48);
                        });

                        table.Cell().Background(Colors.Grey.Lighten3).Padding(3).Text("#").Bold().FontSize(7.5f);
                        table.Cell().Background(Colors.Grey.Lighten3).Padding(3).Text("Niño/a").Bold().FontSize(7.5f);
                        table.Cell().Background(Colors.Grey.Lighten3).Padding(3).Text("Domicilio").Bold().FontSize(7.5f);
                        table.Cell().Background(Colors.Grey.Lighten3).Padding(3).Text("Teléfono").Bold().FontSize(7.5f);
                        table.Cell().Background(Colors.Grey.Lighten3).Padding(3).Text("Dist.").Bold().FontSize(7.5f);

                        foreach (var p in d.Paradas)
                        {
                            var fondo = p.Orden % 2 == 0 ? Colors.Grey.Lighten5 : Colors.White;
                            table.Cell().Background(fondo).Padding(3).Text(p.Orden.ToString()).Bold().FontSize(7.5f);
                            table.Cell().Background(fondo).Padding(3).Text($"{p.Nombre} ({p.Edad})").FontSize(7.5f);
                            table.Cell().Background(fondo).Padding(3).Text(p.Domicilio).FontSize(7.5f);
                            table.Cell().Background(fondo).Padding(3).Text(p.Telefonos).FontSize(7);
                            table.Cell().Background(fondo).Padding(3).AlignRight().Text(p.Orden == 1 ? "-" : $"{p.DistanciaKm:0.0} km").FontSize(7);
                        }
                    });

                    col.Item().PaddingTop(12).Row(r =>
                    {
                        r.RelativeItem().Column(c =>
                        {
                            c.Item().Height(0.8f).Background(Colors.Grey.Medium);
                            c.Item().PaddingTop(3).Text("Firma del chofer").FontSize(7.5f).FontColor(Colors.Grey.Darken2);
                        });
                        r.ConstantItem(30);
                        r.RelativeItem().Column(c =>
                        {
                            c.Item().Height(0.8f).Background(Colors.Grey.Medium);
                            c.Item().PaddingTop(3).Text("Firma del responsable").FontSize(7.5f).FontColor(Colors.Grey.Darken2);
                        });
                    });
                });

                page.Footer().AlignCenter().Text("Colonia de Vacaciones 2027").FontSize(7).FontColor(Colors.Grey.Darken1);
            });
        }).GeneratePdf();
    }
}
