using ColoniaVacaciones.Web.Domain;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace ColoniaVacaciones.Web.Data;

public class ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
    : IdentityDbContext<ApplicationUser>(options)
{
    public DbSet<Evento> Eventos => Set<Evento>();
    public DbSet<Contingente> Contingentes => Set<Contingente>();
    public DbSet<ExcepcionPrecio> ExcepcionesPrecio => Set<ExcepcionPrecio>();
    public DbSet<ExcepcionEconomicaInscripcion> ExcepcionesEconomicasInscripcion => Set<ExcepcionEconomicaInscripcion>();
    public DbSet<Particular> Particulares => Set<Particular>();
    public DbSet<Nino> Ninos => Set<Nino>();
    public DbSet<Inscripcion> Inscripciones => Set<Inscripcion>();
    public DbSet<Enfermedad> Enfermedades => Set<Enfermedad>();
    public DbSet<NinoEnfermedad> NinoEnfermedades => Set<NinoEnfermedad>();
    public DbSet<Barrio> Barrios => Set<Barrio>();
    public DbSet<Domicilio> Domicilios => Set<Domicilio>();
    public DbSet<Minibus> Minibuses => Set<Minibus>();
    public DbSet<PersonalTransporte> PersonalTransporte => Set<PersonalTransporte>();
    public DbSet<GrupoEdad> GruposEdad => Set<GrupoEdad>();
    public DbSet<Caja> Cajas => Set<Caja>();
    public DbSet<MovimientoCaja> MovimientosCaja => Set<MovimientoCaja>();
    public DbSet<TipoExcepcionCatalogo> TiposExcepcion => Set<TipoExcepcionCatalogo>();
    public DbSet<ComprobantePago> ComprobantesPago => Set<ComprobantePago>();
    public DbSet<AutorizacionEdad> AutorizacionesEdad => Set<AutorizacionEdad>();

    protected override void OnModelCreating(ModelBuilder mb)
    {
        base.OnModelCreating(mb);

        // Evento: un año por evento.
        mb.Entity<Evento>()
            .HasIndex(e => e.Anio)
            .IsUnique();

        // NinoEnfermedad: clave compuesta.
        mb.Entity<NinoEnfermedad>()
            .HasKey(ne => new { ne.NinoId, ne.EnfermedadId });

        mb.Entity<NinoEnfermedad>()
            .HasOne(ne => ne.Nino)
            .WithMany(n => n.Enfermedades)
            .HasForeignKey(ne => ne.NinoId)
            .OnDelete(DeleteBehavior.Cascade);

        mb.Entity<NinoEnfermedad>()
            .HasOne(ne => ne.Enfermedad)
            .WithMany()
            .HasForeignKey(ne => ne.EnfermedadId)
            .OnDelete(DeleteBehavior.Cascade);

        // Particular -> Nino: no borrar en cascada (se usa baja lógica).
        mb.Entity<Nino>()
            .HasOne(n => n.Particular)
            .WithMany(p => p.Ninos)
            .HasForeignKey(n => n.ParticularId)
            .OnDelete(DeleteBehavior.Restrict);

        // Búsqueda de personas por documento.
        mb.Entity<Particular>()
            .HasIndex(p => p.NumDoc);

        mb.Entity<Nino>()
            .HasIndex(n => n.NumDoc);

        // Particular -> Domicilio: si se borra el domicilio, queda null.
        mb.Entity<Particular>()
            .HasOne(p => p.Domicilio)
            .WithMany()
            .HasForeignKey(p => p.DomicilioId)
            .OnDelete(DeleteBehavior.SetNull);

        // Domicilio -> Barrio: no borrar barrio con domicilios.
        mb.Entity<Domicilio>()
            .HasOne(d => d.Barrio)
            .WithMany()
            .HasForeignKey(d => d.BarrioId)
            .OnDelete(DeleteBehavior.Restrict);

        // Inscripcion -> Contingente / Nino / Minibus.
        mb.Entity<Inscripcion>()
            .HasOne(i => i.Contingente)
            .WithMany(c => c.Inscripciones)
            .HasForeignKey(i => i.ContingenteId)
            .OnDelete(DeleteBehavior.Cascade);

        mb.Entity<Inscripcion>()
            .HasOne(i => i.Nino)
            .WithMany(n => n.Inscripciones)
            .HasForeignKey(i => i.NinoId)
            .OnDelete(DeleteBehavior.Cascade);

        mb.Entity<Inscripcion>()
            .HasOne(i => i.Minibus)
            .WithMany(m => m.Inscripciones)
            .HasForeignKey(i => i.MinibusId)
            .OnDelete(DeleteBehavior.SetNull);

        // Autorización de edad (solo personal Admin/Cargador).
        mb.Entity<AutorizacionEdad>()
            .HasOne(a => a.Evento)
            .WithMany()
            .HasForeignKey(a => a.EventoId)
            .OnDelete(DeleteBehavior.Restrict);

        mb.Entity<AutorizacionEdad>()
            .HasOne(a => a.Contingente)
            .WithMany()
            .HasForeignKey(a => a.ContingenteId)
            .OnDelete(DeleteBehavior.Restrict);

        mb.Entity<AutorizacionEdad>()
            .HasOne(a => a.Nino)
            .WithMany()
            .HasForeignKey(a => a.NinoId)
            .OnDelete(DeleteBehavior.SetNull);

        mb.Entity<AutorizacionEdad>()
            .HasIndex(a => new { a.EventoId, a.ContingenteId, a.Estado });

        mb.Entity<Inscripcion>()
            .HasOne(i => i.AutorizacionEdad)
            .WithMany()
            .HasForeignKey(i => i.AutorizacionEdadId)
            .OnDelete(DeleteBehavior.SetNull);

        // Inscripcion -> GrupoEdad.
        mb.Entity<Inscripcion>()
            .HasOne(i => i.GrupoEdad)
            .WithMany()
            .HasForeignKey(i => i.GrupoEdadId)
            .OnDelete(DeleteBehavior.SetNull);

        // Minibus -> Chofer / Ayudante (dos FK a la misma tabla). NO ACTION evita
        // el error de SQL Server de "múltiples rutas en cascada"; usamos baja lógica.
        mb.Entity<Minibus>()
            .HasOne(m => m.Chofer)
            .WithMany()
            .HasForeignKey(m => m.ChoferId)
            .OnDelete(DeleteBehavior.Restrict);

        mb.Entity<Minibus>()
            .HasOne(m => m.Ayudante)
            .WithMany()
            .HasForeignKey(m => m.AyudanteId)
            .OnDelete(DeleteBehavior.Restrict);

        // ExcepcionPrecio -> Particular.
        mb.Entity<ExcepcionPrecio>()
            .HasOne(e => e.Particular)
            .WithMany()
            .HasForeignKey(e => e.ParticularId)
            .OnDelete(DeleteBehavior.SetNull);

        // ExcepcionPrecio / Inscripcion -> TipoExcepcion (catálogo).
        mb.Entity<ExcepcionPrecio>()
            .HasOne(e => e.TipoExcepcion)
            .WithMany()
            .HasForeignKey(e => e.TipoExcepcionId)
            .OnDelete(DeleteBehavior.SetNull);

        // Excepción económica individual de una inscripción.
        mb.Entity<ExcepcionEconomicaInscripcion>()
            .HasOne(e => e.Inscripcion)
            .WithMany(i => i.ExcepcionesEconomicas)
            .HasForeignKey(e => e.InscripcionId)
            .OnDelete(DeleteBehavior.Cascade);

        mb.Entity<ExcepcionEconomicaInscripcion>()
            .HasOne(e => e.MovimientoCaja)
            .WithMany()
            .HasForeignKey(e => e.MovimientoCajaId)
            .OnDelete(DeleteBehavior.SetNull);

        mb.Entity<ExcepcionEconomicaInscripcion>()
            .HasOne(e => e.TipoExcepcion)
            .WithMany()
            .HasForeignKey(e => e.TipoExcepcionId)
            .OnDelete(DeleteBehavior.SetNull);

        mb.Entity<ExcepcionEconomicaInscripcion>()
            .HasIndex(e => e.InscripcionId)
            .IsUnique()
            .HasFilter("[Vigente] = 1");

        mb.Entity<ExcepcionEconomicaInscripcion>().Property(e => e.PrecioLista).HasPrecision(18, 2);
        mb.Entity<ExcepcionEconomicaInscripcion>().Property(e => e.MontoAutorizado).HasPrecision(18, 2);
        mb.Entity<ExcepcionEconomicaInscripcion>().Property(e => e.MontoBonificado).HasPrecision(18, 2);
        mb.Entity<ExcepcionEconomicaInscripcion>().Property(e => e.MontoCobrado).HasPrecision(18, 2);

        mb.Entity<Inscripcion>()
            .HasOne(i => i.TipoExcepcion)
            .WithMany()
            .HasForeignKey(i => i.TipoExcepcionId)
            .OnDelete(DeleteBehavior.SetNull);

        // Comprobante de pago subido por el socio.
        mb.Entity<Inscripcion>()
            .HasOne(i => i.ComprobantePago)
            .WithMany(c => c.Inscripciones)
            .HasForeignKey(i => i.ComprobantePagoId)
            .OnDelete(DeleteBehavior.NoAction);

        // Precisión de decimales (evitar truncado silencioso).
        mb.Entity<ExcepcionPrecio>()
            .Property(e => e.PorcentajeDescuento)
            .HasPrecision(5, 2);

        mb.Entity<Inscripcion>()
            .Property(i => i.PrecioFinal)
            .HasPrecision(18, 2);

        mb.Entity<Contingente>()
            .Property(c => c.Precio)
            .HasPrecision(18, 2);

        mb.Entity<Contingente>()
            .Property(c => c.PrecioParticular)
            .HasPrecision(18, 2);

        // Caja / movimientos.
        mb.Entity<Caja>()
            .HasIndex(c => new { c.UsuarioId, c.Estado });

        mb.Entity<ApplicationUser>()
            .Property(u => u.ReflejarExcepcionesEnCaja)
            .HasDefaultValue(true);

        mb.Entity<Caja>().Property(c => c.MontoInicial).HasPrecision(18, 2);
        mb.Entity<Caja>().Property(c => c.MontoFinal).HasPrecision(18, 2);
        mb.Entity<MovimientoCaja>().Property(m => m.Monto).HasPrecision(18, 2);
        mb.Entity<MovimientoCaja>().Property(m => m.MontoBonificado).HasPrecision(18, 2).HasDefaultValue(0m);
        mb.Entity<MovimientoCaja>().Property(m => m.PrecioLista).HasPrecision(18, 2);
        mb.Entity<MovimientoCaja>().Property(m => m.EsExcepcionEconomica).HasDefaultValue(false);

        mb.Entity<MovimientoCaja>()
            .HasOne(m => m.Caja)
            .WithMany(c => c.Movimientos)
            .HasForeignKey(m => m.CajaId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}
