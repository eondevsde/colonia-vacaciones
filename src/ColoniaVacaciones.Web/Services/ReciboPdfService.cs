using ColoniaVacaciones.Web.Domain;
using QuestPDF.Fluent;
using QuestPDF.Helpers;
using QuestPDF.Infrastructure;

namespace ColoniaVacaciones.Web.Services;

public class ReciboPdfDatos
{
    public string Numero { get; set; } = "";
    public DateTime Fecha { get; set; } = DateTime.Now;
    public string RecibidoPor { get; set; } = "";
    public string Titular { get; set; } = "";
    public string? TitularDni { get; set; }
    public string? TitularNroSocio { get; set; }
    public List<string> Ninos { get; set; } = new();
    public string? Contingentes { get; set; }
    public string Concepto { get; set; } = "";
    public decimal Monto { get; set; }
    public FormaPago FormaPago { get; set; } = FormaPago.Efectivo;
}

public class ReciboPdfService
{
    private readonly IWebHostEnvironment _env;
    private byte[]? _logo;

    public ReciboPdfService(IWebHostEnvironment env) => _env = env;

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

    public byte[] Generar(ReciboPdfDatos d)
    {
        QuestPDF.Settings.License = LicenseType.Community;

        var alto = Math.Clamp(140 + 6 * Math.Max(1, d.Ninos.Count), 150, 340);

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
                        col.Item().AlignCenter().Width(34).Image(Logo);

                    col.Item().AlignCenter().Text("SINDICATO EMPLEADOS").Bold().FontSize(11);
                    col.Item().AlignCenter().Text("DE COMERCIO").Bold().FontSize(11);
                    col.Item().AlignCenter().Text("SANTIAGO DEL ESTERO").FontSize(9.5f);

                    col.Item().PaddingTop(2).Height(0.5f).Background(Colors.Grey.Medium);

                    col.Item().AlignCenter().PaddingTop(3).Text($"RECIBO N° {d.Numero}").Bold().FontSize(14);
                    col.Item().AlignCenter().Text($"{d.Fecha:dd/MM/yyyy HH:mm}").FontSize(9.5f);

                    col.Item().PaddingTop(2).Height(0.5f).Background(Colors.Grey.Medium);

                    col.Item().PaddingTop(3).Text($"Titular: {d.Titular}").FontSize(10);
                    if (!string.IsNullOrWhiteSpace(d.TitularDni))
                        col.Item().Text($"DNI: {d.TitularDni}").FontSize(10);
                    if (!string.IsNullOrWhiteSpace(d.TitularNroSocio))
                        col.Item().Text($"Socio N°: {d.TitularNroSocio}").FontSize(10);
                    if (!string.IsNullOrWhiteSpace(d.Contingentes))
                        col.Item().Text($"Contingente(s): {d.Contingentes}").FontSize(10);

                    col.Item().PaddingTop(2).Height(0.5f).Background(Colors.Grey.Medium);

                    if (d.Ninos.Count > 0)
                    {
                        col.Item().PaddingTop(2).Text($"Inscriptos ({d.Ninos.Count}):").Bold().FontSize(10);
                        foreach (var n in d.Ninos)
                            col.Item().Text($"- {n}").FontSize(9);

                        col.Item().PaddingTop(2).Height(0.5f).Background(Colors.Grey.Medium);
                    }

                    col.Item().PaddingTop(2).Text($"Concepto: {d.Concepto}").FontSize(10);

                    col.Item().PaddingTop(3).Height(0.5f).Background(Colors.Grey.Medium);
                    col.Item().AlignCenter().PaddingTop(2).Text($"TOTAL: $ {d.Monto:N0}").Bold().FontSize(16);
                    col.Item().PaddingTop(2).Height(0.5f).Background(Colors.Grey.Medium);

                    col.Item().PaddingTop(3).Text($"Recibido por: {d.RecibidoPor}").FontSize(9.5f);
                    col.Item().Text($"Forma de pago: {(d.FormaPago == FormaPago.Transferencia ? "Transferencia" : "Efectivo")}").FontSize(9.5f).Bold();

                    col.Item().PaddingTop(14).Height(0.5f).Background(Colors.Grey.Medium);
                    col.Item().AlignCenter().Text("Firma").FontSize(9);
                    col.Item().AlignCenter().PaddingTop(2).Text("Colonia de Vacaciones 2027").FontSize(8).FontColor(Colors.Grey.Darken1);
                });
            });
        }).GeneratePdf();
    }

    /// <summary>Genera el recibo de un movimiento de caja ya registrado (para reimprimirlo desde el historial).</summary>
    public byte[] GenerarDesdeMovimiento(MovimientoCaja m, string recibidoPor)
    {
        // Los nombres vienen separados por " | " (un niño por línea). Los recibos viejos usaban ", ".
        var ninos = string.IsNullOrWhiteSpace(m.NinoNombre)
            ? new List<string>()
            : m.NinoNombre.Contains(" | ")
                ? m.NinoNombre.Split(" | ", StringSplitOptions.RemoveEmptyEntries).Select(n => n.Trim()).ToList()
                : new List<string> { m.NinoNombre.Trim() };

        return Generar(new ReciboPdfDatos
        {
            Numero = m.NumeroRecibo,
            Fecha = m.FechaHora,
            RecibidoPor = recibidoPor,
            Titular = m.TitularNombre ?? "",
            TitularDni = m.TitularDni,
            TitularNroSocio = m.TitularNroSocio,
            Ninos = ninos,
            Concepto = m.Concepto,
            Monto = m.Monto,
            FormaPago = m.FormaPago
        });
    }
}
