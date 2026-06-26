using System.Data;
using Dapper;
using DTOs.Liquidacion;
using Microsoft.Data.SqlClient;

public class OdontologoLiquidacionRepo
{
    private readonly string _cs;
    private const string SP = "dbo.sp_crud_odontologo_liquidacion";

    public OdontologoLiquidacionRepo(IConfiguration cfg)
        => _cs = cfg.GetConnectionString("DefaultConnection")!;

    // Lista todos los odontólogos activos con su config (Modelo ESTANDAR por defecto si no tienen)
    public async Task<IEnumerable<OdontologoLiquidacionDto>> ListarAsync(int? odontologoId = null)
    {
        using var conn = new SqlConnection(_cs);
        return await conn.QueryAsync<OdontologoLiquidacionDto>(
            SP,
            new { opcion = "R", odontologo_id = odontologoId },
            commandType: CommandType.StoredProcedure);
    }

    public async Task<OdontologoLiquidacionDto> ObtenerConfigAsync(int odontologoId)
    {
        var lista = await ListarAsync(odontologoId);
        return lista.FirstOrDefault()
            ?? new OdontologoLiquidacionDto { OdontologoId = odontologoId, Modelo = "ESTANDAR" };
    }

    public async Task<(bool ok, string mensaje, int? codigo)> GuardarAsync(OdontologoLiquidacionSaveDto dto, int usuarioId)
    {
        using var conn = new SqlConnection(_cs);
        var pm = await conn.QueryFirstOrDefaultAsync<ProcMsg>(
            SP,
            new
            {
                opcion = "C",
                odontologo_id = dto.OdontologoId,
                modelo = dto.Modelo,
                porcentaje_doctor = dto.PorcentajeDoctor,
                referente_odontologo_id = dto.ReferenteOdontologoId,
                porcentaje_referente = dto.PorcentajeReferente,
                usuario_id = usuarioId
            },
            commandType: CommandType.StoredProcedure);
        return Map(pm);
    }

    private sealed class ProcMsg
    {
        public string Mensaje { get; set; } = string.Empty;
        public int? Codigo { get; set; }
        public int? Id { get; set; }
    }

    private static (bool ok, string mensaje, int? codigo) Map(ProcMsg? pm)
        => pm is null
            ? (false, "Sin respuesta del procedimiento.", 500)
            : (!(pm.Codigo is >= 400), pm.Mensaje, pm.Codigo);
}
