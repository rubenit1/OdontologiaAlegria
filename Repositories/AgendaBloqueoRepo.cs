using System.Data;
using Dapper;
using DTOs.AgendaBloqueo;
using Microsoft.Data.SqlClient;

public class AgendaBloqueoRepo
{
    private readonly string _cs;

    public AgendaBloqueoRepo(IConfiguration cfg)
        => _cs = cfg.GetConnectionString("DefaultConnection")!;

    public async Task<IEnumerable<AgendaBloqueoDto>> ListarAsync(
        int? odontologoId, DateTime? fechaDesde, DateTime? fechaHasta)
    {
        using var conn = new SqlConnection(_cs);
        return await conn.QueryAsync<AgendaBloqueoDto>(
            "dbo.sp_crud_agenda_bloqueo",
            new
            {
                accion        = "LISTAR",
                odontologo_id = odontologoId,
                fecha_desde   = fechaDesde,
                fecha_hasta   = fechaHasta
            },
            commandType: CommandType.StoredProcedure);
    }

    public async Task<int> CrearAsync(CrearBloqueoDto dto, int creadoPorId)
    {
        using var conn = new SqlConnection(_cs);
        var result = await conn.QuerySingleAsync<dynamic>(
            "dbo.sp_crud_agenda_bloqueo",
            new
            {
                accion         = "CREAR",
                odontologo_id  = dto.OdontologoId,
                sede_id        = dto.SedeId,
                consultorio_id = dto.ConsultorioId,
                fecha_inicio   = dto.FechaInicio,
                fecha_fin      = dto.FechaFin,
                motivo         = dto.Motivo,
                creado_por_id  = creadoPorId
            },
            commandType: CommandType.StoredProcedure);
        return (int)result.id;
    }

    public async Task EliminarAsync(int id)
    {
        using var conn = new SqlConnection(_cs);
        await conn.ExecuteAsync(
            "dbo.sp_crud_agenda_bloqueo",
            new { accion = "ELIMINAR", id },
            commandType: CommandType.StoredProcedure);
    }
}
