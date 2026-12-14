using QuestPDF.Fluent;
using QuestPDF.Helpers;
using QuestPDF.Infrastructure;

namespace ColoniaVacaciones.Web.Services;

public class FichaPdfDatos
{
    // Titular
    public string Titular { get; set; } = "";
    public string? TitularDni { get; set; }
    public string? TitularCuil { get; set; }
    public string? TitularDomicilio { get; set; }
    public string? TitularTelefono { get; set; }
    public byte[]? TitularFoto { get; set; }

    // Niño
    public string Nino { get; set; } = "";
    public string Dni { get; set; } = "";
    public int Edad { get; set; }
    public string Sexo { get; set; } = "";
    public string? Domicilio { get; set; }
    public string? Barrio { get; set; }
    public string? Localidad { get; set; }
    public string? TallaRemera { get; set; }
    public double? Latitud { get; set; }
    public double? Longitud { get; set; }
    public byte[]? MapaImagen { get; set; }
    public string? TelefonoPadre { get; set; }
    public string? TelefonoMadre { get; set; }
    public byte[]? NinoFoto { get; set; }

    // Ficha médica
    public string? GrupoSanguineo { get; set; }
    public string? ObraSocial { get; set; }
    public bool SabeNadar { get; set; }
    public bool EsDiabetico { get; set; }
    public bool EsAsmatico { get; set; }
    public bool EsAlergico { get; set; }
    public string? Alergias { get; set; }
    public bool TieneOtraEnfermedad { get; set; }
    public string? OtraEnfermedadDetalle { get; set; }
    public bool EstaMedicado { get; set; }
    public bool UsaAnteojos { get; set; }
    public string? MedicacionDetalle { get; set; }
    public string? Observaciones { get; set; }

    // Contingente / costo
    public string? Contingentes { get; set; }
    public decimal? Costo { get; set; }

    // Firma
    public byte[]? Firma { get; set; }
    public string? FirmadoPor { get; set; }
    public DateTime? FirmadoEn { get; set; }
}

public class FichaPdfService
{
    private readonly IWebHostEnvironment _env;
    private byte[]? _logo;

    public FichaPdfService(IWebHostEnvironment env) => _env = env;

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

    public byte[] Generar(FichaPdfDatos d)
    {
        QuestPDF.Settings.License = LicenseType.Community;

        var ahora = DateTime.Now;
        var fem = EsFemenino(d.Sexo);
        var fondoNino = fem ? Colors.Pink.Lighten4 : Colors.LightBlue.Lighten4;
        var textoNino = fem ? Colors.Pink.Darken3 : Colors.Blue.Darken3;

        return Document.Create(container =>
        {
            container.Page(page =>
            {
                page.Size(PageSizes.A4);
                page.Margin(22);
                page.DefaultTextStyle(t => t.FontSize(8).FontColor(Colors.Grey.Darken3));

                page.Header().Column(h =>
                {
                    h.Item().Row(row =>
                    {
                        if (Logo is not null)
                            row.ConstantItem(52).Image(Logo);

                        row.RelativeItem().PaddingLeft(10).Column(col =>
                        {
                            col.Item().Text("SINDICATO EMPLEADOS DE COMERCIO").Bold().FontSize(12).FontColor(Colors.Blue.Darken3);
                            col.Item().Text("SANTIAGO DEL ESTERO").Bold().FontSize(12).FontColor(Colors.Blue.Darken3);
                            col.Item().Text("ENTRE RIOS 235 - CAPITAL, SANTIAGO DEL ESTERO").FontSize(7).FontColor(Colors.Grey.Darken2);
                            col.Item().Text("Tel: | WATSAPP 3856178125").FontSize(7).FontColor(Colors.Grey.Darken2);
                        });

                        row.ConstantItem(125).AlignRight().Column(col =>
                        {
                            col.Item().Text($"Fecha de Emisión: {ahora:dd/MM/yyyy}").FontSize(7.2f);
                            col.Item().Text($"Hora: {ahora:HH:mm}").FontSize(7.2f);
                        });
                    });

                    h.Item().PaddingTop(5).Height(1.5f).Background(Colors.Blue.Darken3);
                    h.Item().PaddingTop(3).Text("SUBSECRETARIA GENERAL - COLONIA DE VACACIONES 2027").FontSize(8).FontColor(Colors.Grey.Darken2);
                });

                page.Content().PaddingTop(6).Column(col =>
                {
                    col.Item().Text("FICHA PERSONAL").Bold().FontSize(16).FontColor(Colors.Black);
                    col.Item().PaddingTop(1).Height(0.8f).Background(Colors.Grey.Lighten2);

                    col.Item().PaddingTop(6).Row(row =>
                    {
                        row.RelativeItem().Background(Colors.Grey.Lighten4).Padding(6).Row(r =>
                        {
                            if (d.TitularFoto is not null)
                                r.ConstantItem(34).Image(d.TitularFoto);
                            else
                                r.ConstantItem(34).Column(c => c.Item()
                                    .Width(34).Height(34)
                                    .Background(Colors.Grey.Lighten2)
                                    .Padding(5)
                                    .Svg(IconoPersona));

                            r.RelativeItem().PaddingLeft(7).Column(c =>
                            {
                                c.Item().Text("DATOS DEL TITULAR").Bold().FontColor(Colors.Blue.Darken3).FontSize(8.5f);
                                c.Item().Text($"Nombre: {d.Titular}");
                                c.Item().Text($"DNI: {d.TitularDni}");
                                c.Item().Text($"Teléfono: {d.TitularTelefono}");
                            });
                        });

                        row.ConstantItem(10);

                        row.RelativeItem().Background(fondoNino).Padding(6).Row(r =>
                        {
                            if (d.NinoFoto is not null)
                                r.ConstantItem(34).Image(d.NinoFoto);
                            else
                                r.ConstantItem(34).Column(c => c.Item()
                                    .Width(34).Height(34)
                                    .Background(Colors.Grey.Lighten2)
                                    .Padding(5)
                                    .Svg(IconoPersona));

                            r.RelativeItem().PaddingLeft(7).Column(c =>
                            {
                                c.Item().Text("DATOS DEL NIÑO/A").Bold().FontColor(textoNino).FontSize(8.5f);
                                c.Item().Text($"Nombre: {d.Nino}");
                                c.Item().Text($"DNI: {d.Dni}   Edad: {d.Edad} años");
                                c.Item().Text($"Sexo: {d.Sexo}");
                                c.Item().Text($"Talla de remera: {d.TallaRemera ?? "-"}");
                            });
                        });
                    });

                    col.Item().PaddingTop(6).Text($"Domicilio de retiro del NIÑO/A: {d.Domicilio}   ·   Barrio: {d.Barrio}   ·   {d.Localidad}").FontSize(10).FontColor(Colors.Black).SemiBold();

                    if (d.Latitud is not null && d.Longitud is not null)
                    {
                        var urlMapa = $"https://maps.google.com/?q={d.Latitud:0.######},{d.Longitud:0.######}";
                        col.Item().Text(t =>
                        {
                            t.Span("Verificado por Google: ").FontSize(9.5f).SemiBold();
                            t.Hyperlink($"{d.Latitud:0.######}, {d.Longitud:0.######}", urlMapa).FontSize(9.5f).SemiBold().FontColor(Colors.Blue.Darken3).Underline();
                        });
                    }

                    col.Item().PaddingTop(3).Row(r =>
                    {
                        if (d.MapaImagen is not null)
                        {
                            r.ConstantItem(300).Column(c =>
                            {
                                c.Item().Border(0.8f).BorderColor(Colors.Grey.Lighten1).Image(d.MapaImagen);
                                c.Item().Text("Domicilio de retiro (mapa)").FontSize(7.5f).FontColor(Colors.Grey.Darken1);
                            });
                        }

                        r.RelativeItem().PaddingLeft(d.MapaImagen is not null ? 12f : 0f).Column(c =>
                        {
                            c.Item().Row(rr =>
                            {
                                rr.ConstantItem(14).Svg(IconoWhatsApp);
                                rr.RelativeItem().PaddingLeft(5).Text("Teléfono").Bold().FontColor(Colors.Green.Darken2).FontSize(9.5f);
                            });
                            c.Item().PaddingTop(3).Text($"PAPÁ: {d.TelefonoPadre}").FontSize(9.5f);
                            c.Item().Text($"MAMÁ: {d.TelefonoMadre}").FontSize(9.5f);
                        });
                    });

                    col.Item().PaddingTop(6).Text("FICHA MÉDICA").Bold().FontSize(9.5f).FontColor(Colors.Blue.Darken3);
                    col.Item().PaddingTop(1).Height(0.8f).Background(Colors.Grey.Lighten2);

                    col.Item().PaddingTop(2).Table(table =>
                    {
                        table.ColumnsDefinition(c =>
                        {
                            c.ConstantColumn(78);
                            c.RelativeColumn();
                            c.ConstantColumn(78);
                            c.RelativeColumn();
                        });

                        void Fila(string etiqueta, string valor)
                        {
                            table.Cell().Background(Colors.Grey.Lighten4).Padding(2.5f).Text(etiqueta).Bold().FontColor(Colors.Grey.Darken3).FontSize(7);
                            table.Cell().Background(Colors.White).Padding(2.5f).Text(valor).FontSize(7);
                        }

                        Fila("Diabético", Si(d.EsDiabetico));
                        Fila("Asmático", Si(d.EsAsmatico));
                        Fila("Alérgico", Si(d.EsAlergico));
                        Fila("Sabe nadar", Si(d.SabeNadar));
                        Fila("Grupo sanguíneo", d.GrupoSanguineo ?? "-");
                        Fila("Obra social", d.ObraSocial ?? "-");
                        Fila("Alergias", d.Alergias ?? "-");
                        Fila("Otra enfermedad", d.TieneOtraEnfermedad ? $"SÍ - {d.OtraEnfermedadDetalle}" : "NO");
                        Fila("Medicado", d.EstaMedicado ? $"SÍ - {d.MedicacionDetalle}" : "NO");
            Fila("Usa anteojos", Si(d.UsaAnteojos));
                        Fila("Observaciones", d.Observaciones ?? "-");
                    });

                    col.Item().PaddingTop(6).Text("CONTINGENTE / COSTO").Bold().FontSize(9.5f).FontColor(Colors.Blue.Darken3);
                    col.Item().PaddingTop(1).Height(0.8f).Background(Colors.Grey.Lighten2);

                    col.Item().PaddingTop(3).Text($"Contingente(s): {d.Contingentes}").FontSize(9);
                    if (d.Costo is not null)
                        col.Item().Text($"Costo de la inscripción: $ {d.Costo.Value:N0}").FontSize(9).SemiBold();

                    col.Item().PaddingTop(8).Text("Acepto conforme todas las prácticas deportivas a realizar bajo mi exclusiva responsabilidad.").FontSize(8).Italic();

                    if (d.Firma is not null)
                    {
                        col.Item().PaddingTop(6).Row(r =>
                        {
                            r.ConstantItem(140).Column(c =>
                            {
                                c.Item().Image(d.Firma);
                                c.Item().Height(0.8f).Background(Colors.Grey.Medium);
                                c.Item().Text($"Firmado por: {d.FirmadoPor}").FontSize(7);
                                c.Item().Text($"{d.FirmadoEn:dd/MM/yyyy HH:mm}").FontSize(7);
                            });
                            r.RelativeItem();
                        });
                    }
                    else
                    {
                        col.Item().PaddingTop(8).Text("FICHA NO FIRMADA").Bold().FontSize(9).FontColor(Colors.Red.Medium);
                    }
                });

                page.Footer().AlignCenter().Text("Página 1 de 1").FontSize(7.5f).FontColor(Colors.Grey.Darken2);
            });
        }).GeneratePdf();
    }

    private static string Si(bool v) => v ? "SÍ" : "NO";

    private static bool EsFemenino(string? sexo)
    {
        var s = (sexo ?? "").Trim().ToUpperInvariant();
        return s.StartsWith("F") || s.Contains("MUJER") || s.Contains("FEM");
    }

    private const string IconoPersona =
        "<svg xmlns='http://www.w3.org/2000/svg' viewBox='0 0 24 24'>" +
        "<path fill='#B0BEC5' d='M12 12a5 5 0 1 0-5-5 5 5 0 0 0 5 5zm0 2c-4.42 0-8 2.24-8 5v1h16v-1c0-2.76-3.58-5-8-5z'/>" +
        "</svg>";

    private const string IconoWhatsApp =
        "<svg xmlns='http://www.w3.org/2000/svg' viewBox='0 0 24 24'>" +
        "<circle cx='12' cy='12' r='12' fill='#25D366'/>" +
        "<path d='M6.62 10.79c1.44 2.83 3.76 5.14 6.59 6.59l2.2-2.2c.27-.27.67-.36 1.02-.24 1.12.37 2.33.57 3.57.57.55 0 1 .45 1 1V20c0 .55-.45 1-1 1-9.39 0-17-7.61-17-17 0-.55.45-1 1-1h3.5c.55 0 1 .45 1 1 0 1.25.2 2.45.57 3.57.11.35.03.74-.25 1.02l-2.2 2.2z' fill='#fff'/>" +
        "</svg>";
}
