using System.Data;
using Dapper;
using Microsoft.Data.SqlClient;
using DTOs.Odontograma;

public sealed class OdontogramaRepo
{
    private readonly string _cs;
    private const string SP_GENERAR_REPORTE = "dbo.sp_generar_reporte_diagnostico";

    private sealed class ProcMsg
    {
        public string Mensaje { get; set; } = string.Empty;
        public int? Codigo { get; set; }
    }

    private static (bool ok, string mensaje, int? codigo) Map(ProcMsg? pm)
        => pm is null
            ? (true, "OK", null)
            : (!(pm.Codigo is >= 400), pm.Mensaje, pm.Codigo);

    public OdontogramaRepo(IConfiguration cfg)
        => _cs = cfg.GetConnectionString("DefaultConnection")
            ?? throw new InvalidOperationException("Connection string 'DefaultConnection' not found.");

    // GENERAR REPORTE DE DIAGNÓSTICO
    public async Task<IEnumerable<ReporteDiagnosticoDto>> GenerarReporteAsync(int exploracionId)
    {
        using var conn = new SqlConnection(_cs);

        var parameters = new { exploracion_id = exploracionId };

        return await conn.QueryAsync<ReporteDiagnosticoDto>(
            SP_GENERAR_REPORTE,
            parameters,
            commandType: CommandType.StoredProcedure);
    }

    // GUARDAR UNA PIEZA INDIVIDUAL (Ultra-Granular / Auto-save)
    public async Task<(bool ok, string mensaje, int? codigo)> GuardarPiezaGranularAsync(
        OdontogramaPiezaUpdateDto dto,
        int usuarioId)
    {
        using var conn = new SqlConnection(_cs);

        // 1. Preparar Hallazgos con Superficie
        var hallazgosTable = new DataTable();
        hallazgosTable.Columns.Add("hallazgo_id", typeof(int));
        hallazgosTable.Columns.Add("superficie_id", typeof(int));
        
        foreach (var det in dto.DiagnosticosDetalle)
        {
            hallazgosTable.Rows.Add(det.HallazgoId, (object)det.SuperficieId ?? DBNull.Value);
        }

        // 2. Preparar Tratamientos
        var tratamientosTable = new DataTable();
        tratamientosTable.Columns.Add("pieza_dental_id", typeof(int));
        tratamientosTable.Columns.Add("tratamiento_catalogo_id", typeof(int));
        tratamientosTable.Columns.Add("prioridad", typeof(int));
        tratamientosTable.Columns.Add("notas", typeof(string));
        foreach (var t in dto.TratamientosSugeridos)
            tratamientosTable.Rows.Add(dto.PiezaDentalId, t.TratamientoCatalogoId, t.Prioridad, t.Notas ?? (object)DBNull.Value);

        var parameters = new DynamicParameters();
        parameters.Add("@exploracion_id", dto.ExploracionId);
        parameters.Add("@pieza_dental_id", dto.PiezaDentalId);
        parameters.Add("@usuario_id", usuarioId);
        parameters.Add("@observaciones", dto.Observaciones ?? (object)DBNull.Value);
        parameters.Add("@hallazgos_data", hallazgosTable.AsTableValuedParameter("dbo.HallazgoTableType"));
        parameters.Add("@tratamientos_data", tratamientosTable.AsTableValuedParameter("dbo.TratamientoSugeridoTableType"));

        var pm = await conn.QueryFirstOrDefaultAsync<ProcMsg>(
            "dbo.sp_guardar_pieza_odontograma",
            parameters,
            commandType: CommandType.StoredProcedure);

        return Map(pm);
    }

    // OBTENER CATÁLOGO DE HALLAZGOS
    public async Task<IEnumerable<HallazgoCatalogoDto>> ObtenerHallazgosCatalogoAsync()
    {
        using var conn = new SqlConnection(_cs);
        return await conn.QueryAsync<HallazgoCatalogoDto>(
            "SELECT id, nombre, categoria FROM hallazgo_clinico_catalogo WHERE estado = 1 ORDER BY id");
    }

    // OBTENER CATÁLOGO DE SUPERFICIES
    public async Task<IEnumerable<SuperficieCatalogoDto>> ObtenerSuperficiesCatalogoAsync()
    {
        using var conn = new SqlConnection(_cs);
        return await conn.QueryAsync<SuperficieCatalogoDto>(
            "SELECT id, nombre FROM superficie_dental ORDER BY id");
    }
}
