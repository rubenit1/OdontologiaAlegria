using Dapper;
using DTOs.Receta;
using Microsoft.Data.SqlClient;

public class RecetaRepo
{
    private readonly string _cs;

    public RecetaRepo(IConfiguration cfg)
        => _cs = cfg.GetConnectionString("DefaultConnection")!;

    public async Task<int> CrearAsync(RecetaCreateDto dto)
    {
        using var conn = new SqlConnection(_cs);
        await conn.OpenAsync();
        using var tx = conn.BeginTransaction();

        var recetaId = await conn.ExecuteScalarAsync<int>(@"
            INSERT INTO receta (paciente_id, odontologo_id, cita_id, diagnostico, indicaciones_generales)
            OUTPUT INSERTED.id
            VALUES (@PacienteId, @OdontologoId, @CitaId, @Diagnostico, @IndicacionesGenerales)",
            dto, tx);

        for (int i = 0; i < dto.Items.Count; i++)
        {
            var item = dto.Items[i];
            item.Orden = i + 1;
            await conn.ExecuteAsync(@"
                INSERT INTO receta_item (receta_id, medicamento_id, nombre_medicamento, dosis, frecuencia, duracion, instrucciones, orden)
                VALUES (@recetaId, @MedicamentoId, @NombreMedicamento, @Dosis, @Frecuencia, @Duracion, @Instrucciones, @Orden)",
                new
                {
                    recetaId,
                    item.MedicamentoId,
                    item.NombreMedicamento,
                    item.Dosis,
                    item.Frecuencia,
                    item.Duracion,
                    item.Instrucciones,
                    item.Orden
                }, tx);
        }

        tx.Commit();
        return recetaId;
    }

    public async Task<RecetaDto?> ObtenerAsync(int id)
    {
        using var conn = new SqlConnection(_cs);

        var receta = await conn.QueryFirstOrDefaultAsync<RecetaDto>(@"
            SELECT
                r.id,
                r.paciente_id,
                p.nombre + ' ' + p.apellido  AS paciente_nombre,
                p.email                       AS paciente_email,
                p.telefono                    AS paciente_telefono,
                r.odontologo_id,
                o.nombre + ' ' + o.apellido  AS odontologo_nombre,
                o.matricula                  AS odontologo_matricula,
                r.cita_id,
                r.fecha,
                r.diagnostico,
                r.indicaciones_generales,
                r.estado
            FROM receta r
            INNER JOIN paciente   p ON r.paciente_id   = p.id
            INNER JOIN odontologo o ON r.odontologo_id = o.id
            WHERE r.id = @id", new { id });

        if (receta is null) return null;

        receta.Items = (await conn.QueryAsync<RecetaItemDto>(@"
            SELECT id, receta_id, medicamento_id, nombre_medicamento, dosis, frecuencia, duracion, instrucciones, orden
            FROM receta_item
            WHERE receta_id = @id
            ORDER BY orden", new { id })).AsList();

        return receta;
    }

    public async Task<IEnumerable<RecetaDto>> ListarPorPacienteAsync(int pacienteId)
    {
        using var conn = new SqlConnection(_cs);
        var recetas = (await conn.QueryAsync<RecetaDto>(@"
            SELECT
                r.id,
                r.paciente_id,
                p.nombre + ' ' + p.apellido  AS paciente_nombre,
                p.email                       AS paciente_email,
                p.telefono                    AS paciente_telefono,
                r.odontologo_id,
                o.nombre + ' ' + o.apellido  AS odontologo_nombre,
                o.matricula                  AS odontologo_matricula,
                r.cita_id,
                r.fecha,
                r.diagnostico,
                r.indicaciones_generales,
                r.estado
            FROM receta r
            INNER JOIN paciente   p ON r.paciente_id   = p.id
            INNER JOIN odontologo o ON r.odontologo_id = o.id
            WHERE r.paciente_id = @pacienteId
            ORDER BY r.created_at DESC", new { pacienteId })).AsList();

        if (recetas.Count > 0)
        {
            var ids = recetas.Select(r => r.Id).ToArray();
            var items = (await conn.QueryAsync<RecetaItemDto>(@"
                SELECT id, receta_id, medicamento_id, nombre_medicamento,
                       dosis, frecuencia, duracion, instrucciones, orden
                FROM receta_item
                WHERE receta_id IN @ids
                ORDER BY receta_id, orden", new { ids })).ToLookup(i => i.RecetaId);

            foreach (var r in recetas)
                r.Items = items[r.Id].ToList();
        }

        return recetas;
    }

    public async Task AnularAsync(int id)
    {
        using var conn = new SqlConnection(_cs);
        await conn.ExecuteAsync("UPDATE receta SET estado = 'ANULADA' WHERE id = @id", new { id });
    }
}
