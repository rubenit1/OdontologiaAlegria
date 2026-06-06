using Dapper;
using DTOs.Recepcion;
using Microsoft.Data.SqlClient;

public class RecepcionRepo
{
    private readonly string _cs;

    public RecepcionRepo(IConfiguration cfg)
        => _cs = cfg.GetConnectionString("DefaultConnection")!;

    public async Task<IEnumerable<RecepcionCitaDto>> CitasDeHoyAsync()
    {
        using var conn = new SqlConnection(_cs);

        // Rango SARGABLE [hoy 00:00, mañana 00:00) → usa idx_cita_fecha_inicio
        // (evita CAST sobre la columna que invalidaría el índice)
        var hoy     = DateTime.Today;
        var manana  = hoy.AddDays(1);

        // Lee de la vista vw_cita_detalle (joins encapsulados), sin canceladas
        var citas = (await conn.QueryAsync<RecepcionCitaDto>(@"
            SELECT
                cita_id,
                paciente_id,
                paciente_nombre,
                paciente_telefono AS telefono,
                fecha_hora_inicio,
                fecha_hora_fin,
                odontologo_nombre,
                sede_nombre,
                estado_id,
                estado_nombre,
                motivo_nombre
            FROM dbo.vw_cita_detalle
            WHERE fecha_hora_inicio >= @hoy
              AND fecha_hora_inicio <  @manana
              AND estado_id <> 4
            ORDER BY fecha_hora_inicio",
            new { hoy, manana })).AsList();

        if (citas.Count == 0)
            return citas;

        // Preferencias activas de todos los pacientes del día (una sola query)
        var pacienteIds = citas.Select(c => c.PacienteId).Distinct().ToArray();
        var preferencias = (await conn.QueryAsync<PreferenciaResumenDto>(@"
            SELECT
                pp.paciente_id,
                pc.nombre,
                pc.tipo,
                pp.nota
            FROM paciente_preferencia pp
            INNER JOIN preferencia_catalogo pc ON pp.preferencia_id = pc.id
            WHERE pp.estado = 1
              AND pc.estado = 1
              AND pp.paciente_id IN @pacienteIds",
            new { pacienteIds })).ToLookup(x => x.PacienteId);

        foreach (var cita in citas)
            cita.Preferencias = preferencias[cita.PacienteId].ToList();

        return citas;
    }
}
