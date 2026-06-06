using Dapper;
using DTOs.Recordatorio;
using Microsoft.Data.SqlClient;

public class RecordatorioRepo
{
    private readonly string _cs;

    private const string QueryCitasPendientes = @"
        SELECT
            c.id,
            c.fecha_hora_inicio,
            c.fecha_hora_fin,
            p.nombre + ' ' + p.apellido  AS paciente_nombre,
            p.email                       AS paciente_email,
            p.telefono                    AS paciente_telefono,
            o.nombre + ' ' + o.apellido  AS odontologo_nombre,
            s.nombre                      AS sede_nombre
        FROM cita c
        INNER JOIN paciente  p ON c.paciente_id  = p.id
        INNER JOIN odontologo o ON c.odontologo_id = o.id
        INNER JOIN sede       s ON c.sede_id       = s.id
        WHERE c.estado_id IN (1, 2)
          AND c.fecha_hora_inicio BETWEEN DATEADD(HOUR, @horasMin, GETDATE())
                                      AND DATEADD(HOUR, @horasMax, GETDATE())
          AND NOT EXISTS (
              SELECT 1 FROM recordatorio_log rl
              WHERE rl.cita_id = c.id
                AND rl.tipo    = @tipo
                AND rl.canal   = 'EMAIL'
          )
          AND p.email IS NOT NULL
          AND LEN(TRIM(p.email)) > 0";

    public RecordatorioRepo(IConfiguration cfg)
        => _cs = cfg.GetConnectionString("DefaultConnection")!;

    public async Task<IEnumerable<CitaRecordatorioDto>> GetPendientes24hAsync()
    {
        using var conn = new SqlConnection(_cs);
        return await conn.QueryAsync<CitaRecordatorioDto>(
            QueryCitasPendientes,
            new { horasMin = 23, horasMax = 25, tipo = "24H" });
    }

    public async Task<IEnumerable<CitaRecordatorioDto>> GetPendientes2hAsync()
    {
        using var conn = new SqlConnection(_cs);
        return await conn.QueryAsync<CitaRecordatorioDto>(
            QueryCitasPendientes,
            new { horasMin = 1, horasMax = 3, tipo = "2H" });
    }

    public async Task<IEnumerable<CitaRecordatorioDto>> GetPendientesSeguimientoAsync()
    {
        using var conn = new SqlConnection(_cs);
        return await conn.QueryAsync<CitaRecordatorioDto>(@"
            SELECT
                c.id,
                c.fecha_hora_inicio,
                c.fecha_hora_fin,
                p.nombre + ' ' + p.apellido  AS paciente_nombre,
                p.email                       AS paciente_email,
                p.telefono                    AS paciente_telefono,
                o.nombre + ' ' + o.apellido  AS odontologo_nombre,
                s.nombre                      AS sede_nombre
            FROM cita c
            INNER JOIN paciente   p ON c.paciente_id   = p.id
            INNER JOIN odontologo o ON c.odontologo_id = o.id
            INNER JOIN sede       s ON c.sede_id       = s.id
            WHERE c.estado_id = 3
              AND c.fecha_hora_inicio BETWEEN DATEADD(DAY, -5, GETDATE())
                                         AND DATEADD(DAY, -3, GETDATE())
              AND NOT EXISTS (
                  SELECT 1 FROM recordatorio_log rl
                  WHERE rl.cita_id = c.id
                    AND rl.tipo    = 'SEGUIMIENTO'
                    AND rl.canal   = 'EMAIL'
              )
              AND p.email IS NOT NULL
              AND LEN(TRIM(p.email)) > 0");
    }

    public async Task LogAsync(int citaId, string tipo, string canal, bool exitoso, string? errorMsg = null)
    {
        using var conn = new SqlConnection(_cs);
        await conn.ExecuteAsync(
            @"INSERT INTO recordatorio_log (cita_id, tipo, canal, exitoso, error_msg)
              VALUES (@citaId, @tipo, @canal, @exitoso, @errorMsg)",
            new { citaId, tipo, canal, exitoso, errorMsg });
    }

    // Solo para pruebas: obtiene una cita específica sin filtro de tiempo
    public async Task<CitaRecordatorioDto?> GetPorIdAsync(int citaId)
    {
        using var conn = new SqlConnection(_cs);
        return await conn.QueryFirstOrDefaultAsync<CitaRecordatorioDto>(@"
            SELECT
                c.id,
                c.fecha_hora_inicio,
                c.fecha_hora_fin,
                p.nombre + ' ' + p.apellido  AS paciente_nombre,
                p.email                       AS paciente_email,
                p.telefono                    AS paciente_telefono,
                o.nombre + ' ' + o.apellido  AS odontologo_nombre,
                s.nombre                      AS sede_nombre
            FROM cita c
            INNER JOIN paciente  p ON c.paciente_id  = p.id
            INNER JOIN odontologo o ON c.odontologo_id = o.id
            INNER JOIN sede       s ON c.sede_id       = s.id
            WHERE c.id = @citaId",
            new { citaId });
    }
}
