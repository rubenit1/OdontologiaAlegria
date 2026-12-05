using AppOdontologia.Repositories;
using AppOdontologia.Services;
using MailKit;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Http.Features;
using Microsoft.AspNetCore.RateLimiting;
using Microsoft.Data.SqlClient;
using Microsoft.IdentityModel.Tokens;
using Repositories;
using Services;
using System.Data;
using System.Text;
using System.Threading.RateLimiting;

QuestPDF.Settings.License = QuestPDF.Infrastructure.LicenseType.Community;

var builder = WebApplication.CreateBuilder(args);

// ====================== CONFIGURACIÓN DE CORREO ======================
builder.Services.Configure<MailSettings>(
    builder.Configuration.GetSection("MailSettings"));
builder.Services.AddTransient<MailService>();

// ====================== RATE LIMITING ======================
// P15. En la clínica todo el personal sale por la misma IP: los límites por IP son un
// tope contra inundación, con valores que el uso normal no alcanza. La defensa contra
// adivinar contraseñas es el bloqueo por cuenta (AuthController.Login).
// Se configuran sin recompilar: RateLimits__LoginPorIp, RateLimits__RefreshPorIp, RateLimits__ForgotPorIp.
var avisosRateLimit = new List<string>();
int LimiteConfigurado(string clave, int porDefecto)
{
    var texto = builder.Configuration[$"RateLimits:{clave}"];
    if (string.IsNullOrWhiteSpace(texto)) return porDefecto;
    if (int.TryParse(texto, out var valor) && valor > 0) return valor;
    avisosRateLimit.Add($"RateLimits:{clave} no es un entero positivo; se usa {porDefecto}.");
    return porDefecto;
}
var loginPorIp = LimiteConfigurado("LoginPorIp", 60);
var refreshPorIp = LimiteConfigurado("RefreshPorIp", 600);
var forgotPorIp = LimiteConfigurado("ForgotPorIp", 10);
// P22 (S-070): tope de correos de "Olvidé mi contraseña" por cuenta y hora (se cuenta en la BD).
var forgotPorCuentaHora = LimiteConfigurado("ForgotPorCuentaHora", 3);

// La ventana deslizante de .NET 8 no da la metadata RetryAfter, y tras una ráfaga el cupo
// se libera recién al pasar la ventana completa: por eso el aviso usa esta cota.
var ventanaAuth = TimeSpan.FromMinutes(15);
var cotaAuthSegundos = (int)ventanaAuth.TotalSeconds;

static string IpDe(HttpContext context) =>
    context.Connection.RemoteIpAddress?.ToString() ?? "sin-ip";

builder.Services.AddRateLimiter(options =>
{
    SlidingWindowRateLimiterOptions Deslizante(int limite) => new()
    {
        PermitLimit = limite,
        Window = ventanaAuth,
        SegmentsPerWindow = 5,
        QueueLimit = 0
    };

    options.AddPolicy("login", context =>
        RateLimitPartition.GetSlidingWindowLimiter(IpDe(context), _ => Deslizante(loginPorIp)));
    options.AddPolicy("refresh", context =>
        RateLimitPartition.GetSlidingWindowLimiter(IpDe(context), _ => Deslizante(refreshPorIp)));
    options.AddPolicy("forgot", context =>
        RateLimitPartition.GetSlidingWindowLimiter(IpDe(context), _ => Deslizante(forgotPorIp)));

    // Verificación pública de recetas (farmacias): frena enumeración de códigos
    options.AddPolicy("verificar", context =>
        RateLimitPartition.GetFixedWindowLimiter(
            IpDe(context),
            _ => new FixedWindowRateLimiterOptions
            {
                PermitLimit = 20,
                Window = TimeSpan.FromMinutes(1),
                QueueLimit = 0
            }
        ));

    options.OnRejected = async (ctx, ct) =>
    {
        var politica = ctx.HttpContext.GetEndpoint()?.Metadata
            .GetMetadata<EnableRateLimitingAttribute>()?.PolicyName;
        var esVerificar = politica == "verificar";

        int segundos;
        if (ctx.Lease.TryGetMetadata(MetadataName.RetryAfter, out var retryAfter))
            segundos = Math.Max(1, (int)Math.Ceiling(retryAfter.TotalSeconds));
        else
            segundos = esVerificar ? 60 : cotaAuthSegundos;

        var texto = esVerificar
            ? "Demasiados intentos. Intenta de nuevo en 1 minuto."
            : "Demasiados intentos. Intenta de nuevo en unos minutos (máximo 15).";

        var response = ctx.HttpContext.Response;
        response.StatusCode = StatusCodes.Status429TooManyRequests;
        response.Headers.RetryAfter = segundos.ToString();
        // El navegador no puede leer Retry-After en una petición de otro origen: va también en el cuerpo.
        await response.WriteAsJsonAsync(new { error = texto, mensaje = texto, reintentarEnSegundos = segundos }, ct);
    };
});

// ====================== CORS ======================
builder.Services.AddCors(options =>
{
    var origins = new List<string>
    {
        "http://localhost:4200",
        "https://clinicasalegria.vercel.app",
        "https://clinicas-alegria.vercel.app"
    };

    // Orígenes LAN solo en desarrollo — no exponer HTTP plano en producción
    if (builder.Environment.IsDevelopment())
    {
        origins.AddRange(new[]
        {
            "http://192.168.1.16",
            "http://192.168.1.16:4200",
            "http://192.168.1.49",
            "http://192.168.1.49:4200"
        });
    }

    options.AddPolicy("AllowAngular", policy =>
        policy.WithOrigins(origins.ToArray())
              .AllowAnyHeader()
              .AllowAnyMethod()
    );
});

// ====================== CONTROLADORES & SWAGGER ======================
builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();

// ✅ SWAGGER CON CONFIGURACIÓN JWT
builder.Services.AddSwaggerGen(options =>
{
    options.SwaggerDoc("v1", new Microsoft.OpenApi.Models.OpenApiInfo
    {
        Title = "Clínica Alegría API",
        Version = "v1",
        Description = "API para gestión de clínica dental"
    });

    options.AddSecurityDefinition("Bearer", new Microsoft.OpenApi.Models.OpenApiSecurityScheme
    {
        Name = "Authorization",
        Type = Microsoft.OpenApi.Models.SecuritySchemeType.Http,
        Scheme = "bearer",
        BearerFormat = "JWT",
        In = Microsoft.OpenApi.Models.ParameterLocation.Header,
        Description = "Ingresa tu token JWT en el formato: Bearer {token}"
    });

    options.AddSecurityRequirement(new Microsoft.OpenApi.Models.OpenApiSecurityRequirement
    {
        {
            new Microsoft.OpenApi.Models.OpenApiSecurityScheme
            {
                Reference = new Microsoft.OpenApi.Models.OpenApiReference
                {
                    Type = Microsoft.OpenApi.Models.ReferenceType.SecurityScheme,
                    Id = "Bearer"
                }
            },
            Array.Empty<string>()
        }
    });

    options.CustomSchemaIds(type => type.FullName);
});

// ====================== JWT ======================
builder.Services.AddScoped<JwtService>();
builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer(options =>
    {
        options.TokenValidationParameters = new TokenValidationParameters
        {
            ValidateIssuer = true,
            ValidateAudience = true,
            ValidateLifetime = true,
            ValidateIssuerSigningKey = true,
            ValidIssuer = builder.Configuration["Jwt:Issuer"],
            ValidAudience = builder.Configuration["Jwt:Audience"],
            IssuerSigningKey = new SymmetricSecurityKey(
                Encoding.UTF8.GetBytes(builder.Configuration["Jwt:Key"]
                    ?? throw new InvalidOperationException("JWT Key is not configured."))
            )
        };
    });

// ============== CONEXIÓN SQL ==============
builder.Services.AddScoped<IDbConnection>(sp =>
{
    var cfg = sp.GetRequiredService<IConfiguration>();
    var connString = cfg.GetConnectionString("DefaultConnection");
    var conn = new SqlConnection(connString);
    return conn;
});

Dapper.DefaultTypeMap.MatchNamesWithUnderscores = true;

// ====================== REPOSITORIOS ======================
builder.Services.AddScoped<IAseguradorasRepo, AseguradorasRepo>();
builder.Services.AddScoped<CalidadRepo>();
builder.Services.AddScoped<CanalConfirmacionRepo>();
builder.Services.AddScoped<CitaRepo>();
builder.Services.AddScoped<ConsultorioRepo>();
builder.Services.AddScoped<EspecialidadRepo>();
builder.Services.AddScoped<EstadoCitaRepo>();
builder.Services.AddScoped<EstadoCivilRepo>();
builder.Services.AddScoped<GeneroRepo>();
builder.Services.AddScoped<MaterialRepo>();
builder.Services.AddScoped<MedicamentoCatalogoRepo>();
builder.Services.AddScoped<MetodoPagoRepo>();
builder.Services.AddScoped<MotivoCitaRepo>();
builder.Services.AddScoped<OrigenPacienteRepo>();
builder.Services.AddScoped<PadecimientoCatalogoRepo>();
builder.Services.AddScoped<PiezaDentalRepo>();
builder.Services.AddScoped<PreferenciaCatalogoRepo>();
builder.Services.AddScoped<ProcedimientoRepo>();
builder.Services.AddScoped<ResultadoConfirmacionRepo>();
builder.Services.AddScoped<RolRepo>();
builder.Services.AddScoped<SedeRepo>();
builder.Services.AddScoped<TipoSangreRepo>();
builder.Services.AddScoped<OdontologoRepo>();
builder.Services.AddScoped<MaterialEsperaRepo>();
builder.Services.AddScoped<PacienteRepo>();
builder.Services.AddScoped<UsuarioRepo>();
builder.Services.AddScoped<PacientePreferenciaRepo>();
builder.Services.AddScoped<PacienteSeguroRepo>();
builder.Services.AddScoped<TratamientoRepo>();
builder.Services.AddScoped<PlanTratamientoRepo>();
builder.Services.AddScoped<RolesPermisosRepo>();
builder.Services.AddScoped<PermisosRepo>();
builder.Services.AddScoped<IWaPlantillaRepo, WaPlantillaRepo>();
builder.Services.AddScoped<IWaTemplateService, WaTemplateService>();
builder.Services.AddScoped<ICitaWhatsappRepo, CitaWhatsappRepo>();
builder.Services.AddScoped<IAntecedenteMedicoRepo, AntecedenteMedicoRepo>();
builder.Services.AddScoped<IHistoriaOdontologicaRepo, HistoriaOdontologicaRepo>();
builder.Services.AddScoped<CatalogoRepo>();
builder.Services.AddScoped<PresupuestoRepo>();
builder.Services.AddScoped<ExploracionClinicaRepo>();
builder.Services.AddScoped<OdontogramaRepo>();
builder.Services.AddScoped<RadiografiaRepo>();
builder.Services.AddScoped<CatalogoOdontologicoRepo>();
// Marketing desactivado (26/11/2026); ver MarketingController.cs.
// builder.Services.AddScoped<MarketingRepo>();
var blobConnStr = builder.Configuration["AzureStorage:ConnectionString"];
if (!string.IsNullOrWhiteSpace(blobConnStr))
    builder.Services.AddScoped<IBlobStorageService, BlobStorageService>();
else
    builder.Services.AddScoped<IBlobStorageService, NullBlobStorageService>();
builder.Services.AddScoped<RefreshTokenRepo>();
builder.Services.AddHttpClient<IGeminiService, GeminiService>();
builder.Services.AddScoped<RecordatorioRepo>();
builder.Services.AddHostedService<RecordatorioBackgroundService>();
// P22 (S-070): "Olvidé mi contraseña" en segundo plano, para no revelar si el correo existe.
builder.Services.AddSingleton<ColaRestablecerContrasena>();
builder.Services.AddSingleton(new LimiteRestablecer(forgotPorCuentaHora));
builder.Services.AddHostedService<RestablecerContrasenaBackgroundService>();
// P22 (S-065): dispositivos de confianza. Clave propia opcional (Auth:ClaveDispositivo);
// si no hay, se deriva de Jwt:Key: no hace falta configurar nada nuevo en Azure.
builder.Services.AddMemoryCache();
builder.Services.AddSingleton(new DispositivoConfiable(DispositivoConfiable.ClaveDesdeConfiguracion(
    builder.Configuration["Auth:ClaveDispositivo"],
    builder.Configuration["Jwt:Key"] ?? throw new InvalidOperationException("JWT Key is not configured."))));
builder.Services.AddScoped<RecetaRepo>();
builder.Services.AddSingleton<RecetaPdfService>();
builder.Services.AddScoped<ReportesRepo>();
builder.Services.AddScoped<ConsentimientoRepo>();
builder.Services.AddSingleton<ConsentimientoPdfService>();
builder.Services.AddScoped<NotaEvolucionRepo>();

// ====================== DENTAL AI SERVICE ======================
builder.Services.AddHttpClient("DentalAI", client =>
{
    var baseUrl = builder.Configuration["DentalAI:BaseUrl"]
                  ?? "https://dental-ai-service.azurewebsites.net";
    client.BaseAddress = new Uri(baseUrl);
    client.Timeout = TimeSpan.FromSeconds(60); // inferencia puede tardar ~5-10s
});
builder.Services.AddScoped<DentalAIService>();
builder.Services.AddScoped<IAFeedbackRepo>();
builder.Services.AddScoped<RecepcionRepo>();
builder.Services.AddScoped<AgendaBloqueoRepo>();
builder.Services.AddScoped<EstadoCuentaRepo>();
builder.Services.AddSingleton<EstadoCuentaPdfService>();
builder.Services.AddScoped<CierreCajaRepo>();
builder.Services.AddSingleton<CierreCajaPdfService>();

// Reporte de honorarios por doctor (solo lectura, desde los cobros)
builder.Services.AddSingleton<HonorariosCalculator>();
builder.Services.AddScoped<HonorariosRepo>();
builder.Services.AddScoped<GerenciaRepo>();   // reportes de gerencia (P16): depende de HonorariosRepo
builder.Services.AddSingleton<HonorariosPdfService>();
builder.Services.AddScoped<ComisionesRepo>();
builder.Services.AddScoped<NotasPersonalesRepo>();

// ====================== CONFIGURAR LÍMITE DE ARCHIVOS (10 MB) ======================

builder.Services.Configure<FormOptions>(options =>
{
    options.MultipartBodyLengthLimit = 10 * 1024 * 1024; // 10 MB
});

// ====================== RECURRENTE ======================
builder.Services.Configure<RecurrenteOptions>(
    builder.Configuration.GetSection("Recurrente"));
builder.Services.AddHttpClient<RecurrenteClient>();

var app = builder.Build();
foreach (var aviso in avisosRateLimit)
    app.Logger.LogWarning("{Aviso}", aviso);

// ====================== MIDDLEWARE ======================
if (app.Environment.IsDevelopment())
{
    app.UseDeveloperExceptionPage();
    app.UseSwagger();
    app.UseSwaggerUI();
}
else
{
    // En producción: no exponer stack traces al cliente
    app.UseExceptionHandler(errorApp =>
    {
        errorApp.Run(async context =>
        {
            context.Response.StatusCode = 500;
            context.Response.ContentType = "application/json";
            await context.Response.WriteAsync("{\"error\":\"Error interno del servidor.\"}");
        });
    });
}

// Azure App Service termina TLS externamente — UseHttpsRedirection no aplica detrás del proxy
// CORS antes del límite de intentos: el preflight OPTIONS no consume el límite y el
// 429 sale con sus encabezados CORS (si no, el navegador lo ve como error de red). P11c.
app.UseCors("AllowAngular");
app.UseRateLimiter();
app.UseAuthentication();
app.UseAuthorization();
app.MapControllers();
app.Run();

// ====================== OPCIONES RECURRENTE ======================
public sealed class RecurrenteOptions
{
    public string BaseUrl { get; set; } = default!;
    public string PublicKey { get; set; } = default!;
    public string SecretKey { get; set; } = default!;
}