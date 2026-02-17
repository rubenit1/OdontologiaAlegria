using System.Data;
using Dapper;
using Microsoft.Data.SqlClient;
using DTOs.Odontograma;

public sealed class OdontogramaRepo
{
    private readonly string _cs;
    private const string SP_GUARDAR_COMPLETO = "dbo.sp_guardar_odontograma_completo";
    private const string SP_ACTUALIZAR_DIENTE = "dbo.sp_actualizar_diente_odontograma";
    private const string SP_GENERAR_REPORTE = "dbo.sp_generar_reporte_diagnostico";
    private const string SP_OBTENER_SUGERENCIAS = "dbo.sp_obtener_sugerencias_tratamiento";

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

    // GUARDAR ODONTOGRAMA COMPLETO (BULK con UDTTs)
    public async Task<(bool ok, string mensaje, int? codigo)> GuardarCompletoAsync(
        OdontogramaCompletoCreateDto dto,
        int usuarioId) // NUEVO PARÁMETRO
    {
        using var conn = new SqlConnection(_cs);

        // Preparar DataTables para los UDTTs
        var odontogramaTable = new DataTable();
        odontogramaTable.Columns.Add("pieza_dental_id", typeof(int));
        odontogramaTable.Columns.Add("vitalidad_dental_id", typeof(int));
        odontogramaTable.Columns.Add("tiene_caries", typeof(bool));
        odontogramaTable.Columns.Add("nivel_caries_id", typeof(int));
        odontogramaTable.Columns.Add("es_resto_radicular", typeof(bool));
        odontogramaTable.Columns.Add("tiene_fractura", typeof(bool));
        odontogramaTable.Columns.Add("esta_ausente", typeof(bool));
        odontogramaTable.Columns.Add("esta_retenido", typeof(bool));
        odontogramaTable.Columns.Add("nivel_dolor", typeof(int));
        odontogramaTable.Columns.Add("nivel_movilidad", typeof(int));
        odontogramaTable.Columns.Add("observaciones", typeof(string));
        // Nuevos campos
        odontogramaTable.Columns.Add("tiene_dolor_presion", typeof(bool));
        odontogramaTable.Columns.Add("tiene_sensibilidad_temperatura", typeof(bool));
        odontogramaTable.Columns.Add("es_avulsion", typeof(bool));
        odontogramaTable.Columns.Add("tiene_cambio_color", typeof(bool));
        odontogramaTable.Columns.Add("tiene_desgaste", typeof(bool));
        odontogramaTable.Columns.Add("tiene_restauracion_deficiente", typeof(bool));
        odontogramaTable.Columns.Add("tiene_restauracion_funcional", typeof(bool));
        odontogramaTable.Columns.Add("endodoncia_funcional", typeof(bool));
        odontogramaTable.Columns.Add("endodoncia_infuncional", typeof(bool));
        odontogramaTable.Columns.Add("tiene_implante", typeof(bool));
        odontogramaTable.Columns.Add("esta_impactado", typeof(bool));
        odontogramaTable.Columns.Add("es_supernumerario", typeof(bool));
        odontogramaTable.Columns.Add("tiene_desmineralizacion", typeof(bool));
        odontogramaTable.Columns.Add("tiene_quiste", typeof(bool));

        foreach (var diente in dto.Dientes)
        {
            odontogramaTable.Rows.Add(
                diente.PiezaDentalId,
                diente.VitalidadDentalId ?? (object)DBNull.Value,
                diente.TieneCaries,
                diente.NivelCariesId ?? (object)DBNull.Value,
                diente.EsRestoRadicular,
                diente.TieneFractura,
                diente.EstaAusente,
                diente.EstaRetenido,
                diente.NivelDolor,
                diente.NivelMovilidad,
                diente.Observaciones ?? (object)DBNull.Value,
                // Nuevos campos
                diente.TieneDolorPresion,
                diente.TieneSensibilidadTemperatura,
                diente.EsAvulsion,
                diente.TieneCambioColor,
                diente.TieneDesgaste,
                diente.TieneRestauracionDeficiente,
                diente.TieneRestauracionFuncional,
                diente.EndodonciaFuncional,
                diente.EndodonciaInfuncional,
                diente.TieneImplante,
                diente.EstaImpactado,
                diente.EsSupernumerario,
                diente.TieneDesmineralizacion,
                diente.TieneQuiste
            );
        }

        // Preparar superficies
        var superficiesTable = new DataTable();
        superficiesTable.Columns.Add("pieza_dental_id", typeof(int));
        superficiesTable.Columns.Add("superficie_dental_id", typeof(int));

        foreach (var diente in dto.Dientes)
        {
            foreach (var superficieId in diente.SuperficiesAfectadas)
            {
                superficiesTable.Rows.Add(diente.PiezaDentalId, superficieId);
            }
        }

        // Preparar infecciones
        var infeccionesTable = new DataTable();
        infeccionesTable.Columns.Add("pieza_dental_id", typeof(int));
        infeccionesTable.Columns.Add("tipo_infeccion_id", typeof(int));

        foreach (var diente in dto.Dientes)
        {
            foreach (var infeccionId in diente.Infecciones)
            {
                infeccionesTable.Rows.Add(diente.PiezaDentalId, infeccionId);
            }
        }

        // Preparar tratamientos
        var tratamientosTable = new DataTable();
        tratamientosTable.Columns.Add("pieza_dental_id", typeof(int));
        tratamientosTable.Columns.Add("tratamiento_catalogo_id", typeof(int));
        tratamientosTable.Columns.Add("prioridad", typeof(int));
        tratamientosTable.Columns.Add("notas", typeof(string));

        foreach (var diente in dto.Dientes)
        {
            foreach (var tratamiento in diente.TratamientosSugeridos)
            {
                tratamientosTable.Rows.Add(
                    diente.PiezaDentalId,
                    tratamiento.TratamientoCatalogoId,
                    tratamiento.Prioridad,
                    tratamiento.Notas ?? (object)DBNull.Value
                );
            }
        }

        var parameters = new DynamicParameters();
        parameters.Add("@exploracion_id", dto.ExploracionId);
        parameters.Add("@usuario_id", usuarioId); // ✅ CAMBIO: usa el parámetro recibido
        parameters.Add("@odontograma_data", odontogramaTable.AsTableValuedParameter("dbo.OdontogramaTableType"));
        parameters.Add("@superficies_data", superficiesTable.AsTableValuedParameter("dbo.SuperficieAfectadaTableType"));
        parameters.Add("@infecciones_data", infeccionesTable.AsTableValuedParameter("dbo.InfeccionTableType"));
        parameters.Add("@tratamientos_data", tratamientosTable.AsTableValuedParameter("dbo.TratamientoSugeridoTableType"));

        var pm = await conn.QueryFirstOrDefaultAsync<ProcMsg>(
            SP_GUARDAR_COMPLETO,
            parameters,
            commandType: CommandType.StoredProcedure);

        return Map(pm);
    }

    // ACTUALIZAR UN DIENTE
    public async Task<(bool ok, string mensaje, int? codigo)> ActualizarDienteAsync(
        int odontogramaId,
        OdontogramaUpdateDto dto,
        int usuarioId) //  NUEVO PARÁMETRO
    {
        using var conn = new SqlConnection(_cs);

        var parameters = new
        {
            odontograma_id = odontogramaId,
            usuario_modificacion_id = usuarioId, // ✅ AGREGADO
            vitalidad_dental_id = dto.VitalidadDentalId,
            tiene_caries = dto.TieneCaries,
            nivel_caries_id = dto.NivelCariesId,
            es_resto_radicular = dto.EsRestoRadicular,
            tiene_fractura = dto.TieneFractura,
            esta_ausente = dto.EstaAusente,
            esta_retenido = dto.EstaRetenido,
            nivel_dolor = dto.NivelDolor,
            nivel_movilidad = dto.NivelMovilidad,
            observaciones = dto.Observaciones,
            // Nuevos campos
            tiene_dolor_presion = dto.TieneDolorPresion,
            tiene_sensibilidad_temperatura = dto.TieneSensibilidadTemperatura,
            es_avulsion = dto.EsAvulsion,
            tiene_cambio_color = dto.TieneCambioColor,
            tiene_desgaste = dto.TieneDesgaste,
            tiene_restauracion_deficiente = dto.TieneRestauracionDeficiente,
            tiene_restauracion_funcional = dto.TieneRestauracionFuncional,
            endodoncia_funcional = dto.EndodonciaFuncional,
            endodoncia_infuncional = dto.EndodonciaInfuncional,
            tiene_implante = dto.TieneImplante,
            esta_impactado = dto.EstaImpactado,
            es_supernumerario = dto.EsSupernumerario,
            tiene_desmineralizacion = dto.TieneDesmineralizacion,
            tiene_quiste = dto.TieneQuiste
        };

        var pm = await conn.QueryFirstOrDefaultAsync<ProcMsg>(
            SP_ACTUALIZAR_DIENTE,
            parameters,
            commandType: CommandType.StoredProcedure);

        return Map(pm);
    }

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

    // OBTENER SUGERENCIAS AUTOMÁTICAS
    public async Task<IEnumerable<DTOs.CatalogoOdontologico.SugerenciaTratamientoDto>> ObtenerSugerenciasAsync(
        DTOs.CatalogoOdontologico.ObtenerSugerenciasRequestDto request)
    {
        using var conn = new SqlConnection(_cs);

        var parameters = new
        {
            vitalidad_dental_id = request.VitalidadDentalId,
            nivel_caries_id = request.NivelCariesId,
            es_resto_radicular = request.EsRestoRadicular,
            tiene_fractura = request.TieneFractura,
            esta_ausente = request.EstaAusente,
            esta_retenido = request.EstaRetenido,
            tiene_infeccion_periapical = request.TieneInfeccionPeriapical,
            tiene_infeccion_periodontal = request.TieneInfeccionPeriodontal
        };

        return await conn.QueryAsync<DTOs.CatalogoOdontologico.SugerenciaTratamientoDto>(
            SP_OBTENER_SUGERENCIAS,
            parameters,
            commandType: CommandType.StoredProcedure);
    }

    // GUARDAR UNA PIEZA INDIVIDUAL (Granular / Auto-save)
    public async Task<(bool ok, string mensaje, int? codigo)> GuardarPiezaGranularAsync(
        OdontogramaPiezaUpdateDto dto,
        int usuarioId)
    {
        using var conn = new SqlConnection(_cs);

        // 1. Preparar Hallazgos
        var hallazgosTable = new DataTable();
        hallazgosTable.Columns.Add("hallazgo_id", typeof(int));
        foreach (var id in dto.HallazgosIds)
            hallazgosTable.Rows.Add(id);

        // 2. Preparar Superficies
        var superficiesTable = new DataTable();
        superficiesTable.Columns.Add("pieza_dental_id", typeof(int));
        superficiesTable.Columns.Add("superficie_dental_id", typeof(int));
        foreach (var id in dto.SuperficiesAfectadas)
            superficiesTable.Rows.Add(dto.PiezaDentalId, id);

        // 3. Preparar Tratamientos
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
        parameters.Add("@superficies_data", superficiesTable.AsTableValuedParameter("dbo.SuperficieAfectadaTableType"));
        parameters.Add("@tratamientos_data", tratamientosTable.AsTableValuedParameter("dbo.TratamientoSugeridoTableType"));

        var pm = await conn.QueryFirstOrDefaultAsync<ProcMsg>(
            "dbo.sp_guardar_pieza_odontograma",
            parameters,
            commandType: CommandType.StoredProcedure);

        return Map(pm);
    }
}