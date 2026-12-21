using ColoniaVacaciones.Web.Components;
using ColoniaVacaciones.Web.Components.Account;
using ColoniaVacaciones.Web.Data;
using ColoniaVacaciones.Web.Data.Sindicato;
using ColoniaVacaciones.Web.Domain;
using ColoniaVacaciones.Web.Services;
using ColoniaVacaciones.Web;
using Microsoft.AspNetCore.Components.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.HttpOverrides;
using MudBlazor.Services;
using System.Globalization;

var builder = WebApplication.CreateBuilder(args);

// Formato argentino para montos y fechas (separador de miles con espacio: $ 100 000).
var culturaAr = Formatos.Cultura;
CultureInfo.DefaultThreadCurrentCulture = culturaAr;
CultureInfo.DefaultThreadCurrentUICulture = culturaAr;

// Razor Components (interactividad de servidor).
builder.Services.AddRazorComponents()
    .AddInteractiveServerComponents()
    .AddHubOptions(options => options.MaximumReceiveMessageSize = 24 * 1024 * 1024);

// Permite subir comprobantes (fotos de celular) por POST multipart.
builder.WebHost.ConfigureKestrel(o => o.Limits.MaxRequestBodySize = 25 * 1024 * 1024);

// MudBlazor.
builder.Services.AddMudServices();

// Autenticación (Identity).
builder.Services.AddCascadingAuthenticationState();
builder.Services.AddScoped<IdentityUserAccessor>();
builder.Services.AddScoped<IdentityRedirectManager>();
builder.Services.AddScoped<AuthenticationStateProvider, IdentityRevalidatingAuthenticationStateProvider>();

builder.Services.AddAuthentication(options =>
    {
        options.DefaultScheme = IdentityConstants.ApplicationScheme;
        options.DefaultSignInScheme = IdentityConstants.ExternalScheme;
    })
    .AddIdentityCookies();

// Base nueva (Identity + dominio).
var connectionString = builder.Configuration.GetConnectionString("DefaultConnection")
    ?? throw new InvalidOperationException("Connection string 'DefaultConnection' not found.");
builder.Services.AddDbContext<ApplicationDbContext>(options => options.UseSqlServer(connectionString));

// Base existente del sindicato (solo lectura).
var sindicatoCs = builder.Configuration.GetConnectionString("SindicatoConnection")
    ?? throw new InvalidOperationException("Connection string 'SindicatoConnection' not found.");
builder.Services.AddDbContext<SindicatoDbContext>(options => options.UseSqlServer(sindicatoCs));

builder.Services.AddDatabaseDeveloperPageExceptionFilter();

builder.Services.AddIdentityCore<ApplicationUser>(options =>
    {
        options.SignIn.RequireConfirmedAccount = false;
        options.Password.RequireDigit = true;
        options.Password.RequireLowercase = true;
        options.Password.RequireUppercase = true;
        options.Password.RequireNonAlphanumeric = true;
        options.Password.RequiredLength = 8;
        options.Password.RequiredUniqueChars = 1;
    })
    .AddRoles<IdentityRole>()
    .AddEntityFrameworkStores<ApplicationDbContext>()
    .AddSignInManager()
    .AddDefaultTokenProviders();

builder.Services.AddSingleton<IEmailSender<ApplicationUser>, IdentityNoOpEmailSender>();

// Fotos (file server + conversión BMP → JPEG).
builder.Services.AddSingleton<FotoService>();

// Consultas de solo lectura al sindicato.
builder.Services.AddScoped<SindicatoService>();

// Solicitudes/autorizaciones de excepción de edad (Admin/Cargador).
builder.Services.AddScoped<AutorizacionEdadService>();
builder.Services.AddSingleton<FichaPdfService>();
builder.Services.AddSingleton<ListadoBarrioPdfService>();
builder.Services.AddSingleton<HojaRutaPdfService>();
builder.Services.AddHttpClient<MapaImagenService>();
builder.Services.AddHttpClient<RutaService>();
builder.Services.AddScoped<CajaService>();
builder.Services.AddScoped<ExcepcionEconomicaService>();
builder.Services.AddSingleton<ReciboPdfService>();
builder.Services.AddSingleton<CierreCajaPdfService>();
builder.Services.AddSingleton<DashboardPdfService>();

builder.Services.Configure<ForwardedHeadersOptions>(o =>
{
    o.ForwardedHeaders = ForwardedHeaders.XForwardedFor | ForwardedHeaders.XForwardedProto;
    o.KnownNetworks.Clear();
    o.KnownProxies.Clear();
});

var app = builder.Build();

app.UseForwardedHeaders();

if (app.Environment.IsDevelopment())
{
    app.UseMigrationsEndPoint();
}
else
{
    app.UseExceptionHandler("/Error", createScopeForErrors: true);
    app.UseHsts();
}

if (app.Environment.IsDevelopment())
{
    app.UseHttpsRedirection();
}
app.UseStaticFiles();
app.UseAntiforgery();

app.MapRazorComponents<App>()
    .AddInteractiveServerRenderMode();

app.MapAdditionalIdentityEndpoints();

// Fotos: expone la foto ya convertida a JPEG (titular o beneficiario) para usar en <img>.
app.MapGet("/api/fotos/titular/{cuil}", async (string cuil, FotoService fotos, CancellationToken ct) =>
{
    var bytes = await fotos.ObtenerTitularAsync(cuil, ct);
    return bytes is null ? Results.NotFound() : Results.File(bytes, "image/jpeg");
});

app.MapGet("/api/fotos/beneficiario/{codFamiliar}", async (long codFamiliar, FotoService fotos, CancellationToken ct) =>
{
    var bytes = await fotos.ObtenerBeneficiarioAsync(codFamiliar, ct);
    return bytes is null ? Results.NotFound() : Results.File(bytes, "image/jpeg");
});

// Foto cargada de un niño particular (guardada en la base nueva).
app.MapGet("/api/ninos/{id}/foto", async (int id, ApplicationDbContext db, CancellationToken ct) =>
{
    var foto = await db.Ninos.Where(n => n.Id == id).Select(n => n.Foto).FirstOrDefaultAsync(ct);
    return foto is null ? Results.NotFound() : Results.File(foto, "image/jpeg");
});

// Subida de comprobantes por formulario HTML clásico (funciona en cualquier celular, sin JS).
app.MapPost("/api/comprobantes/subir-form", async (HttpRequest request, ApplicationDbContext db, CancellationToken ct) =>
{
    if (!request.HasFormContentType)
        return Results.Redirect("/inscripcion-colonia/comprobante?error=formato");

    var form = await request.ReadFormAsync(ct);
    var dni = form["dni"].ToString();
    var volver = $"/inscripcion-colonia/comprobante?dni={Uri.EscapeDataString(dni)}";

    var file = form.Files.GetFiles("archivo").FirstOrDefault(f => f.Length > 0);
    if (file is null || file.Length == 0)
        return Results.Redirect($"{volver}&error=archivo");

    if (file.Length > 20 * 1024 * 1024)
        return Results.Redirect($"{volver}&error=tamano");

    var cuil = form["cuil"].ToString().Trim();
    int? particularId = int.TryParse(form["particularId"].ToString(), out var pid) && pid > 0 ? pid : null;
    var titular = form["titular"].ToString();
    var idsRaw = form["inscripciones"].ToString();

    if (!int.TryParse(form["eventoId"].ToString(), out var eventoId))
        return Results.Redirect($"{volver}&error=evento");

    var ids = idsRaw.Split(',', StringSplitOptions.RemoveEmptyEntries)
        .Select(s => int.TryParse(s, out var n) ? n : 0)
        .Where(n => n > 0)
        .ToList();

    if (ids.Count == 0)
        return Results.Redirect($"{volver}&error=sininscripciones");

    var inscripciones = await db.Inscripciones
        .Include(i => i.Nino)
        .Where(i => ids.Contains(i.Id))
        .ToListAsync(ct);

    if (inscripciones.Count == 0)
        return Results.Redirect($"{volver}&error=sininscripciones");

    if (!string.IsNullOrWhiteSpace(cuil) || particularId is not null)
    {
        foreach (var inscripcion in inscripciones)
        {
            var esDelSocio = !string.IsNullOrWhiteSpace(cuil)
                && string.Equals(inscripcion.Nino.SocioCuil, cuil, StringComparison.Ordinal);
            var esDelParticular = particularId is not null
                && inscripcion.Nino.ParticularId == particularId;

            if (!esDelSocio && !esDelParticular)
                return Results.Redirect($"{volver}&error=socio");
        }
    }

    // Si no vino el nombre del titular, se resuelve desde el socio o el niño.
    if (string.IsNullOrWhiteSpace(titular))
    {
        var nino = inscripciones[0].Nino;
        if (!string.IsNullOrWhiteSpace(nino.SocioCuil))
        {
            var sindicato = request.HttpContext.RequestServices.GetService(typeof(ColoniaVacaciones.Web.Services.SindicatoService))
                as ColoniaVacaciones.Web.Services.SindicatoService;
            var socio = sindicato is null ? null : await sindicato.BuscarSocioAsync(nino.SocioCuil!);
            if (socio is not null)
                titular = $"{socio.Apellido?.Trim()}, {socio.Nombre?.Trim()}";
        }

        if (string.IsNullOrWhiteSpace(titular))
            titular = $"{nino.Apellido?.Trim()}, {nino.Nombre?.Trim()}";
    }

    using var ms = new MemoryStream();
    await file.CopyToAsync(ms, ct);

    var comprobante = new ComprobantePago
    {
        EventoId = eventoId,
        TitularNombre = titular,
        TitularDni = string.IsNullOrWhiteSpace(dni) ? null : dni.Trim(),
        ArchivoNombre = file.FileName,
        ContentType = string.IsNullOrWhiteSpace(file.ContentType) ? "application/octet-stream" : file.ContentType,
        Archivo = ms.ToArray()
    };

    db.ComprobantesPago.Add(comprobante);
    await db.SaveChangesAsync(ct);

    foreach (var i in inscripciones)
        i.ComprobantePagoId = comprobante.Id;

    await db.SaveChangesAsync(ct);

    return Results.Redirect($"{volver}&ok=1");
}).AllowAnonymous().DisableAntiforgery();

// Subida de comprobantes por HTTP (evita el límite de mensajes de SignalR).
app.MapPost("/api/comprobantes/subir", async (HttpRequest request, ApplicationDbContext db, CancellationToken ct) =>
{
    if (!request.HasFormContentType)
        return Results.BadRequest(new { error = "Formato inválido." });

    var form = await request.ReadFormAsync(ct);
    var file = form.Files.GetFile("archivo");
    if (file is null || file.Length == 0)
        return Results.BadRequest(new { error = "No se recibió el archivo." });

    if (file.Length > 20 * 1024 * 1024)
        return Results.BadRequest(new { error = "El archivo supera los 20 MB." });

    var cuil = form["cuil"].ToString().Trim();
    var titular = form["titular"].ToString();
    var idsRaw = form["inscripciones"].ToString();

    if (!int.TryParse(form["eventoId"].ToString(), out var eventoId))
        return Results.BadRequest(new { error = "Evento inválido." });

    var ids = idsRaw.Split(',', StringSplitOptions.RemoveEmptyEntries)
        .Select(s => int.TryParse(s, out var n) ? n : 0)
        .Where(n => n > 0)
        .ToList();

    if (ids.Count == 0)
        return Results.BadRequest(new { error = "No hay inscripciones seleccionadas." });

    var inscripciones = await db.Inscripciones
        .Include(i => i.Nino)
        .Where(i => ids.Contains(i.Id))
        .ToListAsync(ct);

    if (inscripciones.Count == 0)
        return Results.BadRequest(new { error = "Las inscripciones no existen." });

    if (!string.IsNullOrWhiteSpace(cuil) &&
        inscripciones.Any(i => !string.Equals(i.Nino.SocioCuil, cuil, StringComparison.Ordinal)))
        return Results.BadRequest(new { error = "Las inscripciones no corresponden al socio." });

    using var ms = new MemoryStream();
    await file.CopyToAsync(ms, ct);

    var comprobante = new ComprobantePago
    {
        EventoId = eventoId,
        TitularNombre = titular,
        ArchivoNombre = file.FileName,
        ContentType = string.IsNullOrWhiteSpace(file.ContentType) ? "application/octet-stream" : file.ContentType,
        Archivo = ms.ToArray()
    };

    db.ComprobantesPago.Add(comprobante);
    await db.SaveChangesAsync(ct);

    foreach (var i in inscripciones)
        i.ComprobantePagoId = comprobante.Id;

    await db.SaveChangesAsync(ct);

    return Results.Ok(new { id = comprobante.Id });
}).AllowAnonymous().DisableAntiforgery();

// Comprobante de transferencia subido por el socio (solo personal logueado).
app.MapGet("/api/comprobantes/{id:int}", async (int id, ApplicationDbContext db, CancellationToken ct) =>
{
    var c = await db.ComprobantesPago.AsNoTracking()
        .Where(x => x.Id == id)
        .Select(x => new { x.Archivo, x.ContentType, x.ArchivoNombre })
        .FirstOrDefaultAsync(ct);

    return c is null
        ? Results.NotFound()
        : Results.File(c.Archivo, c.ContentType ?? "application/octet-stream");
}).RequireAuthorization();

// Seed: roles + usuario administrador inicial.
using (var scope = app.Services.CreateScope())
{
    await SeedAsync(scope.ServiceProvider);
}

app.Run();

static async Task SeedAsync(IServiceProvider services)
{
    var roleManager = services.GetRequiredService<RoleManager<IdentityRole>>();
    var userManager = services.GetRequiredService<UserManager<ApplicationUser>>();
    var db = services.GetRequiredService<ApplicationDbContext>();

    foreach (var rol in new[] { "Admin", "Cargador", "ComisionDirectiva" })
    {
        if (!await roleManager.RoleExistsAsync(rol))
            await roleManager.CreateAsync(new IdentityRole(rol));
    }

    const string adminUsuario = "admin";
    const string cargadorUsuario = "cargador";

    // Usuarios por nombre de usuario (no email). Migra los existentes si estaban con email.
    async Task AsegurarUsuarioAsync(string usuario, string email, string password, string rol)
    {
        var existente = await userManager.FindByNameAsync(usuario);
        if (existente is not null)
        {
            if (!await userManager.IsInRoleAsync(existente, rol))
                await userManager.AddToRoleAsync(existente, rol);
            return;
        }

        var viejoEmail = await userManager.FindByEmailAsync(email);
        if (viejoEmail is not null)
        {
            viejoEmail.UserName = usuario;
            var u = await userManager.UpdateAsync(viejoEmail);
            if (u.Succeeded && !await userManager.IsInRoleAsync(viejoEmail, rol))
                await userManager.AddToRoleAsync(viejoEmail, rol);
            return;
        }

        var nuevo = new ApplicationUser { UserName = usuario, Email = email, EmailConfirmed = true };
        var creado = await userManager.CreateAsync(nuevo, password);
        if (creado.Succeeded)
            await userManager.AddToRoleAsync(nuevo, rol);
    }

    await AsegurarUsuarioAsync(adminUsuario, "admin@colonia.local", "Colonia2027!", "Admin");
    await AsegurarUsuarioAsync(cargadorUsuario, "cargador@colonia.local", "Cargador2027!", "Cargador");

    // Enfermedades infantiles iniciales.
    if (!await db.Enfermedades.AnyAsync())
    {
        db.Enfermedades.AddRange(
            new Enfermedad { Nombre = "Asma", Descripcion = "Asma bronquial" },
            new Enfermedad { Nombre = "Alergias", Descripcion = "Especificar el alérgeno en observaciones" },
            new Enfermedad { Nombre = "Diabetes" },
            new Enfermedad { Nombre = "Celiaquía" },
            new Enfermedad { Nombre = "Convulsiones / epilepsia" }
        );
        await db.SaveChangesAsync();
    }

    // Catálogo de tipos de excepción (para estadísticas de recaudación).
    var tiposExcepcion = new (string Nombre, CategoriaExcepcion Categoria)[]
    {
        ("Beca", CategoriaExcepcion.Cobro),
        ("Sin costo", CategoriaExcepcion.Cobro),
        ("Precio especial", CategoriaExcepcion.Cobro),
        ("Descuento", CategoriaExcepcion.Cobro),
        ("Convenio", CategoriaExcepcion.Cobro),
        ("Hijo de empleado", CategoriaExcepcion.Cobro),
        ("Excepción de edad", CategoriaExcepcion.Edad),
        ("Otro", CategoriaExcepcion.Cobro)
    };

    var existentesTipos = await db.TiposExcepcion.Select(t => t.Nombre).ToListAsync();
    foreach (var t in tiposExcepcion.Where(t => !existentesTipos.Contains(t.Nombre)))
        db.TiposExcepcion.Add(new TipoExcepcionCatalogo { Nombre = t.Nombre, Categoria = t.Categoria, Activo = true });

    await db.SaveChangesAsync();

    // Grupos de edad de la colonia.
    if (!await db.GruposEdad.AnyAsync())
    {
        db.GruposEdad.AddRange(
            new GrupoEdad { Nombre = "4/5", EdadMin = 4, EdadMax = 5, Orden = 1 },
            new GrupoEdad { Nombre = "6/7", EdadMin = 6, EdadMax = 7, Orden = 2 },
            new GrupoEdad { Nombre = "8/9", EdadMin = 8, EdadMax = 9, Orden = 3 },
            new GrupoEdad { Nombre = "10/11/12", EdadMin = 10, EdadMax = 12, Orden = 4 }
        );
        await db.SaveChangesAsync();
    }

    // Barrios desde la base del sindicato (una sola vez).
    if (!await db.Barrios.AnyAsync())
    {
        try
        {
            var sindicato = services.GetRequiredService<SindicatoDbContext>();
            var barrios = await sindicato.MaeSoc
                .Where(m => m.Barrio != null && m.Barrio.Trim() != "")
                .Select(m => m.Barrio!.Trim())
                .Distinct()
                .OrderBy(b => b)
                .ToListAsync();

            db.Barrios.AddRange(barrios.Select(b => new Barrio { Nombre = b }));
            await db.SaveChangesAsync();
        }
        catch (Exception ex)
        {
            var logger = services.GetRequiredService<ILogger<Program>>();
            logger.LogWarning(ex, "No se pudieron sembrar los barrios desde el sindicato.");
        }
    }
}
