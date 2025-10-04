using System.Data;
using Dapper;
using Microsoft.Data.SqlClient;
using DTOs.PacienteAlergiaMed;
public sealed class PacienteAlergiaMedRepo
{
    private readonly string _cs;
    private const string SP = "dbo.sp_crud_paciente_alergia_medicamento";

    private sealed record ProcMsg(string Mensaje, int? Codigo);

    private static (bool ok, string mensaje, int? codigo) Map(ProcMsg? pm)
        => pm is null
            ? (true, "OK", null)
            : (!(pm.Codigo is >= 400), pm.Mensaje, pm.Codigo);

    public PacienteAlergiaMedRepo(IConfiguration cfg) => _cs = cfg.GetConnectionString("DefaultConnection")
        ?? throw new InvalidOperationException("Connection string 'DefaultConnection' not found.");

    public async Task<(bool ok, string mensaje, int? codigo)> CrearAsync(PacienteAlergiaMedCreateDto dto)
    {
        using var conn = new SqlConnection(_cs);

        var pm = await conn.QueryFirstOrDefaultAsync<ProcMsg>(
            SP,
            new
            {
                opcion = 'C',
                paciente_id = dto.PacienteId,
                medicamento_id = dto.MedicamentoId,
                reaccion_observada = dto.ReaccionObservada,
                estado = dto.Estado
            },
            commandType: CommandType.StoredProcedure);

        return Map(pm);
    }

    public async Task<IEnumerable<PacienteAlergiaMedDto>> ListarPorPacienteAsync(int pacienteId)
    {
        using var conn = new SqlConnection(_cs);
        return await conn.QueryAsync<PacienteAlergiaMedDto>(
            SP,
            new
            {
                opcion = 'R',
                paciente_id = pacienteId,
                medicamento_id = (int?)null,
                reaccion_observada = (string?)null,
                estado = (bool?)null
            },
            commandType: CommandType.StoredProcedure);
    }

    public async Task<(bool ok, string mensaje, int? codigo)> ActualizarAsync(
        int pacienteId,
        int medicamentoId,
        PacienteAlergiaMedUpdateDto dto)
    {
        using var conn = new SqlConnection(_cs);

        var pm = await conn.QueryFirstOrDefaultAsync<ProcMsg>(
            SP,
            new
            {
                opcion = 'U',
                paciente_id = pacienteId,
                medicamento_id = medicamentoId,
                reaccion_observada = dto.ReaccionObservada,
                estado = dto.Estado
            },
            commandType: CommandType.StoredProcedure);

        return Map(pm);
    }

    public async Task<(bool ok, string mensaje, int? codigo)> DesactivarAsync(int pacienteId, int medicamentoId)
    {
        using var conn = new SqlConnection(_cs);
        var pm = await conn.QueryFirstOrDefaultAsync<ProcMsg>(
            SP,
            new
            {
                opcion = 'D',
                paciente_id = pacienteId,
                medicamento_id = medicamentoId,
                reaccion_observada = (string?)null,
                estado = (bool?)null
            },
            commandType: CommandType.StoredProcedure);

        return Map(pm);
    }
}