using System.Data;
using API.Helpers;
using Dapper;
using DTOs.NotaPersonal;
using Microsoft.Data.SqlClient;

namespace Repositories;

// Notas personales del paciente (P20, S-025). El texto es dato personal: no se loguea.
public sealed class NotasPersonalesRepo
{
    private readonly string _cs;

    private sealed class ProcMsg { public string Mensaje { get; set; } = string.Empty; public int? Codigo { get; set; } public int? Id { get; set; } }
    private static (bool ok, string mensaje, int? codigo, int? id) Map(ProcMsg? pm)
        => pm is null ? (true, "OK", null, null) : (!(pm.Codigo is >= 400), pm.Mensaje, pm.Codigo, pm.Id);

    public NotasPersonalesRepo(IConfiguration cfg) => _cs = cfg.GetConnectionString("DefaultConnection")
        ?? throw new InvalidOperationException("Connection string error.");

    public async Task<bool> PacienteExisteAsync(int pacienteId)
    {
        using var conn = new SqlConnection(_cs);
        return await conn.ExecuteScalarAsync<int>(
            "SELECT COUNT(1) FROM paciente WHERE id = @pacienteId AND estado = 1", new { pacienteId }) > 0;
    }

    public async Task<List<NotaPersonalDto>> ListarAsync(int pacienteId)
    {
        using var conn = new SqlConnection(_cs);
        var notas = (await conn.QueryAsync<NotaPersonalDto>("dbo.sp_crud_paciente_nota_personal",
            new { opcion = "R", paciente_id = pacienteId }, commandType: CommandType.StoredProcedure)).AsList();
        foreach (var n in notas) n.FechaCreacion = HoraClinica.ALocal(n.FechaCreacion) ?? n.FechaCreacion;   // se guarda en UTC
        return notas;
    }

    public async Task<(bool ok, string mensaje, int? codigo, int? id)> CrearAsync(NotaPersonalCreateDto dto, int usuarioId)
    {
        using var conn = new SqlConnection(_cs);
        var pm = await conn.QueryFirstOrDefaultAsync<ProcMsg>("dbo.sp_crud_paciente_nota_personal", new
        {
            opcion = "C",
            paciente_id = dto.PacienteId,
            texto = dto.Texto,
            usuario_id = usuarioId
        }, commandType: CommandType.StoredProcedure);
        return Map(pm);
    }

    public async Task<(bool ok, string mensaje, int? codigo, int? id)> BorrarAsync(int pacienteId, int id, int usuarioId, bool esAdmin)
    {
        using var conn = new SqlConnection(_cs);
        var pm = await conn.QueryFirstOrDefaultAsync<ProcMsg>("dbo.sp_crud_paciente_nota_personal", new
        {
            opcion = "D",
            id,
            paciente_id = pacienteId,
            usuario_id = usuarioId,
            es_admin = esAdmin
        }, commandType: CommandType.StoredProcedure);
        return Map(pm);
    }
}
