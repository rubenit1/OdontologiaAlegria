using AppOdontologia.Services;
using MailKit;
using Microsoft.AspNetCore.Authentication.JwtBearer;


// Configuración de correo (MailSettings)
builder.Services.Configure<MailSettings>(
    builder.Configuration.GetSection("MailSettings"));
builder.Services.AddTransient<IEmailService, EmailService>();

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
// 1. Agregar la política de CORS
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowAngular",
    policy => policy.WithOrigins(
            "http://localhost:4200",        // Angular en dev
            "https://clinicasalegria.vercel.app" // si luego tienes front en producción
        )
        .AllowAnyHeader()
        .AllowAnyMethod()
    );
});
builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

// Configuraci�n de JWT
builder.Services.AddScoped<JwtService>();
builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer(options =>
    {
        options.TokenValidationParameters = new Microsoft.IdentityModel.Tokens.TokenValidationParameters
        {
            ValidateIssuer = true,
            ValidateAudience = true,
            ValidateLifetime = true,
            ValidateIssuerSigningKey = true,
            ValidIssuer = builder.Configuration["Jwt:Issuer"],
            ValidAudience = builder.Configuration["Jwt:Audience"],
            IssuerSigningKey = new Microsoft.IdentityModel.Tokens.SymmetricSecurityKey(
                System.Text.Encoding.UTF8.GetBytes(
                    builder.Configuration["Jwt:Key"] ?? throw new InvalidOperationException("JWT Key is not configured.")
                )
            )
        };
    });

// Inyección de dependencias de repositorios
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
builder.Services.AddScoped<PacienteAlergiaMedRepo>();
builder.Services.AddScoped<PacienteMedicamentoActualRepo>();
builder.Services.AddScoped<PacientePadecimientoRepo>();
builder.Services.AddScoped<PacientePreferenciaRepo>();
builder.Services.AddScoped<PacienteSeguroRepo>();
builder.Services.AddScoped<TratamientoRepo>();
builder.Services.AddScoped<PlanTratamientoRepo>();
builder.Services.Configure<MailSettings>(builder.Configuration.GetSection("MailSettings"));
builder.Services.AddTransient<MailService>();

// quedan pendientes por realizar estado pago y lista precio, ultimo confuso.
var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();
app.UseCors("AllowAngular"); // 2. Usar la política de CORS
app.UseAuthentication();
app.UseAuthorization();

app.MapControllers();

app.Run();