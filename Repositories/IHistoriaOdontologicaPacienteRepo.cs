using System.Data;
using Dapper;
using DTOs.HistoriaOdontologica;

public interface IHistoriaOdontologicaPacienteRepo
{
    Task<HistoriaOdontologicaPacienteDto?> GetByPacienteAsync(int pacienteId);
    Task<int> CreateAsync(HistoriaOdontologicaPacienteRequest model);
    Task<int> UpdateAsync(int pacienteId, HistoriaOdontologicaPacienteRequest model);
}

public sealed class HistoriaOdontologicaPacienteRepo : IHistoriaOdontologicaPacienteRepo
{
    private readonly IDbConnection _db;

    public HistoriaOdontologicaPacienteRepo(IDbConnection db)
    {
        _db = db;
    }

    public Task<HistoriaOdontologicaPacienteDto?> GetByPacienteAsync(int pacienteId)
    {
        const string sql = @"
SELECT TOP 1
    Id                             AS id,
    paciente_id                    AS pacienteId,
    FechaVisitaOdontologo          AS fechaVisitaOdontologo,
    ExperienciaOdontologicaAnt     AS experienciaOdontologicaAnt,
    SatisfechoCondientes           AS satisfechoCondientes,
    SatisfechoCondientesDesc       AS satisfechoCondientesDesc,
    Dolor_Molestia                 AS dolorMolestia,
    Sensibilidad_dental            AS sensibilidadDental,
    SangranEncias                  AS sangranEncias,
    Mal_Aliento                    AS malAliento,
    Cirugia_oral                   AS cirugiaOral,
    Diente_flojo                   AS dienteFlojo,
    Diente_flojo_desc              AS dienteFlojoDesc,
    Comida_en_dientes              AS comidaEnDientes,
    Rechinan_Dientes               AS rechinanDientes,
    Respira_por_boca               AS respiraPorBoca,
    Frecuencia_lavado_dientes      AS frecuenciaLavadoDientes,
    Observaciones                  AS observaciones,
    Motivo_Consulta                AS motivoConsulta
FROM DBOdontologia.dbo.HistoriaOdontologica_paciente
WHERE paciente_id = @pacienteId
ORDER BY Id DESC;";

        return _db.QueryFirstOrDefaultAsync<HistoriaOdontologicaPacienteDto>(
            sql,
            new { pacienteId });
    }

    public async Task<int> CreateAsync(HistoriaOdontologicaPacienteRequest model)
    {
        const string sql = @"
INSERT INTO DBOdontologia.dbo.HistoriaOdontologica_paciente (
    paciente_id,
    FechaVisitaOdontologo,
    ExperienciaOdontologicaAnt,
    SatisfechoCondientes,
    SatisfechoCondientesDesc,
    Dolor_Molestia,
    Sensibilidad_dental,
    SangranEncias,
    Mal_Aliento,
    Cirugia_oral,
    Diente_flojo,
    Diente_flojo_desc,
    Comida_en_dientes,
    Rechinan_Dientes,
    Respira_por_boca,
    Frecuencia_lavado_dientes,
    Observaciones,
    Motivo_Consulta
)
VALUES (
    @pacienteId,
    @fechaVisitaOdontologo,
    @experienciaOdontologicaAnt,
    @satisfechoCondientes,
    @satisfechoCondientesDesc,
    @dolorMolestia,
    @sensibilidadDental,
    @sangranEncias,
    @malAliento,
    @cirugiaOral,
    @dienteFlojo,
    @dienteFlojoDesc,
    @comidaEnDientes,
    @rechaninDientes,       -- OJO: corregimos el nombre abajo (typo) → ver parámetros
    @respiraPorBoca,
    @frecuenciaLavadoDientes,
    @observaciones,
    @motivoConsulta
);
SELECT CAST(SCOPE_IDENTITY() AS INT);";

        // OJO: aquí cuido que los nombres de parámetros coincidan con los del SQL
        var param = new
        {
            model.pacienteId,
            model.fechaVisitaOdontologo,
            model.experienciaOdontologicaAnt,
            model.satisfechoCondientes,
            model.satisfechoCondientesDesc,
            model.dolorMolestia,
            model.sensibilidadDental,
            model.sangranEncias,
            model.malAliento,
            model.cirugiaOral,
            model.dienteFlojo,
            model.dienteFlojoDesc,
            model.comidaEnDientes,
            rechaninDientes = model.rechinanDientes, // aquí corrijo el nombre respecto al SQL
            model.respiraPorBoca,
            model.frecuenciaLavadoDientes,
            model.observaciones,
            model.motivoConsulta
        };

        var id = await _db.ExecuteScalarAsync<int>(sql, param);
        return id;
    }

    public Task<int> UpdateAsync(int pacienteId, HistoriaOdontologicaPacienteRequest model)
    {
        const string sql = @"
UPDATE DBOdontologia.dbo.HistoriaOdontologica_paciente
SET
    FechaVisitaOdontologo      = @fechaVisitaOdontologo,
    ExperienciaOdontologicaAnt = @experienciaOdontologicaAnt,
    SatisfechoCondientes       = @satisfechoCondientes,
    SatisfechoCondientesDesc   = @satisfechoCondientesDesc,
    Dolor_Molestia             = @dolorMolestia,
    Sensibilidad_dental        = @sensibilidadDental,
    SangranEncias              = @sangranEncias,
    Mal_Aliento                = @malAliento,
    Cirugia_oral               = @cirugiaOral,
    Diente_flojo               = @dienteFlojo,
    Diente_flojo_desc          = @dienteFlojoDesc,
    Comida_en_dientes          = @comidaEnDientes,
    Rechinan_Dientes           = @rechaninDientes,
    Respira_por_boca           = @respiraPorBoca,
    Frecuencia_lavado_dientes  = @frecuenciaLavadoDientes,
    Observaciones              = @observaciones,
    Motivo_Consulta            = @motivoConsulta
WHERE paciente_id = @pacienteId;";

        var param = new
        {
            pacienteId,
            model.fechaVisitaOdontologo,
            model.experienciaOdontologicaAnt,
            model.satisfechoCondientes,
            model.satisfechoCondientesDesc,
            model.dolorMolestia,
            model.sensibilidadDental,
            model.sangranEncias,
            model.malAliento,
            model.cirugiaOral,
            model.dienteFlojo,
            model.dienteFlojoDesc,
            model.comidaEnDientes,
            rechaninDientes = model.rechinanDientes,
            model.respiraPorBoca,
            model.frecuenciaLavadoDientes,
            model.observaciones,
            model.motivoConsulta
        };

        return _db.ExecuteAsync(sql, param);
    }
}