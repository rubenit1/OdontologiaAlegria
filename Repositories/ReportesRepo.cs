using Dapper;
using DTOs.Reportes;
using Microsoft.Data.SqlClient;
using System.Data;

public class ReportesRepo
{
    private readonly string _cs;

    public ReportesRepo(IConfiguration cfg)
        => _cs = cfg.GetConnectionString("DefaultConnection")!;

    public async Task<IEnumerable<CitasMesDto>> CitasPorMesAsync()
    {
        using var conn = new SqlConnection(_cs);
        return await conn.QueryAsync<CitasMesDto>(
            "dbo.sp_reporte_citas_por_mes",
            commandType: CommandType.StoredProcedure);
    }

    public async Task<IEnumerable<CancelacionOdontologoDto>> CancelacionesPorOdontologoAsync()
    {
        using var conn = new SqlConnection(_cs);
        return await conn.QueryAsync<CancelacionOdontologoDto>(
            "dbo.sp_reporte_cancelaciones_odontologo",
            commandType: CommandType.StoredProcedure);
    }

    public async Task<IEnumerable<MotivoFrecuenteDto>> MotivosFrecuentesAsync()
    {
        using var conn = new SqlConnection(_cs);
        return await conn.QueryAsync<MotivoFrecuenteDto>(
            "dbo.sp_reporte_motivos_frecuentes",
            commandType: CommandType.StoredProcedure);
    }

    public async Task<IEnumerable<PacientesNuevosMesDto>> PacientesNuevosAsync()
    {
        using var conn = new SqlConnection(_cs);
        return await conn.QueryAsync<PacientesNuevosMesDto>(
            "dbo.sp_reporte_pacientes_nuevos",
            commandType: CommandType.StoredProcedure);
    }
}
