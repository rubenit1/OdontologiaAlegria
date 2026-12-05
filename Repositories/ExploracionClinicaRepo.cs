using System.Data;
using Dapper;
using Microsoft.Data.SqlClient;
using DTOs.ExploracionClinica;
using System.Collections.Generic; // Asegúrate de tener este using para List<T>
using System.Linq; // Asegúrate de tener este using para .ToList()

public sealed class ExploracionClinicaRepo
{
    private readonly string _cs;
    private const string SP_CRUD = "dbo.sp_crear_exploracion_clinica";
    private const string SP_ACTUALIZAR = "dbo.sp_actualizar_exploracion_clinica";
    private const string SP_DESACTIVAR = "dbo.sp_desactivar_exploracion_clinica";
    private const string SP_OBTENER_COMPLETA = "dbo.sp_obtener_exploracion_completa";
    private const string SP_OBTENER_POR_ID = "dbo.sp_obtener_exploracion_por_id";

    // Clases para mapear respuestas del SP
    private sealed class ProcMsg
    {
        public string Mensaje { get; set; } = string.Empty;
        public int? Codigo { get; set; }
    }

    private sealed class CrearFlexible
    {
        public string Mensaje { get; set; } = string.Empty;
        public int? Codigo { get; set; }
        public int? ExploracionId { get; set; }
    }

    private static (bool ok, string mensaje, int? codigo) Map(ProcMsg? pm)
        => pm is null
            ? (true, "OK", null)
            : (!(pm.Codigo is >= 400), pm.Mensaje, pm.Codigo);

    public ExploracionClinicaRepo(IConfiguration cfg)
        => _cs = cfg.GetConnectionString("DefaultConnection")
            ?? throw new InvalidOperationException("Connection string 'DefaultConnection' not found.");

    // CREATE
    // (Este método ya está CORREGIDO y se ve bien)
    public async Task<(bool ok, string mensaje, int? id)> CrearAsync(ExploracionClinicaCreateDto dto)
    {
        using var conn = new SqlConnection(_cs);

        var parameters = new DynamicParameters();

        // Parámetros de ENTRADA
        parameters.Add("@cita_id", dto.CitaId);
        //parameters.Add("@paciente_id", dto.PacienteId);
        parameters.Add("@palpacion_temporales_maseteros", dto.PalpacionTemporalesMaseteros);
        parameters.Add("@dolor_cabeza", dto.DolorCabeza);
        parameters.Add("@dolor_cabeza_obs", dto.DolorCabezaObs);
        parameters.Add("@palpacion_atm", dto.PalpacionAtm);
        parameters.Add("@dolor_oidos", dto.DolorOidos);
        parameters.Add("@dolor_oidos_obs", dto.DolorOidosObs);
        parameters.Add("@palpacion_cervicales", dto.PalpacionCervicales);
        parameters.Add("@dolor_cuello", dto.DolorCuello);
        parameters.Add("@dolor_cuello_obs", dto.DolorCuelloObs);
        parameters.Add("@notas_extraoral", dto.NotasExtraoral);
        parameters.Add("@guia_canina_derecha", dto.GuiaCaninaDerecha);
        parameters.Add("@guia_canina_izquierda", dto.GuiaCaninaIzquierda);
        parameters.Add("@guia_anterior", dto.GuiaAnterior);
        parameters.Add("@tipo_mordida_id", dto.TipoMordidaId);
        parameters.Add("@tejidos_blandos_hallazgo", dto.TejidosBlandosHallazgo);
        parameters.Add("@tejidos_blandos_obs", dto.TejidosBlandosObs);
        parameters.Add("@encias_hallazgo", dto.EnciasHallazgo);
        parameters.Add("@encias_obs", dto.EnciasObs);
        parameters.Add("@lengua_hallazgo", dto.LenguaHallazgo);
        parameters.Add("@lengua_obs", dto.LenguaObs);
        parameters.Add("@paladar_hallazgo", dto.PaladarHallazgo);
        parameters.Add("@paladar_obs", dto.PaladarObs);
        parameters.Add("@piso_boca_hallazgo", dto.PisoBocaHallazgo);
        parameters.Add("@piso_boca_obs", dto.PisoBocaObs);
        parameters.Add("@requiere_escaneo", dto.RequiereEscaneo);
        parameters.Add("@requiere_rehabilitacion", dto.RequiereRehabilitacion);
        parameters.Add("@requiere_ortodoncia", dto.RequiereOrtodoncia);
        parameters.Add("@requiere_ateneo", dto.RequiereAteneo);
        parameters.Add("@requiere_radiografias_complementarias", dto.RequiereRadiografiasComplementarias);
        parameters.Add("@requiere_odontologia_general", dto.RequiereOdontologiaGeneral);
        parameters.Add("@estudios_complementarios", dto.EstudiosComplementarios);
        parameters.Add("@notas_plan", dto.NotasPlan);
        AgregarParametrosP19(parameters, dto.MordidaIds, dto.MordidaNotas, dto.Estudios,
            dto.RequiereRmr, dto.RequiereCirugiaMaxilofacial, dto.RequiereArmonizacionOrofacial, dto.EspecialidadesNotas);
        parameters.Add("@creado_por_usuario_id", dto.CreadoPorUsuarioId);

        // Parámetro de SALIDA
        parameters.Add("@exploracion_id",
                       dbType: DbType.Int32,
                       direction: ParameterDirection.Output);

        var result = await conn.QueryFirstOrDefaultAsync<CrearFlexible>(
            SP_CRUD,
            parameters,
            commandType: CommandType.StoredProcedure);

        int? nuevoId = parameters.Get<int?>("@exploracion_id");

        if (result is null)
        {
            if (nuevoId is null)
            {
                return (false, "Error desconocido: El SP no devolvió un ID de exploración.", 500);
            }
            return (true, "OK", nuevoId);
        }

        if (result.Codigo is >= 400)
        {
            return (false, result.Mensaje, result.Codigo);
        }

        return (true, result.Mensaje, nuevoId ?? result.ExploracionId);
    }

    // READ - Obtener por ID simple
    // (Ahora usa SP específico que devuelve un solo result set)
    public async Task<ExploracionClinicaDto?> ObtenerAsync(int exploracionId)
    {
        using var conn = new SqlConnection(_cs);
        var parameters = new { exploracion_id = exploracionId };
        return await conn.QueryFirstOrDefaultAsync<ExploracionClinicaDto>(
            SP_OBTENER_POR_ID,
            parameters,
            commandType: CommandType.StoredProcedure);
    }

    // READ - Listar exploraciones por paciente
    // Devuelve todas las exploraciones clínicas de un paciente específico
    public async Task<IEnumerable<ExploracionClinicaDto>> ListarPorPacienteAsync(int pacienteId)
    {
        using var conn = new SqlConnection(_cs);
        var parameters = new { paciente_id = pacienteId };
        return await conn.QueryAsync<ExploracionClinicaDto>(
            "dbo.sp_listar_exploraciones_por_paciente",
            parameters,
            commandType: CommandType.StoredProcedure);
    }

    // READ - Obtener exploración por cita ID
    // Devuelve la exploración asociada a una cita específica (si existe)
    // Útil para prevenir duplicados antes de crear una nueva exploración
    public async Task<ExploracionClinicaDto?> ObtenerPorCitaAsync(int citaId)
    {
        using var conn = new SqlConnection(_cs);
        var parameters = new { cita_id = citaId };
        return await conn.QueryFirstOrDefaultAsync<ExploracionClinicaDto>(
            "dbo.sp_obtener_exploracion_por_cita",
            parameters,
            commandType: CommandType.StoredProcedure);
    }

    // READ - Obtener exploración completa con odontograma y radiografías
    // (Este método está perfecto, QueryMultiple es la forma correcta)
    public async Task<ExploracionCompletaResult?> ObtenerCompletaAsync(int exploracionId)
    {
        using var conn = new SqlConnection(_cs);

        var parameters = new { exploracion_id = exploracionId };

        using var multi = await conn.QueryMultipleAsync(
            SP_OBTENER_COMPLETA,
            parameters,
            commandType: CommandType.StoredProcedure);

        var exploracion = await multi.ReadFirstOrDefaultAsync<ExploracionClinicaDto>();
        if (exploracion is null) return null;

        var odontograma = (await multi.ReadAsync<DTOs.Odontograma.OdontogramaDto>()).ToList();
        var hallazgos = (await multi.ReadAsync<OdontogramaHallazgoResult>()).ToList();
        var tratamientos = (await multi.ReadAsync<OdontogramaTratamientoResult>()).ToList();
        var radiografias = (await multi.ReadAsync<DTOs.Radiografia.RadiografiaDto>()).ToList();

        // P19: marcas de mordida y estudios (resultados 6 y 7)
        exploracion.MordidaIds = (await multi.ReadAsync<int>()).ToList();
        exploracion.Estudios = (await multi.ReadAsync<ExploracionEstudioDto>()).ToList();

        return new ExploracionCompletaResult
        {
            Exploracion = exploracion,
            Odontograma = odontograma,
            Hallazgos = hallazgos,
            Tratamientos = tratamientos,
            Radiografias = radiografias
        };
    }

    // ============================================================
    // UPDATE (CORREGIDO)
    // ============================================================
    public async Task<(bool ok, string mensaje, int? codigo)> ActualizarAsync(int id, ExploracionClinicaUpdateDto dto)
    {
        using var conn = new SqlConnection(_cs);

        // Se usa DynamicParameters para enviar TODOS los parámetros que el SP espera
        var parameters = new DynamicParameters();

        // Parámetros de ENTRADA
        parameters.Add("@exploracion_id", id);
        parameters.Add("@palpacion_temporales_maseteros", dto.PalpacionTemporalesMaseteros);
        parameters.Add("@dolor_cabeza", dto.DolorCabeza);
        parameters.Add("@dolor_cabeza_obs", dto.DolorCabezaObs);
        parameters.Add("@palpacion_atm", dto.PalpacionAtm);
        parameters.Add("@dolor_oidos", dto.DolorOidos);
        parameters.Add("@dolor_oidos_obs", dto.DolorOidosObs);
        parameters.Add("@palpacion_cervicales", dto.PalpacionCervicales);
        parameters.Add("@dolor_cuello", dto.DolorCuello);
        parameters.Add("@dolor_cuello_obs", dto.DolorCuelloObs);
        parameters.Add("@notas_extraoral", dto.NotasExtraoral);
        parameters.Add("@guia_canina_derecha", dto.GuiaCaninaDerecha);
        parameters.Add("@guia_canina_izquierda", dto.GuiaCaninaIzquierda);
        parameters.Add("@guia_anterior", dto.GuiaAnterior);
        parameters.Add("@tipo_mordida_id", dto.TipoMordidaId);
        parameters.Add("@tejidos_blandos_hallazgo", dto.TejidosBlandosHallazgo);
        parameters.Add("@tejidos_blandos_obs", dto.TejidosBlandosObs);
        parameters.Add("@encias_hallazgo", dto.EnciasHallazgo);
        parameters.Add("@encias_obs", dto.EnciasObs);
        parameters.Add("@lengua_hallazgo", dto.LenguaHallazgo);
        parameters.Add("@lengua_obs", dto.LenguaObs);
        parameters.Add("@paladar_hallazgo", dto.PaladarHallazgo);
        parameters.Add("@paladar_obs", dto.PaladarObs);
        parameters.Add("@piso_boca_hallazgo", dto.PisoBocaHallazgo);
        parameters.Add("@piso_boca_obs", dto.PisoBocaObs);
        parameters.Add("@requiere_escaneo", dto.RequiereEscaneo);
        parameters.Add("@requiere_rehabilitacion", dto.RequiereRehabilitacion);
        parameters.Add("@requiere_ortodoncia", dto.RequiereOrtodoncia);
        parameters.Add("@requiere_ateneo", dto.RequiereAteneo);
        parameters.Add("@requiere_radiografias_complementarias", dto.RequiereRadiografiasComplementarias);
        parameters.Add("@requiere_odontologia_general", dto.RequiereOdontologiaGeneral);
        parameters.Add("@estudios_complementarios", dto.EstudiosComplementarios);
        parameters.Add("@notas_plan", dto.NotasPlan);
        AgregarParametrosP19(parameters, dto.MordidaIds, dto.MordidaNotas, dto.Estudios,
            dto.RequiereRmr, dto.RequiereCirugiaMaxilofacial, dto.RequiereArmonizacionOrofacial, dto.EspecialidadesNotas);

        // Parámetro de Auditoría (El que faltaba)
        parameters.Add("@usuario_modificacion_id", dto.ModificadoPorUsuarioId);

        var pm = await conn.QueryFirstOrDefaultAsync<ProcMsg>(
            SP_ACTUALIZAR,
            parameters, // Se usa el objeto DynamicParameters
            commandType: CommandType.StoredProcedure);

        return Map(pm);
    }

    // ============================================================
    // DELETE (Soft delete) (CORREGIDO)
    // ============================================================
    // El método 'DesactivarAsync' debe recibir el ID del usuario que modifica
    public async Task<(bool ok, string mensaje, int? codigo)> DesactivarAsync(int id, int usuarioModificacionId)
    {
        using var conn = new SqlConnection(_cs);

        // Se usan DynamicParameters para enviar AMBOS parámetros que el SP espera
        var parameters = new DynamicParameters();
        parameters.Add("@exploracion_id", id);
        parameters.Add("@usuario_modificacion_id", usuarioModificacionId);

        var pm = await conn.QueryFirstOrDefaultAsync<ProcMsg>(
            SP_DESACTIVAR,
            parameters, // Se usa el objeto DynamicParameters
            commandType: CommandType.StoredProcedure);

        return Map(pm);
    }

    // ============================================================
    // P19 (V10): mordida no excluyente, estudios y especialidades
    // Lista null = no se envió: el SP no toca esas marcas.
    // ============================================================
    private static void AgregarParametrosP19(
        DynamicParameters parameters,
        List<int>? mordidaIds,
        string? mordidaNotas,
        List<ExploracionEstudioDto>? estudios,
        bool? requiereRmr,
        bool? requiereCirugiaMaxilofacial,
        bool? requiereArmonizacionOrofacial,
        string? especialidadesNotas)
    {
        parameters.Add("@mordida_notas", mordidaNotas);
        parameters.Add("@requiere_rmr", requiereRmr);
        parameters.Add("@requiere_cirugia_maxilofacial", requiereCirugiaMaxilofacial);
        parameters.Add("@requiere_armonizacion_orofacial", requiereArmonizacionOrofacial);
        parameters.Add("@especialidades_notas", especialidadesNotas);

        var mordidasTable = new DataTable();
        mordidasTable.Columns.Add("TipoMordidaId", typeof(int));
        foreach (var id in (mordidaIds ?? new List<int>()).Distinct())
            mordidasTable.Rows.Add(id);
        parameters.Add("@mordidas", mordidasTable.AsTableValuedParameter("dbo.ExploracionMordidaTableType"));
        parameters.Add("@mordidas_enviadas", mordidaIds is not null);

        var estudiosTable = new DataTable();
        estudiosTable.Columns.Add("EstudioComplementarioId", typeof(int));
        estudiosTable.Columns.Add("EnClinica", typeof(bool));
        estudiosTable.Columns.Add("Cantidad", typeof(int));
        foreach (var e in (estudios ?? new List<ExploracionEstudioDto>())
                     .GroupBy(x => x.EstudioComplementarioId).Select(g => g.Last()))
            estudiosTable.Rows.Add(e.EstudioComplementarioId, (object?)e.EnClinica ?? DBNull.Value, e.Cantidad);
        parameters.Add("@estudios", estudiosTable.AsTableValuedParameter("dbo.ExploracionEstudioTableType"));
        parameters.Add("@estudios_enviados", estudios is not null);
    }

    // INITIALIZE FROM CITA (Snapshot del historial)
    public async Task<(string tipo, int id)> InicializarDesdeCitaAsync(int citaId, int usuarioId)
    {
        using var conn = new SqlConnection(_cs);
        var parameters = new { cita_id = citaId, usuario_id = usuarioId };
        
        var res = await conn.QueryFirstOrDefaultAsync<InitResult>(
            "dbo.sp_inicializar_exploracion_desde_cita",
            parameters,
            commandType: CommandType.StoredProcedure);

        return (res?.Tipo ?? "ERROR", res?.ExploracionId ?? 0);
    }

    // Clases auxiliares para mapear resultados de QueryMultiple
    public sealed class InitResult
    {
        public string Tipo { get; set; } = string.Empty;
        public int ExploracionId { get; set; }
    }

    // (Estas clases están bien definidas y son una buena práctica)
    public sealed class ExploracionCompletaResult
    {
        public ExploracionClinicaDto Exploracion { get; set; } = null!;
        public List<DTOs.Odontograma.OdontogramaDto> Odontograma { get; set; } = new();
        public List<OdontogramaHallazgoResult> Hallazgos { get; set; } = new();
        public List<OdontogramaTratamientoResult> Tratamientos { get; set; } = new();
        public List<DTOs.Radiografia.RadiografiaDto> Radiografias { get; set; } = new();
    }

    public sealed class OdontogramaHallazgoResult
    {
        public int HallazgoRelacionId { get; set; }
        public int OdontogramaId { get; set; }
        public int PiezaDentalId { get; set; }
        public int HallazgoId { get; set; }
        public string HallazgoNombre { get; set; } = string.Empty;
        public string? Categoria { get; set; }
        public int? SuperficieId { get; set; }
        public string? SuperficieNombre { get; set; }
    }

    public sealed class OdontogramaTratamientoResult
    {
        public int TratamientoSugeridoId { get; set; }
        public int OdontogramaId { get; set; }
        public int PiezaDentalId { get; set; }
        public int TratamientoCatalogoId { get; set; }
        public string TratamientoNombre { get; set; } = string.Empty;
        public int Prioridad { get; set; }
        public string? Notas { get; set; }
    }
}