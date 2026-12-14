using QuestPDF.Fluent;
using QuestPDF.Helpers;
using QuestPDF.Infrastructure;

namespace ColoniaVacaciones.Web.Services;

public class ListadoBarrioDatos
{
    public string Contingente { get; set; } = "";
    public string Fechas { get; set; } = "";
    public List<BarrioGrupo> Grupos { get; set; } = new();
    public int Total => Grupos.Sum(g => g.Ninos.Count);
}

public class BarrioGrupo
{
    public string Barrio { get; set; } = "";
    public List<FilaNino> Ninos { get; set; } = new();
    public double DistanciaTotalKm { get; set; }
    public int TiempoEstimadoMin { get; set; }
}

public class FilaNino
{
    public string Nombre { get; set; } = "";
    public string Domicilio { get; set; } = "";
    public string Telefonos { get; set; } = "";
    public int Edad { get; set; }
    public double? Lat { get; set; }
    public double? Lng { get; set; }
    public int Orden { get; set; }
    public double DistanciaKm { get; set; }
}

public class ListadoBarrioPdfService
{
    private readonly IWebHostEnvironment _env;
    private byte[]? _logo;

    public ListadoBarrioPdfService(IWebHostEnvironment env) => _env = env;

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

    public byte[] Generar(ListadoBarrioDatos d)
    {
        QuestPDF.Settings.License = LicenseType.Community;
        var ahora = DateTime.Now;

        return Document.Create(container =>
        {
            container.Page(page =>
            {
                page.Size(PageSizes.A4);
                page.Margin(30);
                page.DefaultTextStyle(t => t.FontSize(8.5f));

                page.Header().Column(h =>
                {
                    h.Item().Row(row =>
                    {
                        if (Logo is not null)
                            row.ConstantItem(55).Image(Logo);

                        row.RelativeItem().PaddingLeft(10).Column(col =>
                        {
                            col.Item().Text("SINDICATO EMPLEADOS DE COMERCIO").Bold().FontSize(12).FontColor(Colors.Blue.Darken3);
                            col.Item().Text($"LISTADO POR BARRIO - {d.Contingente}").Bold().FontSize(11);
                            col.Item().Text($"Fechas: {d.Fechas}").FontSize(8).FontColor(Colors.Grey.Darken2);
                        });

                        row.ConstantItem(130).AlignRight().Column(col =>
                        {
                            col.Item().Text($"Emitido: {ahora:dd/MM/yyyy HH:mm}").Italic().FontSize(7.5f);
                            col.Item().Text($"Total niños: {d.Total}").FontSize(7.5f);
                        });
                    });

                    h.Item().PaddingTop(6).Height(1).Background(Colors.Grey.Medium);
                });

                page.Content().PaddingTop(8).Column(col =>
                {
                    foreach (var g in d.Grupos)
                    {
                        col.Item().PaddingTop(8).Text($"{g.Barrio} ({g.Ninos.Count})").Bold().FontSize(10).FontColor(Colors.Blue.Darken2);

                        col.Item().PaddingTop(3).Table(table =>
                        {
                            table.ColumnsDefinition(c =>
                            {
                                c.RelativeColumn(3);
                                c.RelativeColumn(5);
                                c.RelativeColumn(2);
                            });

                            table.Cell().Background(Colors.Grey.Lighten4).Padding(3).Text("Niño/a").Bold().FontSize(8);
                            table.Cell().Background(Colors.Grey.Lighten4).Padding(3).Text("Domicilio").Bold().FontSize(8);
                            table.Cell().Background(Colors.Grey.Lighten4).Padding(3).Text("Teléfonos").Bold().FontSize(8);

                            foreach (var n in g.Ninos)
                            {
                                table.Cell().Padding(3).Text($"{n.Nombre} ({n.Edad})").FontSize(7.5f);
                                table.Cell().Padding(3).Text(n.Domicilio).FontSize(7.5f);
                                table.Cell().Padding(3).Text(n.Telefonos).FontSize(7.5f);
                            }
                        });
                    }
                });

                page.Footer().AlignCenter().Text(t =>
                {
                    t.CurrentPageNumber();
                    t.Span(" / ");
                    t.TotalPages();
                });
            });
        }).GeneratePdf();
    }
}
