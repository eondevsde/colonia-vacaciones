using ColoniaVacaciones.Web.Data;
using ColoniaVacaciones.Web.Domain;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using System.Collections.Concurrent;

namespace ColoniaVacaciones.Web.Services;

public sealed class ResultadoExcepcionEconomica
{
    public bool Ok { get; init; }
    public string? Error { get; init; }
    public ExcepcionEconomicaInscripcion? Excepcion { get; init; }
    public MovimientoCaja? Movimiento { get; init; }

    public static ResultadoExcepcionEconomica Falla(string error) => new() { Ok = false, Error = error };

    public static ResultadoExcepcionEconomica Exito(ExcepcionEconomicaInscripcion excepcion, MovimientoCaja? movimiento = null)
        => new() { Ok = true, Excepcion = excepcion, Movimiento = movimiento };
}

/// <summary>
/// Circuito auditable de excepciones económicas por inscripción. La autorización
/// fija el monto final y el cobro se registra una sola vez.
/// </summary>
public class ExcepcionEconomicaService
{
    private readonly ApplicationDbContext _db;
    private readonly CajaService _cajas;
    private readonly UserManager<ApplicationUser> _users;
    private static readonly ConcurrentDictionary<int, SemaphoreSlim> _cobrosEnCurso = new();

    public ExcepcionEconomicaService(ApplicationDbContext db, CajaService cajas, UserManager<ApplicationUser> users)
    {
        _db = db;
        _cajas = cajas;
        _users = users;
    }

    public static decimal PrecioMaximo(Inscripcion inscripcion)
        => inscripcion.EsSocio
            ? inscripcion.Contingente.Precio
            : (inscripcion.Contingente.PrecioParticular is > 0
                ? inscripcion.Contingente.PrecioParticular.Value
                : inscripcion.Contingente.Precio);

    public async Task<bool> PuedeOperarAsync(string usuarioId)
    {
        var usuario = await _users.FindByIdAsync(usuarioId);
        if (usuario is null) return false;
        return await _users.IsInRoleAsync(usuario, "Admin")
            || await _users.IsInRoleAsync(usuario, "ComisionDirectiva");
    }

    public async Task<List<ExcepcionEconomicaInscripcion>> ListarHistorialAsync(int inscripcionId)
    {
        return await _db.ExcepcionesEconomicasInscripcion.AsNoTracking()
            .Include(e => e.TipoExcepcion)
            .Where(e => e.InscripcionId == inscripcionId)
            .OrderByDescending(e => e.FechaAutorizacion)
            .ToListAsync();
    }

    public async Task<ResultadoExcepcionEconomica> AutorizarAsync(
        int inscripcionId,
        decimal monto,
        string? motivo,
        int? tipoExcepcionId,
        string usuarioId,
        string usuarioNombre)
    {
        var usuario = await UsuarioAutorizadoAsync(usuarioId);
        if (usuario is null)
            return ResultadoExcepcionEconomica.Falla("Solo Admin o Comisión Directiva pueden autorizar excepciones económicas.");

        var inscripcion = await _db.Inscripciones
            .Include(i => i.Contingente)
            .FirstOrDefaultAsync(i => i.Id == inscripcionId);

        if (inscripcion is null || inscripcion.Estado == EstadoInscripcion.Cancelada)
            return ResultadoExcepcionEconomica.Falla("La inscripción no existe o está cancelada.");

        var existentes = await _db.ExcepcionesEconomicasInscripcion
            .Where(e => e.InscripcionId == inscripcionId)
            .ToListAsync();

        if (inscripcion.EstadoPago == EstadoPago.Pagado
            || inscripcion.FechaPago is not null
            || existentes.Any(e => e.FechaCobro is not null))
            return ResultadoExcepcionEconomica.Falla("La inscripción ya está pagada y no puede modificarse sin un ajuste autorizado.");

        if (monto < 0)
            return ResultadoExcepcionEconomica.Falla("El monto no puede ser menor que $0.");

        var maximo = PrecioMaximo(inscripcion);
        if (monto > maximo)
            return ResultadoExcepcionEconomica.Falla("El monto no puede superar el precio máximo de esta inscripción.");

        if (string.IsNullOrWhiteSpace(motivo))
            return ResultadoExcepcionEconomica.Falla("Indicá el motivo de la excepción.");

        if (tipoExcepcionId is int tid
            && !await _db.TiposExcepcion.AnyAsync(t => t.Id == tid && t.Activo && t.Categoria == CategoriaExcepcion.Cobro))
            tipoExcepcionId = null;

        foreach (var anterior in existentes.Where(e => e.Vigente))
            anterior.Vigente = false;

        var nueva = new ExcepcionEconomicaInscripcion
        {
            InscripcionId = inscripcionId,
            PrecioLista = maximo,
            MontoAutorizado = monto,
            MontoBonificado = Math.Max(0, maximo - monto),
            Motivo = motivo.Trim(),
            UsuarioAutorizanteId = usuarioId,
            NombreAutorizante = string.IsNullOrWhiteSpace(usuarioNombre) ? usuario.UserName ?? usuarioId : usuarioNombre.Trim(),
            FechaAutorizacion = DateTime.Now,
            Vigente = true,
            TipoExcepcionId = tipoExcepcionId
        };

        _db.ExcepcionesEconomicasInscripcion.Add(nueva);

        // La inscripción conserva el precio final vigente; el historial queda en la excepción.
        inscripcion.EsExcepcion = true;
        inscripcion.PrecioFinal = monto;
        inscripcion.MotivoExcepcion = nueva.Motivo;
        inscripcion.TipoExcepcionId = tipoExcepcionId;

        try
        {
            await _db.SaveChangesAsync();
        }
        catch (DbUpdateException)
        {
            return ResultadoExcepcionEconomica.Falla("No se pudo guardar la excepción económica. Intentá nuevamente.");
        }

        return ResultadoExcepcionEconomica.Exito(nueva);
    }

    public async Task<ResultadoExcepcionEconomica> CobrarAsync(
        int inscripcionId,
        FormaPago? formaPago,
        string usuarioId,
        string usuarioNombre,
        string? titularNombre = null,
        string? titularDni = null,
        string? titularNroSocio = null,
        string? ninoNombre = null)
    {
        var gate = _cobrosEnCurso.GetOrAdd(inscripcionId, _ => new SemaphoreSlim(1, 1));
        await gate.WaitAsync();
        try
        {
            return await CobrarCoreAsync(
                inscripcionId,
                formaPago,
                usuarioId,
                usuarioNombre,
                titularNombre,
                titularDni,
                titularNroSocio,
                ninoNombre);
        }
        finally
        {
            gate.Release();
        }
    }

    private async Task<ResultadoExcepcionEconomica> CobrarCoreAsync(
        int inscripcionId,
        FormaPago? formaPago,
        string usuarioId,
        string usuarioNombre,
        string? titularNombre,
        string? titularDni,
        string? titularNroSocio,
        string? ninoNombre)
    {
        var usuario = await UsuarioAutorizadoAsync(usuarioId);
        if (usuario is null)
            return ResultadoExcepcionEconomica.Falla("Solo Admin o Comisión Directiva pueden cobrar excepciones económicas.");

        var inscripcion = await _db.Inscripciones
            .Include(i => i.Contingente)
            .Include(i => i.Nino).ThenInclude(n => n.Particular)
            .FirstOrDefaultAsync(i => i.Id == inscripcionId);

        if (inscripcion is null || inscripcion.Estado == EstadoInscripcion.Cancelada)
            return ResultadoExcepcionEconomica.Falla("La inscripción no existe o está cancelada.");

        var excepcion = await _db.ExcepcionesEconomicasInscripcion
            .FirstOrDefaultAsync(e => e.InscripcionId == inscripcionId && e.Vigente);

        if (excepcion is null)
            return ResultadoExcepcionEconomica.Falla("La inscripción no tiene una excepción económica vigente.");

        if (inscripcion.EstadoPago == EstadoPago.Pagado
            || inscripcion.FechaPago is not null
            || excepcion.FechaCobro is not null)
            return ResultadoExcepcionEconomica.Falla("La inscripción ya está pagada.");

        var monto = excepcion.MontoAutorizado;
        if (monto > 0 && formaPago is null)
            return ResultadoExcepcionEconomica.Falla("Indicá la forma de pago.");

        Caja? caja = null;
        if (monto > 0 && usuario.ReflejarExcepcionesEnCaja)
        {
            caja = await _cajas.ObtenerAbiertaAsync(usuarioId);
            if (caja is null)
                return ResultadoExcepcionEconomica.Falla("Abrí tu caja antes de registrar una excepción.");
        }

        var titular = titularNombre;
        if (string.IsNullOrWhiteSpace(titular) && inscripcion.Nino.Particular is not null)
            titular = $"{inscripcion.Nino.Particular.Apellido}, {inscripcion.Nino.Particular.Nombre}";

        var dniTitular = titularDni;
        if (string.IsNullOrWhiteSpace(dniTitular) && inscripcion.Nino.Particular is not null)
            dniTitular = inscripcion.Nino.Particular.NumDoc;

        var nino = string.IsNullOrWhiteSpace(ninoNombre)
            ? $"{inscripcion.Nino.Apellido}, {inscripcion.Nino.Nombre} ({inscripcion.Contingente.Nombre} conting.)"
            : ninoNombre;

        await using var transaccion = await _db.Database.BeginTransactionAsync();
        try
        {
            MovimientoCaja? movimiento = null;
            if (monto > 0 && usuario.ReflejarExcepcionesEnCaja && caja is not null)
            {
                movimiento = await _cajas.RegistrarAsync(
                    caja,
                    "Excepción económica",
                    monto,
                    titular,
                    nino,
                    inscripcionId,
                    formaPago!.Value,
                    inscripcion.ContingenteId,
                    inscripcion.Contingente.EventoId,
                    dniTitular,
                    titularNroSocio,
                    inscripcion.ComprobantePagoId,
                    esExcepcionEconomica: true,
                    montoBonificado: excepcion.MontoBonificado,
                    precioLista: excepcion.PrecioLista);
            }

            var ahora = DateTime.Now;
            excepcion.MontoCobrado = monto;
            excepcion.FechaCobro = ahora;
            excepcion.FormaPago = monto > 0 ? formaPago : null;
            excepcion.MovimientoCajaId = movimiento?.Id;

            inscripcion.EstadoPago = EstadoPago.Pagado;
            inscripcion.FechaPago = ahora;
            inscripcion.PrecioFinal = monto;

            await _db.SaveChangesAsync();
            await transaccion.CommitAsync();

            return ResultadoExcepcionEconomica.Exito(excepcion, movimiento);
        }
        catch (DbUpdateException)
        {
            await transaccion.RollbackAsync();
            return ResultadoExcepcionEconomica.Falla("No se pudo registrar el cobro de la excepción. Intentá nuevamente.");
        }
    }

    private async Task<ApplicationUser?> UsuarioAutorizadoAsync(string usuarioId)
    {
        var usuario = await _users.FindByIdAsync(usuarioId);
        if (usuario is null) return null;
        if (await _users.IsInRoleAsync(usuario, "Admin")
            || await _users.IsInRoleAsync(usuario, "ComisionDirectiva"))
            return usuario;
        return null;
    }
}
