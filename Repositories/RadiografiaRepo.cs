using System.Data;
using Dapper;
using Microsoft.Data.SqlClient;
using DTOs.Radiografia;

public sealed class RadiografiaRepo
{
    private readonly string _cs;
    private const string SP_AGREGAR = "dbo.sp_agregar_radiografia";

    private sealed class ProcMsg
    {
        public string Mensaje { get; set; } = string.Empty;
        public int? Codigo { get; set; }
    }

    private sealed class CrearFlexible
    {
        public string Mensaje { get; set; } = string.Empty;
        public int? Codigo { get; set; }
        public int? RadiogafiaId { get; set; } // Nota: el SP tiene un typo "RadiogafiaId"
    }

    private static (bool ok, string mensaje, int? codigo) Map(ProcMsg? pm)
        => pm is null
            ? (true, "OK", null)
            : (!(pm.Codigo is >= 400), pm.Mensaje, pm.Codigo);

    public RadiografiaRepo(IConfiguration cfg)
        => _cs = cfg.GetConnectionString("DefaultConnection")
            ?? throw new InvalidOperationException("Connection string 'DefaultConnection' not found.");

    // CREATE
    public async Task<(bool ok, string mensaje, int? id)> CrearAsync(RadiografiaCreateDto dto)
    {
        using var conn = new SqlConnection(_cs);

        var parameters = new
        {
            exploracion_id = dto.ExploracionId,
            tipo_radiografia_id = dto.TipoRadiografiaId,
            dientes_incluidos = dto.DientesIncluidos,
            archivo_url = dto.ArchivoUrl
        };

        var result = await conn.QueryFirstOrDefaultAsync<CrearFlexible>(
            SP_AGREGAR,
            parameters,
            commandType: CommandType.StoredProcedure);

        if (result?.Codigo is >= 400)
        {
            return (false, result.Mensaje, result.Codigo);
        }

        return result is null || result.RadiogafiaId is null
            ? (false, result?.Mensaje ?? "No se recibió ID de radiografía.", result?.Codigo)
            : (true, result.Mensaje, result.RadiogafiaId);
    }

    // READ - Listar por exploración
    public async Task<IEnumerable<RadiografiaDto>> ListarPorExploracionAsync(int exploracionId)
    {
        using var conn = new SqlConnection(_cs);

        var sql = @"
            SELECT 
                r.id AS Id,
                r.exploracion_id AS ExploracionId,
                r.tipo_radiografia_id AS TipoRadiografiaId,
                tr.nombre AS TipoRadiografiaNombre,
                r.dientes_incluidos AS DientesIncluidos,
                r.archivo_url AS ArchivoUrl,
                r.fecha AS Fecha,
                r.estado AS Estado
            FROM radiografia r
            INNER JOIN tipo_radiografia tr ON r.tipo_radiografia_id = tr.id
            WHERE r.exploracion_id = @ExploracionId
              AND r.estado = 1
            ORDER BY r.fecha DESC";

        return await conn.QueryAsync<RadiografiaDto>(sql, new { ExploracionId = exploracionId });
    }

    // READ - Obtener por ID
    public async Task<RadiografiaDto?> ObtenerAsync(int id)
    {
        using var conn = new SqlConnection(_cs);

        var sql = @"
            SELECT 
                r.id AS Id,
                r.exploracion_id AS ExploracionId,
                r.tipo_radiografia_id AS TipoRadiografiaId,
                tr.nombre AS TipoRadiografiaNombre,
                r.dientes_incluidos AS DientesIncluidos,
                r.archivo_url AS ArchivoUrl,
                r.fecha AS Fecha,
                r.estado AS Estado
            FROM radiografia r
            INNER JOIN tipo_radiografia tr ON r.tipo_radiografia_id = tr.id
            WHERE r.id = @Id";

        return await conn.QueryFirstOrDefaultAsync<RadiografiaDto>(sql, new { Id = id });
    }

    // UPDATE
    public async Task<(bool ok, string mensaje, int? codigo)> ActualizarAsync(int id, RadiografiaUpdateDto dto)
    {
        using var conn = new SqlConnection(_cs);

        var sql = @"
            UPDATE radiografia
            SET 
                tipo_radiografia_id = ISNULL(@TipoRadiografiaId, tipo_radiografia_id),
                dientes_incluidos = ISNULL(@DientesIncluidos, dientes_incluidos),
                archivo_url = ISNULL(@ArchivoUrl, archivo_url)
            WHERE id = @Id AND estado = 1";

        var affectedRows = await conn.ExecuteAsync(sql, new
        {
            Id = id,
            TipoRadiografiaId = dto.TipoRadiografiaId,
            DientesIncluidos = dto.DientesIncluidos,
            ArchivoUrl = dto.ArchivoUrl
        });

        if (affectedRows == 0)
        {
            return (false, "Radiografía no encontrada o ya desactivada.", 404);
        }

        return (true, "Radiografía actualizada correctamente.", 200);
    }

    // DELETE (Soft delete)
    public async Task<(bool ok, string mensaje, int? codigo)> DesactivarAsync(int id)
    {
        using var conn = new SqlConnection(_cs);

        var sql = @"
            UPDATE radiografia
            SET estado = 0
            WHERE id = @Id AND estado = 1";

        var affectedRows = await conn.ExecuteAsync(sql, new { Id = id });

        if (affectedRows == 0)
        {
            return (false, "Radiografía no encontrada o ya desactivada.", 404);
        }

        return (true, "Radiografía desactivada correctamente.", 200);
    }
}