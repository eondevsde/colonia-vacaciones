using ColoniaVacaciones.Web.Data;
using ColoniaVacaciones.Web.Domain;
using ColoniaVacaciones.Web.Models;
using Microsoft.EntityFrameworkCore;

namespace ColoniaVacaciones.Web.Services;

/// <summary>
/// Solicitudes de excepción de edad. La crea un Cargador (ficando Pendiente) o la
/// crea/aprueba directamente un Admin. La autorización es por niño, evento y contingente.
/// </summary>
public class AutorizacionEdadService
{
    private readonly ApplicationDbContext _db;

    public AutorizacionEdadService(ApplicationDbContext db) => _db = db;

    public async Task<List<AutorizacionEdad>> ListarPorEventoAsync(int eventoId)
    {
        return await _db.AutorizacionesEdad.AsNoTracking()
            .Include(a => a.Contingente)
            .Where(a => a.EventoId == eventoId)
            .OrderBy(a => a.Estado)
            .ThenByDescending(a => a.FechaSolicitud)
            .ToListAsync();
    }

    public async Task<AutorizacionEdad?> BuscarAutorizadaAsync(
        int eventoId,
        int contingenteId,
        DatosNinoAutorizacion nino,
        TipoExcepcionEdad tipo)
    {
        var lista = await _db.AutorizacionesEdad.AsNoTracking()
            .Where(a => a.EventoId == eventoId
                     && a.ContingenteId == contingenteId
                     && a.Tipo == tipo
                     && a.Estado == EstadoAutorizacionEdad.Autorizada)
            .OrderByDescending(a => a.FechaResolucion)
            .ToListAsync();

        return lista.FirstOrDefault(a => Coincide(a, nino));
    }

    public async Task<AutorizacionEdad?> BuscarPendienteAsync(
        int eventoId,
        int contingenteId,
        DatosNinoAutorizacion nino,
        TipoExcepcionEdad tipo)
    {
        var lista = await _db.AutorizacionesEdad.AsNoTracking()
            .Where(a => a.EventoId == eventoId
                     && a.ContingenteId == contingenteId
                     && a.Tipo == tipo
                     && a.Estado == EstadoAutorizacionEdad.Pendiente)
            .OrderByDescending(a => a.FechaSolicitud)
            .ToListAsync();

        return lista.FirstOrDefault(a => Coincide(a, nino));
    }

    public async Task<AutorizacionEdad?> BuscarUltimaRechazadaAsync(
        int eventoId,
        int contingenteId,
        DatosNinoAutorizacion nino,
        TipoExcepcionEdad tipo)
    {
        var lista = await _db.AutorizacionesEdad.AsNoTracking()
            .Where(a => a.EventoId == eventoId
                     && a.ContingenteId == contingenteId
                     && a.Tipo == tipo
                     && a.Estado == EstadoAutorizacionEdad.Rechazada)
            .OrderByDescending(a => a.FechaResolucion)
            .ToListAsync();

        return lista.FirstOrDefault(a => Coincide(a, nino));
    }

    public async Task<AutorizacionEdad> CrearSolicitudAsync(
        int eventoId,
        int contingenteId,
        TipoExcepcionEdad tipo,
        int edadAlInicio,
        DatosNinoAutorizacion nino,
        string usuarioId,
        string usuarioNombre)
    {
        var autorizada = await BuscarAutorizadaAsync(eventoId, contingenteId, nino, tipo);
        if (autorizada is not null) return autorizada;

        var pendiente = await BuscarPendienteAsync(eventoId, contingenteId, nino, tipo);
        if (pendiente is not null) return pendiente;

        var nueva = NuevaAutorizacion(eventoId, contingenteId, tipo, edadAlInicio, nino, usuarioId, usuarioNombre);
        nueva.Estado = EstadoAutorizacionEdad.Pendiente;
        _db.AutorizacionesEdad.Add(nueva);
        await _db.SaveChangesAsync();
        return nueva;
    }

    public async Task<AutorizacionEdad> AutorizarDirectoAsync(
        int eventoId,
        int contingenteId,
        TipoExcepcionEdad tipo,
        int edadAlInicio,
        DatosNinoAutorizacion nino,
        string usuarioId,
        string usuarioNombre)
    {
        var pendiente = await BuscarPendienteAsync(eventoId, contingenteId, nino, tipo);
        if (pendiente is not null)
        {
            var tracked = await _db.AutorizacionesEdad.FirstAsync(a => a.Id == pendiente.Id);
            tracked.Estado = EstadoAutorizacionEdad.Autorizada;
            tracked.ResueltoPorUserId = usuarioId;
            tracked.ResueltoPorNombre = usuarioNombre;
            tracked.FechaResolucion = DateTime.Now;
            await _db.SaveChangesAsync();
            return tracked;
        }

        var autorizada = await BuscarAutorizadaAsync(eventoId, contingenteId, nino, tipo);
        if (autorizada is not null) return autorizada;

        var nueva = NuevaAutorizacion(eventoId, contingenteId, tipo, edadAlInicio, nino, usuarioId, usuarioNombre);
        nueva.Estado = EstadoAutorizacionEdad.Autorizada;
        nueva.ResueltoPorUserId = usuarioId;
        nueva.ResueltoPorNombre = usuarioNombre;
        nueva.FechaResolucion = DateTime.Now;
        _db.AutorizacionesEdad.Add(nueva);
        await _db.SaveChangesAsync();
        return nueva;
    }

    public async Task<bool> AutorizarAsync(int autorizacionId, string usuarioId, string usuarioNombre)
    {
        var autorizacion = await _db.AutorizacionesEdad.FirstOrDefaultAsync(a => a.Id == autorizacionId);
        if (autorizacion is null || autorizacion.Estado != EstadoAutorizacionEdad.Pendiente)
            return false;

        autorizacion.Estado = EstadoAutorizacionEdad.Autorizada;
        autorizacion.ResueltoPorUserId = usuarioId;
        autorizacion.ResueltoPorNombre = usuarioNombre;
        autorizacion.FechaResolucion = DateTime.Now;
        await _db.SaveChangesAsync();
        return true;
    }

    public async Task<bool> RechazarAsync(int autorizacionId, string usuarioId, string usuarioNombre)
    {
        var autorizacion = await _db.AutorizacionesEdad.FirstOrDefaultAsync(a => a.Id == autorizacionId);
        if (autorizacion is null || autorizacion.Estado != EstadoAutorizacionEdad.Pendiente)
            return false;

        autorizacion.Estado = EstadoAutorizacionEdad.Rechazada;
        autorizacion.ResueltoPorUserId = usuarioId;
        autorizacion.ResueltoPorNombre = usuarioNombre;
        autorizacion.FechaResolucion = DateTime.Now;
        await _db.SaveChangesAsync();
        return true;
    }

    /// <summary>Valida que una autorización aprobada sirva exactamente para este niño y contingente.</summary>
    public async Task<AutorizacionEdad?> ValidarAutorizadaAsync(
        int? autorizacionId,
        int eventoId,
        int contingenteId,
        DatosNinoAutorizacion nino,
        TipoExcepcionEdad tipo)
    {
        if (autorizacionId is not int id) return null;

        var autorizacion = await _db.AutorizacionesEdad.AsNoTracking()
            .FirstOrDefaultAsync(a => a.Id == id);
        if (autorizacion is null
            || autorizacion.Estado != EstadoAutorizacionEdad.Autorizada
            || autorizacion.EventoId != eventoId
            || autorizacion.ContingenteId != contingenteId
            || autorizacion.Tipo != tipo
            || !Coincide(autorizacion, nino))
            return null;

        return autorizacion;
    }

    public async Task VincularNinoAsync(int autorizacionId, int ninoId)
    {
        var autorizacion = await _db.AutorizacionesEdad.FirstOrDefaultAsync(a => a.Id == autorizacionId);
        if (autorizacion is not null && autorizacion.NinoId is null)
        {
            autorizacion.NinoId = ninoId;
            await _db.SaveChangesAsync();
        }
    }

    private static AutorizacionEdad NuevaAutorizacion(
        int eventoId,
        int contingenteId,
        TipoExcepcionEdad tipo,
        int edadAlInicio,
        DatosNinoAutorizacion nino,
        string usuarioId,
        string usuarioNombre)
    {
        return new AutorizacionEdad
        {
            EventoId = eventoId,
            ContingenteId = contingenteId,
            NinoId = nino.NinoId,
            NinoApellido = (nino.Apellido ?? "").Trim(),
            NinoNombre = (nino.Nombre ?? "").Trim(),
            NinoDni = string.IsNullOrWhiteSpace(nino.Dni) ? null : nino.Dni.Trim(),
            FechaNacimiento = nino.FechaNacimiento,
            EdadAlInicio = edadAlInicio,
            EsSocio = nino.EsSocio,
            EsSocioTitular = nino.EsSocioTitular,
            Tipo = tipo,
            SolicitadoPorUserId = usuarioId,
            SolicitadoPorNombre = usuarioNombre,
            FechaSolicitud = DateTime.Now
        };
    }

    private static bool Coincide(AutorizacionEdad autorizacion, DatosNinoAutorizacion nino)
    {
        // Si ambos tienen NinoId, es la referencia más fuerte.
        if (autorizacion.NinoId is int authNinoId && nino.NinoId is int ninoId)
            return authNinoId == ninoId;

        var authDni = (autorizacion.NinoDni ?? "").Trim();
        var ninoDni = (nino.Dni ?? "").Trim();
        if (authDni.Length > 0 && ninoDni.Length > 0)
        {
            return string.Equals(authDni, ninoDni, StringComparison.OrdinalIgnoreCase)
                && autorizacion.FechaNacimiento?.Date == nino.FechaNacimiento?.Date;
        }

        // Si no hay DNI, usar nombre y fecha de nacimiento.
        return string.Equals((autorizacion.NinoApellido ?? "").Trim(), (nino.Apellido ?? "").Trim(), StringComparison.OrdinalIgnoreCase)
            && string.Equals((autorizacion.NinoNombre ?? "").Trim(), (nino.Nombre ?? "").Trim(), StringComparison.OrdinalIgnoreCase)
            && autorizacion.FechaNacimiento?.Date == nino.FechaNacimiento?.Date;
    }
}
