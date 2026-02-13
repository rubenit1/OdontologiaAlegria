using DTOs.Antecedentes_Medicos;
using System.Data;
using Dapper;

public interface IAntecedenteMedicoRepo
{
    Task<int> CreateAsync(AntecedenteMedicoRequest r, string usuario);
    Task<int> UpdateAsync(int id, AntecedenteMedicoRequest r, string usuario);
    Task<int> DeleteAsync(int id, string usuario);
    Task<AntecedenteMedicoDto?> GetByPacienteAsync(int pacienteId);
    Task<AntecedenteMedicoDto?> GetByIdAsync(int id);
}

public class AntecedenteMedicoRepo : IAntecedenteMedicoRepo
{
    private readonly IDbConnection _db;
    public AntecedenteMedicoRepo(IDbConnection db) { _db = db; }

    // Clases para mapear la respuesta del SP
    private sealed class ProcMsg
    {
        public string Mensaje { get; set; } = string.Empty;
        public int? Codigo { get; set; }
    }

    private sealed class CrearFlexible
    {
        public string Mensaje { get; set; } = string.Empty;
        public int? Codigo { get; set; }
        public int? id { get; set; }
    }

    public async Task<int> CreateAsync(AntecedenteMedicoRequest r, string usuario)
    {
        var result = await _db.QueryFirstOrDefaultAsync<CrearFlexible>(
            "sp_crud_antecedente_medico",
            new
            {
                opcion = 'C',
                paciente_id = r.pacienteId,
                enf_sistemicas = r.enfSistemicas,
                enf_sistemicas_desc = r.enfSistemicasDesc,
                medicamentos_regular = r.medicamentosRegular,
                trat_bifosfonatos = r.tratamientoBifosfonatos,
                trat_bifosfonatos_desc = r.tratamientoBifosfonatosDesc,
                alergias = r.alergias,
                alergias_desc = r.alergiasDesc,
                embarazada = r.embarazada,
                embarazada_meses = r.embarazadaMeses,
                habitos_fuma = r.habitosFuma,
                habitos_alcohol = r.habitosAlcohol,
                habitos_unas = r.habitosUnas,
                habitos_rechina = r.habitosRechina,
                habitos_sustancias = r.habitosSustancias,
                habitos_otro_desc = r.habitosOtroDesc,
                dolor_cabeza = r.dolorCabeza,
                dolor_cabeza_region_frontal = r.dolorCabezaRegionFrontal,
                dolor_cabeza_region_temporal = r.dolorCabezaRegionTemporal,
                dolor_cabeza_region_occipital = r.dolorCabezaRegionOccipital,
                dolor_cabeza_frecuencia = r.dolorCabezaFrecuencia,
                dolor_oido = r.dolorOido,
                dolor_oido_desc = r.dolorOidoDesc,
                dolor_cuello = r.dolorCuello,
                dolor_cuello_desc = r.dolorCuelloDesc,
                usuario = usuario,
                diabetes = r.diabetes,
                diabetes_valor_preprandial = r.diabetesValorPreprandial,
                diabetes_valor_postprandial = r.diabetesValorPostprandial,
                diabetes_obs = r.diabetesObs,

                presion_arterial = r.presionArterial,
                presion_tipo = r.presionTipo,
                presion_rango_actual = r.presionRangoActual,
                presion_controlado = r.presionControlado,
                presion_control_descripcion = r.presionControlDescripcion,

                // nuevos campos
                cardiopatias = r.cardiopatias,
                problemas_hepaticos_renales = r.problemasHepaticosRenales,
                alteraciones_sanguineas = r.alteracionesSanguineas,
                alteraciones_hormonales = r.alteracionesHormonales,
                osteoporosis = r.osteoporosis,
                artitis_reumatismo = r.artitisReumatismo,
                gastritis_reflujo_desc = r.gastritisReflujoDesc,
                problemas_nerviosos_desc = r.problemasNerviososDesc,
                asma_problemas_respiratorios_desc = r.asmaProblemasRespiratoriosDesc,
                otros_padecimientos_desc = r.otrosPadecimientosDesc
            },
            commandType: CommandType.StoredProcedure
        );

        if (result?.Codigo >= 400)
        {
            throw new System.Exception(result.Mensaje);
        }

        return result?.id ?? 0;
    }

    public async Task<int> UpdateAsync(int id, AntecedenteMedicoRequest r, string usuario)
    {
        var result = await _db.QueryFirstOrDefaultAsync<ProcMsg>(
            "sp_crud_antecedente_medico",
            new
            {
                opcion = 'U',
                id,
                paciente_id = r.pacienteId,
                enf_sistemicas = r.enfSistemicas,
                enf_sistemicas_desc = r.enfSistemicasDesc,
                medicamentos_regular = r.medicamentosRegular,
                trat_bifosfonatos = r.tratamientoBifosfonatos,
                trat_bifosfonatos_desc = r.tratamientoBifosfonatosDesc,
                alergias = r.alergias,
                alergias_desc = r.alergiasDesc,
                embarazada = r.embarazada,
                embarazada_meses = r.embarazadaMeses,
                habitos_fuma = r.habitosFuma,
                habitos_alcohol = r.habitosAlcohol,
                habitos_unas = r.habitosUnas,
                habitos_rechina = r.habitosRechina,
                habitos_sustancias = r.habitosSustancias,
                habitos_otro_desc = r.habitosOtroDesc,
                dolor_cabeza = r.dolorCabeza,
                dolor_cabeza_region_frontal = r.dolorCabezaRegionFrontal,
                dolor_cabeza_region_temporal = r.dolorCabezaRegionTemporal,
                dolor_cabeza_region_occipital = r.dolorCabezaRegionOccipital,
                dolor_cabeza_frecuencia = r.dolorCabezaFrecuencia,
                dolor_oido = r.dolorOido,
                dolor_oido_desc = r.dolorOidoDesc,
                dolor_cuello = r.dolorCuello,
                dolor_cuello_desc = r.dolorCuelloDesc,
                usuario = usuario,
                diabetes = r.diabetes,
                diabetes_valor_preprandial = r.diabetesValorPreprandial,
                diabetes_valor_postprandial = r.diabetesValorPostprandial,
                diabetes_obs = r.diabetesObs,

                presion_arterial = r.presionArterial,
                presion_tipo = r.presionTipo,
                presion_rango_actual = r.presionRangoActual,
                presion_controlado = r.presionControlado,
                presion_control_descripcion = r.presionControlDescripcion,

                // nuevos campos
                cardiopatias = r.cardiopatias,
                problemas_hepaticos_renales = r.problemasHepaticosRenales,
                alteraciones_sanguineas = r.alteracionesSanguineas,
                alteraciones_hormonales = r.alteracionesHormonales,
                osteoporosis = r.osteoporosis,
                artitis_reumatismo = r.artitisReumatismo,
                gastritis_reflujo_desc = r.gastritisReflujoDesc,
                problemas_nerviosos_desc = r.problemasNerviososDesc,
                asma_problemas_respiratorios_desc = r.asmaProblemasRespiratoriosDesc,
                otros_padecimientos_desc = r.otrosPadecimientosDesc
            },
            commandType: CommandType.StoredProcedure
        );

        if (result?.Codigo >= 400)
        {
            throw new System.Exception(result.Mensaje);
        }

        return result?.Codigo ?? 0;
    }

    public Task<int> DeleteAsync(int id, string usuario) =>
        _db.ExecuteAsync(
            "sp_crud_antecedente_medico",
            new { opcion = 'D', id, usuario },
            commandType: CommandType.StoredProcedure
        );

    public Task<AntecedenteMedicoDto?> GetByPacienteAsync(int pacienteId) =>
        _db.QueryFirstOrDefaultAsync<AntecedenteMedicoDto>(
            "sp_crud_antecedente_medico",
            new { opcion = 'G', paciente_id = pacienteId },
            commandType: CommandType.StoredProcedure
        );

    public Task<AntecedenteMedicoDto?> GetByIdAsync(int id) =>
        _db.QueryFirstOrDefaultAsync<AntecedenteMedicoDto>(
            "sp_crud_antecedente_medico",
            new { opcion = 'I', id },
            commandType: CommandType.StoredProcedure
        );
}