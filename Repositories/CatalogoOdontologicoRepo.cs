using System.Data;
using Dapper;
using Microsoft.Data.SqlClient;
using DTOs.CatalogoOdontologico;

public sealed class CatalogoOdontologicoRepo
{
    private readonly string _cs;

    public CatalogoOdontologicoRepo(IConfiguration cfg)
        => _cs = cfg.GetConnectionString("DefaultConnection")
            ?? throw new InvalidOperationException("Connection string 'DefaultConnection' not found.");

    // ============================================================
    // VITALIDAD DENTAL
    // ============================================================
    public async Task<IEnumerable<CatalogoSimpleDto>> ListarVitalidadDentalAsync()
    {
        using var conn = new SqlConnection(_cs);

        var sql = "SELECT id AS Id, nombre AS Nombre, estado AS Estado FROM vitalidad_dental WHERE estado = 1";

        return await conn.QueryAsync<CatalogoSimpleDto>(sql);
    }

    // ============================================================
    // NIVEL CARIES
    // ============================================================
    public async Task<IEnumerable<CatalogoSimpleDto>> ListarNivelCariesAsync()
    {
        using var conn = new SqlConnection(_cs);

        var sql = "SELECT id AS Id, nombre AS Nombre, estado AS Estado FROM nivel_caries WHERE estado = 1";

        return await conn.QueryAsync<CatalogoSimpleDto>(sql);
    }

    // ============================================================
    // SUPERFICIE DENTAL
    // ============================================================
    public async Task<IEnumerable<CatalogoSimpleDto>> ListarSuperficieDentalAsync()
    {
        using var conn = new SqlConnection(_cs);

        var sql = "SELECT id AS Id, nombre AS Nombre, estado AS Estado FROM superficie_dental WHERE estado = 1";

        return await conn.QueryAsync<CatalogoSimpleDto>(sql);
    }

    // ============================================================
    // TIPO INFECCIÓN
    // ============================================================
    public async Task<IEnumerable<CatalogoSimpleDto>> ListarTipoInfeccionAsync()
    {
        using var conn = new SqlConnection(_cs);

        var sql = "SELECT id AS Id, nombre AS Nombre, estado AS Estado FROM tipo_infeccion WHERE estado = 1";

        return await conn.QueryAsync<CatalogoSimpleDto>(sql);
    }

    // ============================================================
    // TIPO MORDIDA
    // ============================================================
    public async Task<IEnumerable<CatalogoSimpleDto>> ListarTipoMordidaAsync()
    {
        using var conn = new SqlConnection(_cs);

        // P19: en el orden de la lámina 2 (Orden de V10); lo que no tenga orden va al final.
        var sql = @"SELECT id AS Id, nombre AS Nombre, estado AS Estado
                    FROM tipo_mordida
                    WHERE estado = 1
                    ORDER BY ISNULL(Orden, 999), id";

        return await conn.QueryAsync<CatalogoSimpleDto>(sql);
    }

    // ============================================================
    // ESTUDIOS COMPLEMENTARIOS (P19, V10)
    // ============================================================
    public async Task<IEnumerable<EstudioComplementarioDto>> ListarEstudiosComplementariosAsync()
    {
        using var conn = new SqlConnection(_cs);

        var sql = @"SELECT Id, Nombre, Orden, PermiteCantidad
                    FROM dbo.EstudioComplementario
                    WHERE Estado = 1
                    ORDER BY Orden, Id";

        return await conn.QueryAsync<EstudioComplementarioDto>(sql);
    }

    // ============================================================
    // TIPO RADIOGRAFÍA
    // ============================================================
    public async Task<IEnumerable<CatalogoSimpleDto>> ListarTipoRadiografiaAsync()
    {
        using var conn = new SqlConnection(_cs);

        var sql = "SELECT id AS Id, nombre AS Nombre, estado AS Estado FROM tipo_radiografia WHERE estado = 1";

        return await conn.QueryAsync<CatalogoSimpleDto>(sql);
    }

    // ============================================================
    // TRATAMIENTO CATÁLOGO
    // ============================================================
    public async Task<IEnumerable<TratamientoCatalogoDto>> ListarTratamientoCatalogoAsync()
    {
        using var conn = new SqlConnection(_cs);

        var sql = @"
            SELECT 
                id AS Id,
                nombre AS Nombre,
                descripcion AS Descripcion,
                aplica_pieza_especifica AS AplicaPiezaEspecifica,
                estado AS Estado
            FROM tratamiento_catalogo 
            WHERE estado = 1
            ORDER BY nombre";

        return await conn.QueryAsync<TratamientoCatalogoDto>(sql);
    }

    public async Task<TratamientoCatalogoDto?> ObtenerTratamientoCatalogoAsync(int id)
    {
        using var conn = new SqlConnection(_cs);

        var sql = @"
            SELECT 
                id AS Id,
                nombre AS Nombre,
                descripcion AS Descripcion,
                aplica_pieza_especifica AS AplicaPiezaEspecifica,
                estado AS Estado
            FROM tratamiento_catalogo 
            WHERE id = @Id";

        return await conn.QueryFirstOrDefaultAsync<TratamientoCatalogoDto>(sql, new { Id = id });
    }

    // ============================================================
    // MÉTODO GENÉRICO PARA OBTENER TODOS LOS CATÁLOGOS DE UNA VEZ
    // ============================================================
    public async Task<CatalogosOdontologicosDto> ObtenerTodosCatalogosAsync()
    {
        using var conn = new SqlConnection(_cs);

        var sql = @"
            SELECT id AS Id, nombre AS Nombre, estado AS Estado FROM vitalidad_dental WHERE estado = 1;
            SELECT id AS Id, nombre AS Nombre, estado AS Estado FROM nivel_caries WHERE estado = 1;
            SELECT id AS Id, nombre AS Nombre, estado AS Estado FROM superficie_dental WHERE estado = 1;
            SELECT id AS Id, nombre AS Nombre, estado AS Estado FROM tipo_infeccion WHERE estado = 1;
            SELECT id AS Id, nombre AS Nombre, estado AS Estado FROM tipo_mordida WHERE estado = 1;
            SELECT id AS Id, nombre AS Nombre, estado AS Estado FROM tipo_radiografia WHERE estado = 1;
            SELECT 
                id AS Id,
                nombre AS Nombre,
                descripcion AS Descripcion,
                aplica_pieza_especifica AS AplicaPiezaEspecifica,
                estado AS Estado
            FROM tratamiento_catalogo 
            WHERE estado = 1;";

        using var multi = await conn.QueryMultipleAsync(sql);

        return new CatalogosOdontologicosDto
        {
            VitalidadDental = (await multi.ReadAsync<CatalogoSimpleDto>()).ToList(),
            NivelCaries = (await multi.ReadAsync<CatalogoSimpleDto>()).ToList(),
            SuperficieDental = (await multi.ReadAsync<CatalogoSimpleDto>()).ToList(),
            TipoInfeccion = (await multi.ReadAsync<CatalogoSimpleDto>()).ToList(),
            TipoMordida = (await multi.ReadAsync<CatalogoSimpleDto>()).ToList(),
            TipoRadiografia = (await multi.ReadAsync<CatalogoSimpleDto>()).ToList(),
            TratamientoCatalogo = (await multi.ReadAsync<TratamientoCatalogoDto>()).ToList()
        };
    }
}

// DTO auxiliar para devolver todos los catálogos juntos
public sealed class CatalogosOdontologicosDto
{
    public List<CatalogoSimpleDto> VitalidadDental { get; set; } = new();
    public List<CatalogoSimpleDto> NivelCaries { get; set; } = new();
    public List<CatalogoSimpleDto> SuperficieDental { get; set; } = new();
    public List<CatalogoSimpleDto> TipoInfeccion { get; set; } = new();
    public List<CatalogoSimpleDto> TipoMordida { get; set; } = new();
    public List<CatalogoSimpleDto> TipoRadiografia { get; set; } = new();
    public List<TratamientoCatalogoDto> TratamientoCatalogo { get; set; } = new();
}