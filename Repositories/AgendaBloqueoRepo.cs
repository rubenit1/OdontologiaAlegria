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
            "EXEC dbo.sp_crud_agenda_bloqueo @accion, @odontologo_id, @fecha_desde, @fecha_hasta",
            new
            {
                accion        = "LISTAR",
                odontologo_id = odontologoId,
                fecha_desde   = fechaDesde,
                fecha_hasta   = fechaHasta
            });
    }

    public async Task<int> CrearAsync(CrearBloqueoDto dto, int creadoPorId)
    {
        using var conn = new SqlConnection(_cs);
        var result = await conn.QuerySingleAsync<dynamic>(
            @"EXEC dbo.sp_crud_agenda_bloqueo
                @accion, @odontologo_id, @sede_id, @consultorio_id,
                @fecha_inicio, @fecha_fin, @motivo, @creado_por_id",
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
            });
        return (int)result.id;
    }

    public async Task EliminarAsync(int id)
    {
        using var conn = new SqlConnection(_cs);
        await conn.ExecuteAsync(
            "EXEC dbo.sp_crud_agenda_bloqueo @accion, @id",
            new { accion = "ELIMINAR", id });
    }
}
