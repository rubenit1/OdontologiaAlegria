using AppOdontologia.Services;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.IdentityModel.Tokens;
using System.Text;

var builder = WebApplication.CreateBuilder(args);

// ✅ Política de CORS: permitir TODOS los orígenes, headers y métodos
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowAll",
        policy => policy
            .AllowAnyOrigin()
            .AllowAnyHeader()
            .AllowAnyMethod()
    );
});

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

// ✅ Configuración de JWT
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
                Encoding.UTF8.GetBytes(
                    builder.Configuration["Jwt:Key"] ??
                    throw new InvalidOperationException("JWT Key is not configured.")
                )
            )
        };
    });

// ✅ Inyección de dependencias de repositorios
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

var app = builder.Build();

// ✅ Swagger solo en desarrollo
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

// ✅ Importante: activar la política global de CORS antes de Auth
app.UseCors("AllowAll");

app.UseAuthentication();
app.UseAuthorization();

app.MapControllers();

app.Run();
