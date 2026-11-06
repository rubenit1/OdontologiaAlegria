using System.Data;
using Dapper;
using DTOs.Honorarios;
using Microsoft.Data.SqlClient;

public class HonorariosRepo
{
    private readonly string _cs;
    private readonly HonorariosCalculator _calc;

    public HonorariosRepo(IConfiguration cfg, HonorariosCalculator calc)
    {
        _cs = cfg.GetConnectionString("DefaultConnection")!;
        _calc = calc;
    }

    public async Task<HonorariosReporteDto> ReporteAsync(int sedeId, DateTime fecha)
    {
        using var conn = new SqlConnection(_cs);

        var sedeNombre = await conn.QueryFirstOrDefaultAsync<string>(
            "SELECT nombre FROM dbo.sede WHERE id = @sedeId", new { sedeId });

        using var grid = await conn.QueryMultipleAsync(
            "dbo.sp_honorarios_reporte",
            new { sede_id = sedeId, fecha = fecha.Date },
            commandType: CommandType.StoredProcedure);

        var filas = (await grid.ReadAsync<HonorarioFilaRaw>()).AsList();
        var ajustes = (await grid.ReadAsync<HonorarioAjusteRaw>()).AsList();
        var sinAplicar = (await grid.ReadAsync<HonorarioSinAplicarRaw>()).AsList();

        return _calc.Calcular(filas, ajustes, sedeId, sedeNombre, fecha, sinAplicar);
    }
}
