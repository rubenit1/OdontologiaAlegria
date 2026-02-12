using DTOs.Historia_Odontologica;
using System.Data;
using Dapper;

public interface IHistoriaOdontologicaRepo
{
    Task<int> CreateAsync(HistoriaOdontologicaRequest r, string usuario);
    Task<int> UpdateAsync(int id, HistoriaOdontologicaRequest r, string usuario);
    Task<HistoriaOdontologicaDto?> GetByPacienteAsync(int pacienteId);
}

public class HistoriaOdontologicaRepo : IHistoriaOdontologicaRepo
{
    private readonly IDbConnection _db;
    public HistoriaOdontologicaRepo(IDbConnection db) { _db = db; }

    public async Task<int> CreateAsync(HistoriaOdontologicaRequest r, string usuario)
    {
        return await _db.ExecuteScalarAsync<int>(
            "sp_crud_historia_odontologica",
            new {
                opcion = 'C',
                paciente_id = r.pacienteId,
                experiencia_anterior = r.experienciaAnterior,
                motivo_emergencia = r.motivoEmergencia,
                motivo_consulta_general = r.motivoConsultaGeneral,
                motivo_implantes = r.motivoImplantes,
                motivo_rehabilitacion = r.motivoRehabilitacion,
                motivo_ortodoncia = r.motivoOrtodoncia,
                motivo_cirugia = r.motivoCirugia,
                motivo_estetica = r.motivoEstetica,
                motivo_operatoria = r.motivoOperatoria,
                motivo_endodoncia = r.motivoEndodoncia,
                motivo_periodoncia = r.motivoPeriodoncia,
                motivo_laser = r.motivoLaser,
                satisfecho_apariencia = r.satisfechoApariencia,
                satisfecho_apariencia_desc = r.satisfechoAparienciaDesc,
                presenta_dolor = r.presentaDolor,
                sensibilidad_frio_calor_dulce = r.sensibilidadFrioCalorDulce,
                sangrado_encias = r.sangradoEncias,
                mal_sabor_aliento = r.malSaborAliento,
                dientes_flojos_movilidad = r.dientesFlojosMovilidad,
                comida_atrapada = r.comidaAtrapada,
                aprieta_rechina_dientes = r.aprietaRechinaDientes,
                respira_nariz = r.respiraNariz,
                cepillado_diario = r.cepilladoDiario,
                usa_hilo_dental = r.usaHiloDental,
                observaciones = r.observaciones,
                usuario
            },
            commandType: CommandType.StoredProcedure
        );
    }

    public async Task<int> UpdateAsync(int id, HistoriaOdontologicaRequest r, string usuario)
    {
        return await _db.ExecuteAsync(
            "sp_crud_historia_odontologica",
            new {
                opcion = 'U',
                id,
                experiencia_anterior = r.experienciaAnterior,
                motivo_emergencia = r.motivoEmergencia,
                motivo_consulta_general = r.motivoConsultaGeneral,
                motivo_implantes = r.motivoImplantes,
                motivo_rehabilitacion = r.motivoRehabilitacion,
                motivo_ortodoncia = r.motivoOrtodoncia,
                motivo_cirugia = r.motivoCirugia,
                motivo_estetica = r.motivoEstetica,
                motivo_operatoria = r.motivoOperatoria,
                motivo_endodoncia = r.motivoEndodoncia,
                motivo_periodoncia = r.motivoPeriodoncia,
                motivo_laser = r.motivoLaser,
                satisfecho_apariencia = r.satisfechoApariencia,
                satisfecho_apariencia_desc = r.satisfechoAparienciaDesc,
                presenta_dolor = r.presentaDolor,
                sensibilidad_frio_calor_dulce = r.sensibilidadFrioCalorDulce,
                sangrado_encias = r.sangradoEncias,
                mal_sabor_aliento = r.malSaborAliento,
                dientes_flojos_movilidad = r.dientesFlojosMovilidad,
                comida_atrapada = r.comidaAtrapada,
                aprieta_rechina_dientes = r.aprietaRechinaDientes,
                respira_nariz = r.respiraNariz,
                cepillado_diario = r.cepilladoDiario,
                usa_hilo_dental = r.usaHiloDental,
                observaciones = r.observaciones,
                usuario
            },
            commandType: CommandType.StoredProcedure
        );
    }

    public async Task<HistoriaOdontologicaDto?> GetByPacienteAsync(int pacienteId)
    {
        return await _db.QueryFirstOrDefaultAsync<HistoriaOdontologicaDto>(
            "sp_crud_historia_odontologica",
            new { opcion = 'G', paciente_id = pacienteId },
            commandType: CommandType.StoredProcedure
        );
    }
}
