// Repositories/CitaRepo.cs

using System.Data;
using Dapper;
using Microsoft.Data.SqlClient;
using DTOs.Cita;

public sealed class CitaRepo
{
    private readonly string _cs;
    private const string SP = "dbo.sp_crud_cita";

    public CitaRepo(IConfiguration cfg) => _cs = cfg.GetConnectionString("DefaultConnection")!;

    // Helper interno para mapear la respuesta del SP
    private sealed record ProcMsg(string Mensaje, int? Codigo);
    private static (bool ok, string mensaje, int? codigo) Map(ProcMsg? pm)
        => pm is null ? (true, "Operación exitosa.", 200) : (!(pm.Codigo is >= 400), pm.Mensaje, pm.Codigo);

    // C: Crear
    public async Task<(bool ok, string mensaje, int? codigo)> CrearAsync(CitaCreateDto dto)
    {
        using var conn = new SqlConnection(_cs);
        var pm = await conn.QueryFirstOrDefaultAsync<ProcMsg>(
            SP,
            new
            {
                opcion = 'C',
                paciente_id = dto.Paciente_Id,
                odontologo_id = dto.Odontologo_Id,
                sede_id = dto.Sede_Id,
                consultorio_id = dto.Consultorio_Id,
                fecha_hora_inicio = dto.Fecha_Hora_Inicio,
                fecha_hora_fin = dto.Fecha_Hora_Fin,
                motivo_id = dto.Motivo_Id,
                estado_id = dto.Estado_Id,
                creada_por_usuario_id = dto.Creada_Por_Usuario_Id,
                gcal_event_id = dto.Gcal_Event_Id,
                notas = dto.Notas
            },
            commandType: CommandType.StoredProcedure);
        
        // El SP para 'C' devuelve un mensaje y el ID. Adaptamos el mapeo.
        if (pm?.Mensaje.Contains("correctamente") == true && pm.Codigo.HasValue)
        {
            return (true, pm.Mensaje, pm.Codigo); // pm.Codigo aquí es el nuevo ID
        }
        return Map(pm);
    }

    // R: Listar (con filtros opcionales)
    public async Task<IEnumerable<CitaDto>> ListarAsync(int? id, int? paciente_id, int? odontologo_id, int? sede_id)
    {
        using var conn = new SqlConnection(_cs);
        return await conn.QueryAsync<CitaDto>(
            SP,
            new { 
                opcion = 'R', 
                id, 
                paciente_id, 
                odontologo_id, 
                sede_id 
            },
            commandType: CommandType.StoredProcedure);
    }
    
    // R: Obtener por ID
    public async Task<CitaDto?> ObtenerAsync(int id)
    {
        using var conn = new SqlConnection(_cs);
        return await conn.QueryFirstOrDefaultAsync<CitaDto>(
            SP,
            new { opcion = 'R', id }, // La opción 'R' del SP busca por ID si se le proporciona
            commandType: CommandType.StoredProcedure);
    }

    // U: Actualizar
    public async Task<(bool ok, string mensaje, int? codigo)> ActualizarAsync(int id, CitaUpdateDto dto)
    {
        using var conn = new SqlConnection(_cs);
        var pm = await conn.QueryFirstOrDefaultAsync<ProcMsg>(
            SP,
            new
            {
                opcion = 'U',
                id,
                paciente_id = dto.Paciente_Id,
                odontologo_id = dto.Odontologo_Id,
                sede_id = dto.Sede_Id,
                consultorio_id = dto.Consultorio_Id,
                fecha_hora_inicio = dto.Fecha_Hora_Inicio,
                fecha_hora_fin = dto.Fecha_Hora_Fin,
                motivo_id = dto.Motivo_Id,
                estado_id = dto.Estado_Id,
                gcal_event_id = dto.Gcal_Event_Id,
                notas = dto.Notas
            },
            commandType: CommandType.StoredProcedure);
        return Map(pm);
    }

    // D: Cancelar (soft delete)
    public async Task<(bool ok, string mensaje, int? codigo)> CancelarAsync(int id)
    {
        using var conn = new SqlConnection(_cs);
        var pm = await conn.QueryFirstOrDefaultAsync<ProcMsg>(
            SP,
            new { opcion = 'D', id },
            commandType: CommandType.StoredProcedure);
        return Map(pm);
    }
}