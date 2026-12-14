using System.Globalization;
using SixLabors.ImageSharp;
using SixLabors.ImageSharp.PixelFormats;
using SixLabors.ImageSharp.Processing;

namespace ColoniaVacaciones.Web.Services;

/// <summary>Obtiene una imagen de mapa centrada en el punto (OpenStreetMap/Carto) con marcador.</summary>
public class MapaImagenService
{
    private const int Zoom = 16;
    private const int TileSize = 256;
    private const int CropWidth = 460;
    private const int CropHeight = 320;

    private readonly HttpClient _http;

    public MapaImagenService(HttpClient http)
    {
        _http = http;
        if (_http.DefaultRequestHeaders.UserAgent.Count == 0)
            _http.DefaultRequestHeaders.UserAgent.ParseAdd("ColoniaVacaciones/1.0 (Sindicato Empleados de Comercio)");
    }

    public async Task<byte[]?> ObtenerAsync(double lat, double lng)
    {
        var n = 1 << Zoom;
        var worldX = (lng + 180.0) / 360.0 * n;
        var latRad = lat * Math.PI / 180.0;
        var worldY = (1.0 - Math.Log(Math.Tan(latRad) + 1.0 / Math.Cos(latRad)) / Math.PI) / 2.0 * n;

        var tileX = (int)Math.Floor(worldX);
        var tileY = (int)Math.Floor(worldY);

        // Grilla 3x3 de tiles para poder centrar el punto.
        const int grid = 3;
        using var big = new Image<Rgba32>(TileSize * grid, TileSize * grid);
        var cargados = 0;

        for (var dy = -1; dy <= 1; dy++)
        {
            for (var dx = -1; dx <= 1; dx++)
            {
                var bytes = await IntentarAsync($"https://tile.openstreetmap.org/{Zoom}/{tileX + dx}/{tileY + dy}.png")
                            ?? await IntentarAsync($"https://basemaps.cartocdn.com/rastertiles/voyager/{Zoom}/{tileX + dx}/{tileY + dy}.png");

                if (bytes is null) continue;

                using var tile = Image.Load<Rgba32>(bytes);
                var x0 = (dx + 1) * TileSize;
                var y0 = (dy + 1) * TileSize;

                for (var y = 0; y < Math.Min(TileSize, tile.Height); y++)
                    for (var x = 0; x < Math.Min(TileSize, tile.Width); x++)
                        big[x0 + x, y0 + y] = tile[x, y];

                cargados++;
            }
        }

        if (cargados < 3) return null;

        // Posición del punto dentro de la imagen grande.
        var pxBig = (worldX - (tileX - 1)) * TileSize;
        var pyBig = (worldY - (tileY - 1)) * TileSize;

        var left = (int)Math.Clamp(pxBig - CropWidth / 2.0, 0, big.Width - CropWidth);
        var top = (int)Math.Clamp(pyBig - CropHeight / 2.0, 0, big.Height - CropHeight);

        using var crop = big.Clone(ctx => ctx.Crop(new Rectangle(left, top, CropWidth, CropHeight)));

        var mx = (int)(pxBig - left);
        var my = (int)(pyBig - top);
        DibujarMarcador(crop, mx, my);

        using var ms = new MemoryStream();
        crop.SaveAsPng(ms);
        return ms.ToArray();
    }

    private async Task<byte[]?> IntentarAsync(string url)
    {
        try
        {
            using var cts = new CancellationTokenSource(TimeSpan.FromSeconds(8));
            using var resp = await _http.GetAsync(url, cts.Token);
            if (!resp.IsSuccessStatusCode) return null;

            var bytes = await resp.Content.ReadAsByteArrayAsync(cts.Token);
            if (bytes.Length < 500) return null;
            if (bytes.Length > 4 && bytes[0] == (byte)'<') return null;

            return bytes;
        }
        catch
        {
            return null;
        }
    }

    private static void DibujarMarcador(Image<Rgba32> img, int px, int py)
    {
        for (var dy = -11; dy <= 11; dy++)
        {
            for (var dx = -11; dx <= 11; dx++)
            {
                var cx = px + dx;
                var cy = py + dy;
                if (cx < 0 || cy < 0 || cx >= img.Width || cy >= img.Height) continue;

                var dist = Math.Sqrt(dx * dx + dy * dy);
                if (dist <= 11) img[cx, cy] = new Rgba32(255, 255, 255, 255);
                if (dist <= 8) img[cx, cy] = new Rgba32(220, 38, 38, 255);
            }
        }
    }
}

