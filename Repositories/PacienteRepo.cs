using System.Data;
using Dapper;
using Microsoft.Data.SqlClient;
using DTOs.Paciente;

public sealed class PacienteRepo
{
    private readonly string _cs;
    private const string SP = "dbo.sp_crud_paciente";

    private sealed record ProcMsg(string Mensaje, int? Codigo);
    private sealed record CreateMsg(string Mensaje, int? Codigo, int? id);

    // Helper para mapear la respuesta del SP 
    private static (bool ok, string mensaje, int? codigo) Map(ProcMsg? pm)
        // Se asume éxito si no hay mensaje, o si el código es menor a 400 (códigos de éxito/info)
        => pm is null
            ? (true, "OK", null)
            : (!(pm.Codigo is >= 400), pm.Mensaje, pm.Codigo);

    // Constructor que inyecta la configuración
    public PacienteRepo(IConfiguration cfg) => _cs = cfg.GetConnectionString("DefaultConnection")
        ?? throw new InvalidOperationException("Connection string 'DefaultConnection' not found.");

    // Helper para crear los parámetros comunes del SP
    private static object CreateSpParams(string opcion, int? id, PacienteCreateDto? createDto, PacienteUpdateDto? updateDto)
    {
        // El mapeo de DateOnly a DateTime (que SQL Server usa) es correcto.
        return new
        {
            opcion,
            id,
            nombre = createDto?.Nombre ?? updateDto?.Nombre,
            apellido = createDto?.Apellido ?? updateDto?.Apellido,
            // Convertimos DateOnly? a DateTime? para que SQL Server lo acepte
            fecha_nacimiento = (createDto?.FechaNacimiento ?? updateDto?.FechaNacimiento)?.ToDateTime(TimeOnly.MinValue),
            genero_id = createDto?.GeneroId ?? updateDto?.GeneroId,
            estado_civil_id = createDto?.EstadoCivilId ?? updateDto?.EstadoCivilId,
            dpi = createDto?.Dpi ?? updateDto?.Dpi,
            nit = createDto?.Nit ?? updateDto?.Nit,
            direccion = createDto?.Direccion ?? updateDto?.Direccion,
            email = createDto?.Email ?? updateDto?.Email,
            telefono = createDto?.Telefono ?? updateDto?.Telefono,
            tipo_sangre_id = createDto?.TipoSangreId ?? updateDto?.TipoSangreId,
            origen_id = createDto?.OrigenId ?? updateDto?.OrigenId,
            referido_por_paciente_id = createDto?.ReferidoPorPacienteId ?? updateDto?.ReferidoPorPacienteId,
            sede_id = createDto?.SedeId ?? updateDto?.SedeId,
            estado = createDto?.Estado ?? updateDto?.Estado
        };
    }

    public async Task<(bool ok, string mensaje, int? id)> CrearAsync(PacienteCreateDto dto)
    {
        using var conn = new SqlConnection(_cs);

        var result = await conn.QueryFirstOrDefaultAsync<CreateMsg>(
            SP,
            CreateSpParams("C", null, dto, null), // Opción 'C' solo usa CreateDto
            commandType: CommandType.StoredProcedure);

        // AHORA FUNCIONA: Si el SP encontró un error de negocio (ej. DPI duplicado)
        // result.Codigo será 500 (o >= 400), y result.id será null.
        if (result?.Codigo is >= 400)
        {
            // Devolvemos el mensaje y el código de error del SP
            return (false, result.Mensaje, result.Codigo);
        }

        // Si el SP devolvió un ID (operación exitosa)
        return result is null || result.id is null
            ? (false, result?.Mensaje ?? "No se recibió ID de paciente nuevo.", result?.Codigo)
            : (true, result.Mensaje, result.id);
    }

    public async Task<IEnumerable<PacienteDto>> ListarActivosAsync()
    {
        using var conn = new SqlConnection(_cs);
        return await conn.QueryAsync<PacienteDto>(
            SP,
            CreateSpParams("R", null, null, null), // Opción 'R'
            commandType: CommandType.StoredProcedure);
    }

    public async Task<PacienteDto?> ObtenerAsync(int id)
    {
        using var conn = new SqlConnection(_cs);
        return await conn.QueryFirstOrDefaultAsync<PacienteDto>(
            SP,
            CreateSpParams("I", id, null, null), // Opción 'I'
            commandType: CommandType.StoredProcedure);
    }

    public async Task<(bool ok, string mensaje, int? codigo)> ActualizarAsync(int id, PacienteUpdateDto dto)
    {
        using var conn = new SqlConnection(_cs);

        var pm = await conn.QueryFirstOrDefaultAsync<ProcMsg>(
            SP,
            CreateSpParams("U", id, null, dto), // Opción 'U'
            commandType: CommandType.StoredProcedure);

        return Map(pm);
    }

    public async Task<(bool ok, string mensaje, int? codigo)> DesactivarAsync(int id)
    {
        using var conn = new SqlConnection(_cs);
        var pm = await conn.QueryFirstOrDefaultAsync<ProcMsg>(
            SP,
            CreateSpParams("D", id, null, null), // Opción 'D'
            commandType: CommandType.StoredProcedure);

        return Map(pm);
    }
}