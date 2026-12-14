using System.Globalization;
using System.Text.Json;

namespace ColoniaVacaciones.Web.Services;

public class RutaResultado
{
    public double DistanciaKm { get; set; }
    public int DuracionMin { get; set; }
    public List<double> DistanciasLegKm { get; set; } = new();
}

/// <summary>Distancias reales de manejo entre paradas (OSRM público).</summary>
public class RutaService
{
    private readonly HttpClient _http;

    public RutaService(HttpClient http)
    {
        _http = http;
        if (_http.DefaultRequestHeaders.UserAgent.Count == 0)
            _http.DefaultRequestHeaders.UserAgent.ParseAdd("ColoniaVacaciones/1.0 (Sindicato Empleados de Comercio)");
    }

    public async Task<RutaResultado?> CalcularAsync(IReadOnlyList<(double Lat, double Lng)> puntos)
    {
        if (puntos.Count < 2) return null;

        try
        {
            var coords = string.Join(";", puntos.Select(p =>
                $"{p.Lng.ToString(CultureInfo.InvariantCulture)},{p.Lat.ToString(CultureInfo.InvariantCulture)}"));

            var url = $"https://router.project-osrm.org/route/v1/driving/{coords}?overview=false&steps=false";

            using var cts = new CancellationTokenSource(TimeSpan.FromSeconds(10));
            using var resp = await _http.GetAsync(url, cts.Token);
            if (!resp.IsSuccessStatusCode) return null;

            await using var stream = await resp.Content.ReadAsStreamAsync(cts.Token);
            using var doc = await JsonDocument.ParseAsync(stream, cancellationToken: cts.Token);

            if (!doc.RootElement.TryGetProperty("routes", out var routes) || routes.GetArrayLength() == 0)
                return null;

            var route = routes[0];

            var resultado = new RutaResultado
            {
                DistanciaKm = route.GetProperty("distance").GetDouble() / 1000.0,
                DuracionMin = (int)Math.Ceiling(route.GetProperty("duration").GetDouble() / 60.0)
            };

            if (route.TryGetProperty("legs", out var legs))
            {
                foreach (var leg in legs.EnumerateArray())
                    resultado.DistanciasLegKm.Add(leg.GetProperty("distance").GetDouble() / 1000.0);
            }

            return resultado;
        }
        catch
        {
            return null;
        }
    }
}
