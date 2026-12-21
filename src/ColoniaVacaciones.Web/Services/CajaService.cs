using ColoniaVacaciones.Web.Data;
using ColoniaVacaciones.Web.Domain;
using Microsoft.EntityFrameworkCore;

namespace ColoniaVacaciones.Web.Services;

public class CajaService
{
    private readonly ApplicationDbContext _db;

    public CajaService(ApplicationDbContext db) => _db = db;

    public Task<Caja?> ObtenerAbiertaAsync(string usuarioId) =>
        _db.Cajas.Include(c => c.Movimientos)
            .FirstOrDefaultAsync(c => c.UsuarioId == usuarioId && c.Estado == EstadoCaja.Abierta);

    public async Task<Caja> AbrirAsync(string usuarioId, string usuarioNombre, decimal montoInicial)
    {
        var caja = new Caja
        {
            UsuarioId = usuarioId,
            UsuarioNombre = usuarioNombre,
            FechaApertura = DateTime.Now,
            MontoInicial = montoInicial,
            Estado = EstadoCaja.Abierta
        };

        _db.Cajas.Add(caja);
        await _db.SaveChangesAsync();
        return caja;
    }

    public async Task<MovimientoCaja> RegistrarAsync(Caja caja, string concepto, decimal monto, string? titular, string? nino, int? inscripcionId, FormaPago formaPago = FormaPago.Efectivo, int? contingenteId = null, int? eventoId = null, string? titularDni = null, string? titularNroSocio = null, int? comprobanteId = null, bool esExcepcionEconomica = false, decimal montoBonificado = 0, decimal? precioLista = null)
    {
        var mov = new MovimientoCaja
        {
            CajaId = caja.Id,
            FechaHora = DateTime.Now,
            Concepto = concepto,
            Monto = monto,
            FormaPago = formaPago,
            TitularNombre = titular,
            TitularDni = titularDni,
            TitularNroSocio = titularNroSocio,
            NinoNombre = nino,
            InscripcionId = inscripcionId,
            ContingenteId = contingenteId,
            EventoId = eventoId,
            EsExcepcionEconomica = esExcepcionEconomica,
            MontoBonificado = montoBonificado,
            PrecioLista = precioLista
        };

        _db.MovimientosCaja.Add(mov);
        await _db.SaveChangesAsync();

        mov.NumeroRecibo = $"REC-{mov.Id:000000}";
        await _db.SaveChangesAsync();

        return mov;
    }

    public async Task CerrarAsync(Caja caja, decimal montoFinal, string? observaciones)
    {
        caja.FechaCierre = DateTime.Now;
        caja.MontoFinal = montoFinal;
        caja.Observaciones = observaciones;
        caja.Estado = EstadoCaja.Cerrada;
        await _db.SaveChangesAsync();
    }
}
