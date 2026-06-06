using Dapper;
using DTOs.NotaEvolucion;
using Microsoft.Data.SqlClient;

public class NotaEvolucionRepo
{
    private readonly string _cs;

    public NotaEvolucionRepo(IConfiguration cfg)
        => _cs = cfg.GetConnectionString("DefaultConnection")!;

    public async Task<NotaEvolucionDto> GuardarAsync(NotaEvolucionCreateDto dto)
    {
        using var conn = new SqlConnection(_cs);

        var id = await conn.ExecuteScalarAsync<int>(@"
            MERGE nota_evolucion AS target
            USING (SELECT @CitaId AS cita_id) AS source ON target.cita_id = source.cita_id
            WHEN MATCHED THEN
                UPDATE SET
                    subjetivo     = @Subjetivo,
                    objetivo      = @Objetivo,
                    evaluacion    = @Evaluacion,
                    [plan]        = @Plan,
                    updated_at    = GETDATE()
            WHEN NOT MATCHED THEN
                INSERT (cita_id, paciente_id, odontologo_id, subjetivo, objetivo, evaluacion, [plan])
                VALUES (@CitaId, @PacienteId, @OdontologoId, @Subjetivo, @Objetivo, @Evaluacion, @Plan)
            OUTPUT INSERTED.id;", dto);

        return (await ObtenerPorCitaAsync(dto.CitaId))!;
    }

    public async Task<NotaEvolucionDto?> ObtenerPorCitaAsync(int citaId)
    {
        using var conn = new SqlConnection(_cs);
        return await conn.QueryFirstOrDefaultAsync<NotaEvolucionDto>(@"
            SELECT
                n.id,
                n.cita_id,
                n.paciente_id,
                n.odontologo_id,
                o.nombre + ' ' + o.apellido AS odontologo_nombre,
                c.fecha_hora_inicio         AS fecha_cita,
                n.subjetivo,
                n.objetivo,
                n.evaluacion,
                n.[plan],
                n.created_at,
                n.updated_at
            FROM nota_evolucion n
            INNER JOIN odontologo o ON n.odontologo_id = o.id
            INNER JOIN cita       c ON n.cita_id       = c.id
            WHERE n.cita_id = @citaId", new { citaId });
    }

    public async Task<IEnumerable<NotaEvolucionDto>> ListarPorPacienteAsync(int pacienteId)
    {
        using var conn = new SqlConnection(_cs);
        return await conn.QueryAsync<NotaEvolucionDto>(@"
            SELECT
                n.id,
                n.cita_id,
                n.paciente_id,
                n.odontologo_id,
                o.nombre + ' ' + o.apellido AS odontologo_nombre,
                c.fecha_hora_inicio         AS fecha_cita,
                n.subjetivo,
                n.objetivo,
                n.evaluacion,
                n.[plan],
                n.created_at,
                n.updated_at
            FROM nota_evolucion n
            INNER JOIN odontologo o ON n.odontologo_id = o.id
            INNER JOIN cita       c ON n.cita_id       = c.id
            WHERE n.paciente_id = @pacienteId
            ORDER BY c.fecha_hora_inicio DESC", new { pacienteId });
    }
}
