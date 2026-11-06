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

        var filas = (await conn.QueryAsync<HonorarioFilaRaw>(
            "dbo.sp_honorarios_reporte",
            new { sede_id = sedeId, fecha = fecha.Date },
            commandType: CommandType.StoredProcedure)).AsList();

        var reporte = new HonorariosReporteDto
        {
            SedeId = sedeId,
            SedeNombre = sedeNombre,
            Fecha = fecha.Date,
        };

        foreach (var grupo in filas.GroupBy(f => new { f.OdontologoId, f.OdontologoNombre }))
        {
            var doctor = new HonorarioDoctorDto
            {
                OdontologoId = grupo.Key.OdontologoId,
                OdontologoNombre = grupo.Key.OdontologoNombre ?? "—",
            };

            foreach (var fila in grupo)
                doctor.Lineas.Add(_calc.Calcular(fila));

            doctor.TotalDoctor = doctor.Lineas.Sum(l => l.MontoDoctor);
            doctor.TotalClinica = doctor.Lineas.Sum(l => l.MontoClinica);
            reporte.Doctores.Add(doctor);
        }

        reporte.TotalGeneralDoctor = reporte.Doctores.Sum(d => d.TotalDoctor);
        reporte.TotalGeneralClinica = reporte.Doctores.Sum(d => d.TotalClinica);
        return reporte;
    }
}
