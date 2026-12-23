using ColoniaVacaciones.Web.Domain;
using QuestPDF.Fluent;
using QuestPDF.Helpers;
using QuestPDF.Infrastructure;

namespace ColoniaVacaciones.Web.Services;

public class CierreCajaPdfDatos
{
    public string Usuario { get; set; } = "";
    public DateTime Apertura { get; set; }
    public DateTime Cierre { get; set; }
    public decimal MontoInicial { get; set; }
    public decimal TotalMovimientos { get; set; }
    public decimal TotalTeorico { get; set; }
    public decimal TotalBonificado { get; set; }
    public decimal MontoFinal { get; set; }
    public string? Observaciones { get; set; }
    public List<MovimientoCaja> Movimientos { get; set; } = new();
    public bool MostrarExcepcionesEconomicas =>
        Movimientos.Any(m => m.EsExcepcionEconomica) || TotalBonificado > 0;
}

public class CierreCajaPdfService
{
    private readonly IWebHostEnvironment _env;
    private byte[]? _logo;

    public CierreCajaPdfService(IWebHostEnvironment env) => _env = env;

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

    private static string[] Nombres(MovimientoCaja m)
        => string.IsNullOrWhiteSpace(m.NinoNombre)
            ? Array.Empty<string>()
            : m.NinoNombre.Split(" | ", StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);

    public byte[] Generar(CierreCajaPdfDatos d)
    {
        QuestPDF.Settings.License = LicenseType.Community;

        // Alto estimado: encabezado + una línea por dato de cada movimiento + pie.
        var lineas = d.Movimientos.Sum(m => 4 + (string.IsNullOrWhiteSpace(m.TitularNombre) ? 0 : 1) + Nombres(m).Length);
        var alto = Math.Clamp(140 + lineas * 5.0f, 220, 6000);

        return Document.Create(container =>
        {
            container.Page(page =>
            {
                // Las térmicas de 80 mm tienen un ancho útil de impresión de 72 mm.
                // El PDF se arma a 72 mm con márgenes mínimos para que no se recorte a los costados.
                page.Size(72, alto, Unit.Millimetre);
                page.MarginHorizontal(0.5f, Unit.Millimetre);
                page.MarginVertical(1, Unit.Millimetre);
                page.DefaultTextStyle(t => t.FontSize(10).FontColor(Colors.Black));

                page.Content().Column(col =>
                {
                    if (Logo is not null)
                        col.Item().AlignCenter().Width(32).Image(Logo);

                    col.Item().AlignCenter().Text("SINDICATO EMPLEADOS").Bold().FontSize(11);
                    col.Item().AlignCenter().Text("DE COMERCIO").Bold().FontSize(11);
                    col.Item().AlignCenter().Text("SANTIAGO DEL ESTERO").FontSize(9.5f);

                    col.Item().PaddingTop(3).Height(0.5f).Background(Colors.Grey.Medium);
                    col.Item().AlignCenter().PaddingTop(2).Text("CIERRE DE CAJA").Bold().FontSize(14);
                    col.Item().AlignCenter().Text($"{d.Cierre:dd/MM/yyyy HH:mm}").FontSize(9.5f);
                    col.Item().Height(0.5f).Background(Colors.Grey.Medium);

                    col.Item().PaddingTop(2).Text($"Usuario: {d.Usuario}").FontSize(10);
                    col.Item().Text($"Apertura: {d.Apertura:dd/MM/yyyy HH:mm}").FontSize(10);
                    col.Item().Text($"Cierre: {d.Cierre:dd/MM/yyyy HH:mm}").FontSize(10);
                    col.Item().Height(0.5f).Background(Colors.Grey.Medium);

                    col.Item().Text($"Monto inicial: $ {d.MontoInicial:N0}").FontSize(10);

                    col.Item().PaddingTop(3).Text($"Movimientos ({d.Movimientos.Count}):").Bold().FontSize(10);

                    foreach (var m in d.Movimientos.OrderBy(x => x.FechaHora))
                    {
                        var pago = m.FormaPago == FormaPago.Transferencia ? "Transferencia" : "Efectivo";

                        col.Item().PaddingTop(3).Height(0.4f).Background(Colors.Grey.Medium);

                        // Número de recibo a la izquierda e importe a la derecha, sobre
                        // fondo blanco. La térmica convierte los fondos grises en negro
                        // sólido; por eso se separa con líneas finas y no con una franja.
                        col.Item().PaddingTop(2)
                            .PaddingVertical(1.5f).PaddingHorizontal(2)
                            .Row(r =>
                            {
                                r.RelativeItem().Text(m.NumeroRecibo).Bold().FontSize(9.5f);
                                r.ConstantItem(62).AlignRight().Text($"$ {m.Monto:N0}").Bold().FontSize(11);
                            });
                        col.Item().PaddingTop(1).Height(0.4f).Background(Colors.Grey.Medium);

                        col.Item().Text($"{m.FechaHora:HH:mm} · {pago}").FontSize(8.5f).FontColor(Colors.Grey.Darken2);

                        if (!string.IsNullOrWhiteSpace(m.TitularNombre))
                            col.Item().Text(m.TitularNombre).FontSize(9.5f);

                        var nombres = Nombres(m);
                        if (nombres.Length > 0)
                        {
                            col.Item().Text("Inscriptos:").FontSize(8.5f).FontColor(Colors.Grey.Darken2);
                            foreach (var n in nombres)
                                col.Item().PaddingLeft(2).Text($"- {n}").FontSize(9.5f);
                        }
                    }

                    col.Item().PaddingTop(3).Height(0.5f).Background(Colors.Grey.Medium);
                    col.Item().PaddingTop(2).Row(r =>
                    {
                        r.RelativeItem().Text("TOTAL COBRADO").Bold().FontSize(11);
                        r.ConstantItem(95).AlignRight().Text($"$ {d.TotalMovimientos:N0}").Bold().FontSize(14);
                    });

                    var efectivo = d.Movimientos.Where(m => m.FormaPago == FormaPago.Efectivo).Sum(m => m.Monto);
                    var transferencia = d.Movimientos.Where(m => m.FormaPago == FormaPago.Transferencia).Sum(m => m.Monto);
                    col.Item().Text($"Efectivo: $ {efectivo:N0}").FontSize(9.5f);
                    col.Item().Text($"Transferencia: $ {transferencia:N0}").FontSize(9.5f);

                    col.Item().PaddingTop(2).Row(r =>
                    {
                        r.RelativeItem().Text("MONTO FINAL").Bold().FontSize(11);
                        r.ConstantItem(95).AlignRight().Text($"$ {d.MontoFinal:N0}").Bold().FontSize(14);
                    });
                    col.Item().Height(0.5f).Background(Colors.Grey.Medium);

                    if (!string.IsNullOrWhiteSpace(d.Observaciones))
                        col.Item().PaddingTop(2).Text($"Obs.: {d.Observaciones}").FontSize(9.5f);

                    if (d.MostrarExcepcionesEconomicas)
                    {
                        col.Item().PaddingTop(4).Text("EXCEPCIONES ECONÓMICAS").Bold().FontSize(9.5f);
                        col.Item().Text($"Dinero real: $ {d.TotalMovimientos:N0}").FontSize(9.5f);
                        col.Item().Text($"Monto teórico: $ {d.TotalTeorico:N0}").FontSize(9.5f);
                        col.Item().Text($"Monto bonificado: $ {d.TotalBonificado:N0}").FontSize(9.5f);
                    }

                    col.Item().PaddingTop(30, Unit.Millimetre).Height(0.5f).Background(Colors.Grey.Medium);
                    col.Item().AlignCenter().Text("Firma del cajero").FontSize(9);
                    col.Item().AlignCenter().PaddingTop(10).Height(0.5f).Background(Colors.Grey.Medium);
                    col.Item().AlignCenter().Text("Firma del responsable").FontSize(9);
                    col.Item().AlignCenter().PaddingTop(2).Text("Colonia de Vacaciones 2027").FontSize(8).FontColor(Colors.Grey.Darken1);
                });
            });
        }).GeneratePdf();
    }
}
