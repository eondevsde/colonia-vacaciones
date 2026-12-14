using SixLabors.ImageSharp;
using SixLabors.ImageSharp.Formats.Jpeg;
using SixLabors.ImageSharp.Processing;

namespace ColoniaVacaciones.Web.Services;

/// <summary>
/// Fotos desde el file server del sindicato, replicando la lógica de SIGESWEB.
/// El file server devuelve BMP (~280 KB) con extensión .png; se convierten a JPEG 320×320
/// y se cachean 12 h en memoria (máx. 3000).
/// </summary>
public sealed class FotoService
{
    private const string UrlPorDefecto = "https://fileserver.secsantiago.com.ar/api/v1/download/";
    private const int LadoFinal = 320;
    private const int CalidadJpeg = 82;
    private const int MaximoEnCache = 3000;
    private static readonly TimeSpan VigenciaCache = TimeSpan.FromHours(12);
    private static readonly HttpClient Http = new() { Timeout = TimeSpan.FromSeconds(15) };
    private static readonly Dictionary<string, (byte[] Datos, DateTime Vence)> Cache = new(StringComparer.Ordinal);
    private static readonly object Candado = new();

    private readonly Uri _baseUrl;
    private readonly string _carpetaLocal;
    private readonly ILogger<FotoService> _logger;

    public FotoService(IConfiguration configuration, ILogger<FotoService> logger)
    {
        _logger = logger;

        var configurada = configuration["Carnet:FotosUrl"];
        var texto = string.IsNullOrWhiteSpace(configurada) ? UrlPorDefecto : configurada!;
        _baseUrl = texto.EndsWith('/') ? new Uri(texto) : new Uri(texto + "/");

        var ruta = configuration["Carnet:FotosRuta"];
        _carpetaLocal = string.IsNullOrWhiteSpace(ruta)
            ? Path.Combine(Directory.GetCurrentDirectory(), "App_Data", "fotos")
            : ruta!;
    }

    /// <summary>Foto del socio titular por CUIL (solo dígitos).</summary>
    public async Task<byte[]?> ObtenerTitularAsync(string cuilStr, CancellationToken ct = default)
    {
        var cuil = SoloDigitos(cuilStr);
        if (cuil.Length == 0)
            return null;

        var local = await LeerLocalAsync("titulares", cuil, ct);
        if (local is not null)
            return local;

        return await ObtenerAsync($"titulares_{cuil}.png", $"titular:{cuil}", ct);
    }

    /// <summary>Foto del hijo/beneficiario por MAEFLIA_CODFLIAR.</summary>
    public async Task<byte[]?> ObtenerBeneficiarioAsync(long codFamiliar, CancellationToken ct = default)
    {
        if (codFamiliar <= 0)
            return null;

        var local = await LeerLocalAsync("beneficiarios", codFamiliar.ToString(), ct);
        if (local is not null)
            return local;

        return await ObtenerAsync($"Beneficiarios_{codFamiliar}.png", $"benef:{codFamiliar}", ct);
    }

    private async Task<byte[]?> LeerLocalAsync(string carpeta, string id, CancellationToken ct)
    {
        var ruta = Path.Combine(_carpetaLocal, carpeta, $"{id}.jpg");

        if (!File.Exists(ruta))
            return null;

        try
        {
            return await File.ReadAllBytesAsync(ruta, ct);
        }
        catch (IOException ex)
        {
            _logger.LogWarning(ex, "No se pudo leer la foto local {Ruta}", ruta);
            return null;
        }
    }

    private async Task<byte[]?> ObtenerAsync(string archivo, string clave, CancellationToken ct)
    {
        if (TratarDeCache(clave, out var cacheada))
            return cacheada;

        try
        {
            using var respuesta = await Http.GetAsync(new Uri(_baseUrl, archivo), ct);

            if (!respuesta.IsSuccessStatusCode)
            {
                _logger.LogDebug("Sin foto para {Clave} ({Estado})", clave, (int)respuesta.StatusCode);
                return null;
            }

            await using var original = await respuesta.Content.ReadAsStreamAsync(ct);
            var jpeg = await ConvertirAsync(original, ct);

            if (jpeg is null)
                return null;

            GuardarEnCache(clave, jpeg);
            return jpeg;
        }
        catch (OperationCanceledException)
        {
            throw;
        }
        catch (Exception ex)
        {
            _logger.LogWarning(ex, "No se pudo obtener la foto {Clave}", clave);
            return null;
        }
    }

    private static async Task<byte[]?> ConvertirAsync(Stream original, CancellationToken ct)
    {
        try
        {
            using var imagen = await Image.LoadAsync(original, ct);

            imagen.Mutate(x => x.Resize(new ResizeOptions
            {
                Size = new Size(LadoFinal, LadoFinal),
                Mode = ResizeMode.Crop,
                Position = AnchorPositionMode.Center
            }));

            using var salida = new MemoryStream();
            await imagen.SaveAsJpegAsync(salida, new JpegEncoder { Quality = CalidadJpeg }, ct);

            return salida.ToArray();
        }
        catch (UnknownImageFormatException)
        {
            return null;
        }
    }

    private static bool TratarDeCache(string clave, out byte[]? datos)
    {
        lock (Candado)
        {
            if (Cache.TryGetValue(clave, out var entrada))
            {
                if (entrada.Vence > DateTime.UtcNow)
                {
                    datos = entrada.Datos;
                    return true;
                }
                Cache.Remove(clave);
            }
        }

        datos = null;
        return false;
    }

    private static void GuardarEnCache(string clave, byte[] datos)
    {
        lock (Candado)
        {
            if (Cache.Count >= MaximoEnCache)
                Cache.Clear();

            Cache[clave] = (datos, DateTime.UtcNow.Add(VigenciaCache));
        }
    }

    private static string SoloDigitos(string? valor)
        => string.IsNullOrWhiteSpace(valor) ? "" : new string(valor.Where(char.IsDigit).ToArray());
}
