using AppOdontologia.Services;
using MailKit;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.IdentityModel.Tokens;
using System.Data;
using System.Text;
using Microsoft.Data.SqlClient;

var builder = WebApplication.CreateBuilder(args);

// ====================== CONFIGURACIÓN DE CORREO ======================
builder.Services.Configure<MailSettings>(
    builder.Configuration.GetSection("MailSettings"));
builder.Services.AddTransient<MailService>();

// ====================== CORS ======================
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowAngular", policy =>
        policy.WithOrigins(
            "http://localhost:4200",
            "https://clinicasalegria.vercel.app"
        )
        .AllowAnyHeader()
        .AllowAnyMethod()
    );
});

// ====================== CONTROLADORES & SWAGGER ======================
builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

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

//============== NOTIFICACIONES POR WHATSAPP ==============
// ============== CONEXIÓN SQL (Azure SQL con Microsoft.Data.SqlClient) ==============
builder.Services.AddScoped<IDbConnection>(sp =>
{
    var cfg = sp.GetRequiredService<IConfiguration>();
    var connString = cfg.GetConnectionString("DefaultConnection");
    // Usa Microsoft.Data.SqlClient.SqlConnection:
    var conn = new SqlConnection(connString);
    // Si quieres, puedes dejar que Dapper abra/cierre automáticamente:
    // conn.Open();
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
builder.Services.AddScoped<IWaPlantillaRepo, WaPlantillaRepo>(); //para las plantillas de whatsapp. esto para el mantenimiento
builder.Services.AddScoped<IWaTemplateService, WaTemplateService>(); //para las plantillas de whatsapp. esto para ambos (mantenimiento y envio)
builder.Services.AddScoped<ICitaWhatsappRepo, CitaWhatsappRepo>(); //para las plantillas de whatsapp. para el envio de las plantillas
builder.Services.AddScoped<IAntecedenteMedicoRepo, AntecedenteMedicoRepo>();
builder.Services.AddScoped<IHistoriaOdontologicaPacienteRepo, HistoriaOdontologicaPacienteRepo>();
// ============== MÓDULO ODONTOGRAMA ==============
builder.Services.AddScoped<ExploracionClinicaRepo>();
builder.Services.AddScoped<OdontogramaRepo>();
builder.Services.AddScoped<RadiografiaRepo>();
builder.Services.AddScoped<CatalogoOdontologicoRepo>();
// ====================== RECURRENTE ======================
builder.Services.Configure<RecurrenteOptions>(
    builder.Configuration.GetSection("Recurrente"));
builder.Services.AddHttpClient<RecurrenteClient>();
var app = builder.Build();

// ====================== MIDDLEWARE ======================
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();
app.UseCors("AllowAngular");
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