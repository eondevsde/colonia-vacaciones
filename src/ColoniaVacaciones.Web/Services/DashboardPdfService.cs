using QuestPDF.Fluent;
using QuestPDF.Helpers;
using QuestPDF.Infrastructure;

namespace ColoniaVacaciones.Web.Services;

public class DashboardPdfDatos
{
    public string Titulo { get; set; } = "Dashboard Colonia de Vacaciones";
    public string Subtitulo { get; set; } = "";
    public List<DashboardPdfSeccion> Secciones { get; set; } = new();
}

public class DashboardPdfSeccion
{
    public string Titulo { get; set; } = "";
    public List<DashboardPdfCampo> Campos { get; set; } = new();
    public DashboardPdfTabla? Tabla { get; set; }
}

public class DashboardPdfCampo
{
    public string Etiqueta { get; set; } = "";
    public string Valor { get; set; } = "";
}

public class DashboardPdfTabla
{
    public List<string> Columnas { get; set; } = new();
    public List<List<string>> Filas { get; set; } = new();
}

/// <summary>Informe A4 del dashboard para la secretaría general.</summary>
public class DashboardPdfService
{
    private readonly IWebHostEnvironment _env;
    private byte[]? _logo;

    public DashboardPdfService(IWebHostEnvironment env) => _env = env;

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

    public byte[] Generar(DashboardPdfDatos d)
    {
        QuestPDF.Settings.License = LicenseType.Community;

        return Document.Create(container =>
        {
            container.Page(page =>
            {
                page.Size(PageSizes.A4);
                page.Margin(28);
                page.DefaultTextStyle(t => t.FontSize(9).FontColor(Colors.Black));

                page.Header().Column(h =>
                {
                    h.Item().Row(row =>
                    {
                        if (Logo is not null)
                            row.ConstantItem(46).Image(Logo);

                        row.RelativeItem().PaddingLeft(8).Column(col =>
                        {
                            col.Item().Text("SINDICATO EMPLEADOS DE COMERCIO").Bold().FontSize(12).FontColor(Colors.Blue.Darken3);
                            col.Item().Text("SANTIAGO DEL ESTERO").Bold().FontSize(12).FontColor(Colors.Blue.Darken3);
                            col.Item().Text("ENTRE RIOS 235 - CAPITAL, SANTIAGO DEL ESTERO").FontSize(7).FontColor(Colors.Grey.Darken2);
                        });

                        row.ConstantItem(130).AlignRight().Column(col =>
                        {
                            col.Item().Text($"Fecha: {DateTime.Now:dd/MM/yyyy HH:mm}").FontSize(7.5f);
                        });
                    });

                    h.Item().PaddingTop(6).Height(1.5f).Background(Colors.Blue.Darken3);
                    h.Item().PaddingTop(4).Text(d.Titulo).Bold().FontSize(15);
                    if (!string.IsNullOrWhiteSpace(d.Subtitulo))
                        h.Item().Text(d.Subtitulo).FontSize(9).FontColor(Colors.Grey.Darken2);
                });

                page.Content().PaddingTop(10).Column(col =>
                {
                    foreach (var s in d.Secciones)
                    {
                        col.Item().PaddingTop(8).Text(s.Titulo).Bold().FontSize(10.5f).FontColor(Colors.Blue.Darken3);
                        col.Item().PaddingTop(1).Height(0.7f).Background(Colors.Grey.Lighten2);

                        if (s.Campos.Count > 0)
                        {
                            col.Item().PaddingTop(4).Table(t =>
                            {
                                t.ColumnsDefinition(c =>
                                {
                                    c.ConstantColumn(120);
                                    c.RelativeColumn();
                                    c.ConstantColumn(120);
                                    c.RelativeColumn();
                                });

                                for (var i = 0; i < s.Campos.Count; i += 2)
                                {
                                    var a = s.Campos[i];
                                    t.Cell().Background(Colors.Grey.Lighten4).Padding(3).Text(a.Etiqueta).FontSize(8).Bold().FontColor(Colors.Grey.Darken3);
                                    t.Cell().Padding(3).Text(a.Valor).FontSize(8.5f).SemiBold();

                                    if (i + 1 < s.Campos.Count)
                                    {
                                        var b = s.Campos[i + 1];
                                        t.Cell().Background(Colors.Grey.Lighten4).Padding(3).Text(b.Etiqueta).FontSize(8).Bold().FontColor(Colors.Grey.Darken3);
                                        t.Cell().Padding(3).Text(b.Valor).FontSize(8.5f).SemiBold();
                                    }
                                    else
                                    {
                                        t.Cell();
                                        t.Cell();
                                    }
                                }
                            });
                        }

                        if (s.Tabla is { Filas.Count: > 0 })
                        {
                            var tabla = s.Tabla;
                            col.Item().PaddingTop(4).Table(t =>
                            {
                                t.ColumnsDefinition(c =>
                                {
                                    for (var i = 0; i < tabla.Columnas.Count; i++)
                                    {
                                        if (i == 0) c.RelativeColumn(3);
                                        else c.RelativeColumn();
                                    }
                                });

                                foreach (var enc in tabla.Columnas)
                                    t.Cell().Background(Colors.Blue.Darken3).Padding(3).Text(enc).FontSize(7.5f).Bold().FontColor(Colors.White);

                                for (var f = 0; f < tabla.Filas.Count; f++)
                                {
                                    var fondo = f % 2 == 0 ? Colors.White : Colors.Grey.Lighten5;
                                    foreach (var celda in tabla.Filas[f])
                                        t.Cell().Background(fondo).Padding(2.5f).Text(celda).FontSize(7.5f);
                                }
                            });
                        }
                    }
                });

                page.Footer().AlignCenter().Text(t =>
                {
                    t.Span("Colonia de Vacaciones · ").FontSize(7).FontColor(Colors.Grey.Darken2);
                    t.CurrentPageNumber().FontSize(7);
                    t.Span(" / ").FontSize(7);
                    t.TotalPages().FontSize(7);
                });
            });
        }).GeneratePdf();
    }
}
