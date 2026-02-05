using System.Data;
using Dapper;
using Microsoft.Data.SqlClient;
using DTOs.Radiografia;

public sealed class RadiografiaRepo
{
    private readonly string _cs;
    private const string SP_CRUD = "dbo.sp_crud_radiografia";

    private sealed class ProcResult
    {
        public string Mensaje { get; set; } = string.Empty;
        public int? Codigo { get; set; }
        public int? Id { get; set; }
    }

    public RadiografiaRepo(IConfiguration cfg)
        => _cs = cfg.GetConnectionString("DefaultConnection")
            ?? throw new InvalidOperationException("Connection string 'DefaultConnection' not found.");

    // CREATE
    public async Task<(bool ok, string mensaje, int? id)> CrearAsync(
        int exploracionId,
        string categoria,
        string blobName,
        string? observaciones,
        string? dientesIncluidos,
        int creadoPorUsuarioId)
    {
        using var conn = new SqlConnection(_cs);

        var parameters = new
        {
            opcion = 'C',
            exploracion_id = exploracionId,
            categoria = categoria,
            blob_name = blobName,
            observaciones = observaciones,
            dientes_incluidos = dientesIncluidos,
            creado_por_usuario_id = creadoPorUsuarioId
        };

        var result = await conn.QueryFirstOrDefaultAsync<ProcResult>(
            SP_CRUD,
            parameters,
            commandType: CommandType.StoredProcedure);

        if (result?.Codigo is >= 400)
        {
            return (false, result.Mensaje, result.Codigo);
        }

        return result?.Id is not null
            ? (true, result.Mensaje, result.Id)
            : (false, result?.Mensaje ?? "No se recibió ID.", result?.Codigo);
    }

    // READ - Listar por exploración
    public async Task<IEnumerable<RadiografiaDto>> ListarPorExploracionAsync(int exploracionId)
    {
        using var conn = new SqlConnection(_cs);

        var parameters = new
        {
            opcion = 'R',
            exploracion_id = exploracionId
        };

        return await conn.QueryAsync<RadiografiaDto>(
            SP_CRUD,
            parameters,
            commandType: CommandType.StoredProcedure);
    }

    // READ - Obtener por ID
    public async Task<RadiografiaDto?> ObtenerAsync(int id)
    {
        using var conn = new SqlConnection(_cs);

        var parameters = new
        {
            opcion = 'I',
            id = id
        };

        return await conn.QueryFirstOrDefaultAsync<RadiografiaDto>(
            SP_CRUD,
            parameters,
            commandType: CommandType.StoredProcedure);
    }

    // UPDATE (solo metadatos, no archivo)
    public async Task<(bool ok, string mensaje, int? codigo)> ActualizarAsync(int id, RadiografiaUpdateDto dto)
    {
        using var conn = new SqlConnection(_cs);

        var parameters = new
        {
            opcion = 'U',
            id = id,
            categoria = dto.Categoria,
            observaciones = dto.Observaciones,
            dientes_incluidos = dto.DientesIncluidos
        };

        var result = await conn.QueryFirstOrDefaultAsync<ProcResult>(
            SP_CRUD,
            parameters,
            commandType: CommandType.StoredProcedure);

        if (result?.Codigo == 404)
        {
            return (false, result.Mensaje, 404);
        }

        if (result?.Codigo is >= 400)
        {
            return (false, result.Mensaje, result.Codigo);
        }

        return (true, result?.Mensaje ?? "Actualizado correctamente.", 200);
    }

    // DELETE (Soft delete)
    public async Task<(bool ok, string mensaje, int? codigo)> DesactivarAsync(int id)
    {
        using var conn = new SqlConnection(_cs);

        var parameters = new
        {
            opcion = 'D',
            id = id
        };

        var result = await conn.QueryFirstOrDefaultAsync<ProcResult>(
            SP_CRUD,
            parameters,
            commandType: CommandType.StoredProcedure);

        if (result?.Codigo == 404)
        {
            return (false, result.Mensaje, 404);
        }

        if (result?.Codigo is >= 400)
        {
            return (false, result.Mensaje, result.Codigo);
        }

        return (true, result?.Mensaje ?? "Desactivado correctamente.", 200);
    }
}