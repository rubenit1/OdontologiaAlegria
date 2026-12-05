// Marketing desactivado por decisión de Rubén (26/11/2026): el módulo no se usará más.
// Se conserva el código sin compilar. Para reactivarlo, definir el símbolo MARKETING en el .csproj.
#if MARKETING
namespace Repositories;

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

    public async Task<IEnumerable<MarketingAudienciaDto>> GetAudienciaInfoByIdsAsync(IEnumerable<int> ids)
    {
        using var conn = new SqlConnection(_cs);
        const string sql = @"
            SELECT p.id, 
                   p.nombre + ' ' + ISNULL(p.apellido, '') AS nombreCompleto, 
                   p.email,
                   DATEDIFF(YEAR, p.fecha_nacimiento, GETDATE()) AS edad,
                   g.nombre AS genero,
                   ec.nombre AS estadoCivil
            FROM dbo.paciente p
            LEFT JOIN dbo.genero g ON p.genero_id = g.id
            LEFT JOIN dbo.estado_civil ec ON p.estado_civil_id = ec.id
            WHERE p.id IN @ids AND p.estado = 1";
        
        return await conn.QueryAsync<MarketingAudienciaDto>(sql, new { ids });
    }
}
#endif
