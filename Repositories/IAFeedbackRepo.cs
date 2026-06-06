using Dapper;
using DTOs.DentalAI;
using Microsoft.Data.SqlClient;

public class IAFeedbackRepo
{
    private readonly string _cs;

    public IAFeedbackRepo(IConfiguration cfg)
        => _cs = cfg.GetConnectionString("DefaultConnection")!;

    public async Task<int> CrearAsync(IAFeedbackCreateDto dto, int usuarioId)
    {
        using var conn = new SqlConnection(_cs);
        return await conn.ExecuteScalarAsync<int>(@"
            INSERT INTO ia_feedback
                (radiografia_id, clase_modelo, confianza,
                 bbox_x1, bbox_y1, bbox_x2, bbox_y2,
                 veredicto, clase_real, usuario_id)
            OUTPUT INSERTED.id
            VALUES
                (@RadiografiaId, @ClaseModelo, @Confianza,
                 @BboxX1, @BboxY1, @BboxX2, @BboxY2,
                 @Veredicto, @ClaseReal, @UsuarioId)",
            new
            {
                dto.RadiografiaId, dto.ClaseModelo, dto.Confianza,
                dto.BboxX1, dto.BboxY1, dto.BboxX2, dto.BboxY2,
                dto.Veredicto, dto.ClaseReal, UsuarioId = usuarioId
            });
    }

    public async Task<IAFeedbackStatsDto> ObtenerEstadisticasAsync()
    {
        using var conn = new SqlConnection(_cs);
        var stats = await conn.QueryFirstAsync<IAFeedbackStatsDto>(@"
            SELECT
                COUNT(*)                                                          AS Total,
                SUM(CASE WHEN veredicto = 'CORRECTO'       THEN 1 ELSE 0 END)     AS Correctos,
                SUM(CASE WHEN veredicto = 'FALSO_POSITIVO' THEN 1 ELSE 0 END)     AS FalsosPositivos,
                SUM(CASE WHEN veredicto = 'CORREGIDO'      THEN 1 ELSE 0 END)     AS Corregidos
            FROM ia_feedback");

        stats.TasaAciertoPct = stats.Total > 0
            ? Math.Round((double)stats.Correctos / stats.Total * 100, 1)
            : 0;

        return stats;
    }
}
