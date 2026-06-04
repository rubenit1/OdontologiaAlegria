using Dapper;
using DTOs.Consentimiento;
using Microsoft.Data.SqlClient;

public class ConsentimientoRepo
{
    private readonly string _cs;

    public ConsentimientoRepo(IConfiguration cfg)
        => _cs = cfg.GetConnectionString("DefaultConnection")!;

    public async Task<IEnumerable<ConsentimientoTipoDto>> ListarTiposAsync()
    {
        using var conn = new SqlConnection(_cs);
        return await conn.QueryAsync<ConsentimientoTipoDto>(
            "SELECT id, nombre, texto_legal FROM consentimiento_tipo WHERE activo = 1 ORDER BY nombre");
    }

    public async Task<IEnumerable<ConsentimientoDto>> ListarPorPacienteAsync(int pacienteId)
    {
        using var conn = new SqlConnection(_cs);
        return await conn.QueryAsync<ConsentimientoDto>(@"
            SELECT
                c.id,
                c.paciente_id,
                p.nombre + ' ' + p.apellido AS paciente_nombre,
                c.odontologo_id,
                o.nombre + ' ' + o.apellido AS odontologo_nombre,
                c.tipo_id,
                t.nombre                    AS tipo_nombre,
                c.cita_id,
                c.fecha,
                c.observaciones,
                c.estado,
                c.firma_base64
            FROM consentimiento c
            INNER JOIN paciente          p ON c.paciente_id   = p.id
            INNER JOIN odontologo        o ON c.odontologo_id = o.id
            INNER JOIN consentimiento_tipo t ON c.tipo_id     = t.id
            WHERE c.paciente_id = @pacienteId
            ORDER BY c.fecha DESC", new { pacienteId });
    }

    public async Task<ConsentimientoDto?> ObtenerAsync(int id)
    {
        using var conn = new SqlConnection(_cs);
        return await conn.QueryFirstOrDefaultAsync<ConsentimientoDto>(@"
            SELECT
                c.id,
                c.paciente_id,
                p.nombre + ' ' + p.apellido AS paciente_nombre,
                c.odontologo_id,
                o.nombre + ' ' + o.apellido AS odontologo_nombre,
                c.tipo_id,
                t.nombre                    AS tipo_nombre,
                t.texto_legal,
                c.cita_id,
                c.fecha,
                c.observaciones,
                c.estado,
                c.firma_base64
            FROM consentimiento c
            INNER JOIN paciente          p ON c.paciente_id   = p.id
            INNER JOIN odontologo        o ON c.odontologo_id = o.id
            INNER JOIN consentimiento_tipo t ON c.tipo_id     = t.id
            WHERE c.id = @id", new { id });
    }

    public async Task<int> CrearAsync(ConsentimientoCreateDto dto)
    {
        using var conn = new SqlConnection(_cs);
        return await conn.ExecuteScalarAsync<int>(@"
            INSERT INTO consentimiento (paciente_id, odontologo_id, tipo_id, cita_id, firma_base64, observaciones)
            OUTPUT INSERTED.id
            VALUES (@PacienteId, @OdontologoId, @TipoId, @CitaId, @FirmaBase64, @Observaciones)",
            dto);
    }

    public async Task RevocarAsync(int id)
    {
        using var conn = new SqlConnection(_cs);
        await conn.ExecuteAsync(
            "UPDATE consentimiento SET estado = 'REVOCADO' WHERE id = @id", new { id });
    }
}
