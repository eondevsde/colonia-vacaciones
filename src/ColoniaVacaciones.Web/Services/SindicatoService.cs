using ColoniaVacaciones.Web.Data.Sindicato;
using ColoniaVacaciones.Web.Models;
using Microsoft.EntityFrameworkCore;

namespace ColoniaVacaciones.Web.Services;

/// <summary>Consultas de solo lectura sobre la base del sindicato (socios e hijos).</summary>
public class SindicatoService
{
    private readonly SindicatoDbContext _db;

    public SindicatoService(SindicatoDbContext db) => _db = db;

    /// <summary>Busca un socio por CUIL (numérico o string) o por documento.</summary>
    public async Task<MaeSoc?> BuscarSocioAsync(string termino)
    {
        var t = (termino ?? "").Trim();
        if (t.Length == 0)
            return null;

        return await _db.MaeSoc
            .Where(m =>
                (m.CuilStr != null && m.CuilStr.Trim() == t) ||
                (m.NroDoc != null && m.NroDoc.Trim() == t))
            .FirstOrDefaultAsync();
    }

    /// <summary>Hijos activos de un socio (PARENT 2/3/4), ordenados por fecha de nacimiento descendente.</summary>
    public async Task<List<HijoDto>> BuscarHijosAsync(double cuil)
    {
        return await (from sf in _db.SocFlia
                      join mf in _db.MaeFlia on sf.CodFliar equals mf.CodFliar
                      where sf.Cuil == cuil
                            && sf.Estado == 1
                            && (sf.Parent == 2 || sf.Parent == 3 || sf.Parent == 4)
                      orderby mf.FecNac descending
                      select new HijoDto
                      {
                          CodFamiliar = mf.CodFliar,
                          Apellido = mf.Apellido.Trim(),
                          Nombre = mf.Nombre.Trim(),
                          FechaNacimiento = mf.FecNac,
                          Sexo = mf.Sexo,
                          NumDoc = mf.NroDoc.ToString(),
                          Parent = sf.Parent
                      }).ToListAsync();
    }

    /// <summary>
    /// Todos los hijos cargados de un socio, estén activos o no en el sindicato.
    /// Se usa para precargar familias de ex socios que se inscriben como particulares.
    /// </summary>
    public async Task<List<HijoDto>> BuscarHijosTodosAsync(double cuil)
    {
        return await (from sf in _db.SocFlia
                      join mf in _db.MaeFlia on sf.CodFliar equals mf.CodFliar
                      where sf.Cuil == cuil
                            && (sf.Parent == 2 || sf.Parent == 3 || sf.Parent == 4)
                      orderby mf.FecNac descending
                      select new HijoDto
                      {
                          CodFamiliar = mf.CodFliar,
                          Apellido = mf.Apellido.Trim(),
                          Nombre = mf.Nombre.Trim(),
                          FechaNacimiento = mf.FecNac,
                          Sexo = mf.Sexo,
                          NumDoc = mf.NroDoc.ToString(),
                          Parent = sf.Parent
                      }).ToListAsync();
    }

    /// <summary>
    /// Busca por DNI de un niño: encuentra al titular (socio) y devuelve el titular con TODOS sus hijos,
    /// clasificando al socio según soccen (activo/pasivo/no socio).
    /// </summary>
    public async Task<List<SocioConHijos>> BuscarSocioPorDniHijoAsync(string dni)
    {
        var t = (dni ?? "").Trim();
        if (!long.TryParse(t, out var nro))
            return new();

        var coincidencias = await (from mf in _db.MaeFlia
                                   join sf in _db.SocFlia on mf.CodFliar equals sf.CodFliar
                                   join ms in _db.MaeSoc on sf.Cuil equals ms.Cuil
                                   where mf.NroDoc == nro
                                   select new { mf, sf, ms }).ToListAsync();

        var socios = coincidencias
            .Select(c => c.ms)
            .GroupBy(s => s.Cuil)
            .Select(g => g.First())
            .ToList();

        if (socios.Count == 0)
            return new();

        var cuils = socios.Select(s => s.Cuil).ToList();
        var soccenList = await _db.Soccen.Where(s => cuils.Contains(s.Cuil)).ToListAsync();
        var soccenPorCuil = soccenList
            .GroupBy(s => s.Cuil)
            .ToDictionary(g => g.Key, g => g.First());

        var resultado = new List<SocioConHijos>();
        foreach (var socio in socios)
        {
            soccenPorCuil.TryGetValue(socio.Cuil, out var sc);
            var esSocio = sc is not null && sc.Estado == 1 && sc.Despedido != 1;
            var tieneNro = !string.IsNullOrWhiteSpace(socio.NroAfil) && socio.NroAfil.Trim() != "0";

            resultado.Add(new SocioConHijos
            {
                Socio = socio,
                EsSocio = esSocio,
                SocioActivo = esSocio && tieneNro,
                Hijos = await BuscarHijosAsync(socio.Cuil)
            });
        }

        return resultado;
    }

    /// <summary>Busca un socio por DNI/CUIL y devuelve su estado (activo/pasivo) + sus hijos.</summary>
    public async Task<SocioConHijos?> BuscarSocioConEstadoAsync(string termino)
    {
        var socio = await BuscarSocioAsync(termino);
        if (socio is null)
            return null;

        var soccen = await _db.Soccen.FirstOrDefaultAsync(s => s.Cuil == socio.Cuil);
        var esSocio = soccen is not null && soccen.Estado == 1 && soccen.Despedido != 1;
        var tieneNro = !string.IsNullOrWhiteSpace(socio.NroAfil) && socio.NroAfil.Trim() != "0";

        return new SocioConHijos
        {
            Socio = socio,
            EsSocio = esSocio,
            SocioActivo = esSocio && tieneNro,
            Hijos = await BuscarHijosAsync(socio.Cuil)
        };
    }
}
