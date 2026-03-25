using System.Data;
using Dapper;
using Microsoft.Data.SqlClient;
using DTOs.Marketing;

public sealed class MarketingRepo
{
    private readonly string _cs;

    public MarketingRepo(IConfiguration cfg) => _cs = cfg.GetConnectionString("DefaultConnection") 
        ?? throw new InvalidOperationException("Connection string 'DefaultConnection' not found.");

    public async Task<IEnumerable<MarketingAudienciaDto>> GetAudienciaAsync(string tipoCampana)
    {
        using var conn = new SqlConnection(_cs);
        return await conn.QueryAsync<MarketingAudienciaDto>(
            "dbo.sp_marketing_audiencia",
            new { tipo_campana = tipoCampana },
            commandType: CommandType.StoredProcedure
        );
    }
}
