using System.Data;
using Dapper;
using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Configuration;
using DTOs.Catalogo;

namespace Repositories;

public sealed class CatalogoRepo
{
    private readonly string _cs;
    private const string SP_CAT = "dbo.sp_crud_categoria_tratamiento";
    private const string SP_TRAT = "dbo.sp_crud_tratamiento_catalogo";

    // Helpers idénticos a PacienteRepo
    private sealed class ProcMsg { public string Mensaje { get; set; } = string.Empty; public int? Codigo { get; set; } }
    private sealed class CrearFlexible { public string Mensaje { get; set; } = string.Empty; public int? Codigo { get; set; } public int? id { get; set; } }
    private static (bool ok, string mensaje, int? codigo) Map(ProcMsg? pm) => pm is null ? (true, "OK", null) : (!(pm.Codigo is >= 400), pm.Mensaje, pm.Codigo);
    private static (bool ok, string mensaje, int? codigo, int? id) MapCrear(CrearFlexible? cf) => cf is null ? (true, "OK", null, null) : (!(cf.Codigo is >= 400), cf.Mensaje, cf.Codigo, cf.id);

    public CatalogoRepo(IConfiguration cfg) => _cs = cfg.GetConnectionString("DefaultConnection")
        ?? throw new InvalidOperationException("Connection string error.");

    // ================== CATEGORÍAS ==================

    public async Task<IEnumerable<CategoriaBusquedaDto>> ListarCategoriasAsync()
    {
        using var conn = new SqlConnection(_cs);
        return await conn.QueryAsync<CategoriaBusquedaDto>(SP_CAT, new { opcion = "R" }, commandType: CommandType.StoredProcedure);
    }

    public async Task<(bool ok, string mensaje, int? codigo, int? id)> CrearCategoriaAsync(CategoriaCreateDto dto)
    {
        using var conn = new SqlConnection(_cs);
        var pm = await conn.QueryFirstOrDefaultAsync<CrearFlexible>(SP_CAT,
            new { opcion = "C", nombre = dto.Nombre, descripcion = dto.Descripcion },
            commandType: CommandType.StoredProcedure);
        return MapCrear(pm);
    }

    public async Task<(bool ok, string mensaje, int? codigo)> ActualizarCategoriaAsync(int id, CategoriaUpdateDto dto)
    {
        using var conn = new SqlConnection(_cs);
        var pm = await conn.QueryFirstOrDefaultAsync<ProcMsg>(SP_CAT,
            new { opcion = "U", id, nombre = dto.Nombre, descripcion = dto.Descripcion },
            commandType: CommandType.StoredProcedure);
        return Map(pm);
    }

    public async Task<(bool ok, string mensaje, int? codigo)> DesactivarCategoriaAsync(int id)
    {
        using var conn = new SqlConnection(_cs);
        var pm = await conn.QueryFirstOrDefaultAsync<ProcMsg>(SP_CAT, new { opcion = "D", id }, commandType: CommandType.StoredProcedure);
        return Map(pm);
    }

    // ================== TRATAMIENTOS ==================

    public async Task<IEnumerable<TratamientoDto>> ListarTratamientosAsync()
    {
        using var conn = new SqlConnection(_cs);
        return await conn.QueryAsync<TratamientoDto>(SP_TRAT, new { opcion = "R" }, commandType: CommandType.StoredProcedure);
    }

    public async Task<IEnumerable<TratamientoBusquedaDto>> BuscarTratamientosAsync(string termino)
    {
        using var conn = new SqlConnection(_cs);
        return await conn.QueryAsync<TratamientoBusquedaDto>(SP_TRAT,
            new { opcion = "BUSCAR", nombre = termino }, commandType: CommandType.StoredProcedure);
    }

    public async Task<TratamientoDto?> ObtenerTratamientoAsync(int id)
    {
        using var conn = new SqlConnection(_cs);
        return await conn.QueryFirstOrDefaultAsync<TratamientoDto>(SP_TRAT, new { opcion = "I", id }, commandType: CommandType.StoredProcedure);
    }

    public async Task<(bool ok, string mensaje, int? codigo, int? id)> CrearTratamientoAsync(TratamientoCreateDto dto)
    {
        using var conn = new SqlConnection(_cs);
        var p = new
        {
            opcion = "C",
            categoria_id = dto.CategoriaId,
            nombre = dto.Nombre,
            descripcion = dto.Descripcion,
            precio_1 = dto.Precio1,
            precio_2 = dto.Precio2,
            precio_3 = dto.Precio3,
            usuario_id = dto.UsuarioId
        };
        var pm = await conn.QueryFirstOrDefaultAsync<CrearFlexible>(SP_TRAT, p, commandType: CommandType.StoredProcedure);
        return MapCrear(pm);
    }

    public async Task<(bool ok, string mensaje, int? codigo)> ActualizarTratamientoAsync(int id, TratamientoUpdateDto dto)
    {
        using var conn = new SqlConnection(_cs);
        var p = new
        {
            opcion = "U",
            id,
            categoria_id = dto.CategoriaId,
            nombre = dto.Nombre,
            descripcion = dto.Descripcion,
            precio_1 = dto.Precio1,
            precio_2 = dto.Precio2,
            precio_3 = dto.Precio3,
            usuario_id = dto.UsuarioId
        };
        var pm = await conn.QueryFirstOrDefaultAsync<ProcMsg>(SP_TRAT, p, commandType: CommandType.StoredProcedure);
        return Map(pm);
    }

    public async Task<(bool ok, string mensaje, int? codigo)> DesactivarTratamientoAsync(int id, int usuarioId)
    {
        using var conn = new SqlConnection(_cs);
        var pm = await conn.QueryFirstOrDefaultAsync<ProcMsg>(SP_TRAT, new { opcion = "D", id, usuario_id = usuarioId }, commandType: CommandType.StoredProcedure);
        return Map(pm);
    }
}