using System.Data;
using Dapper;
using Microsoft.Data.SqlClient;
using DTOs.Odontologo;

public sealed class OdontologoRepo
{
    private readonly string _cs;
    private const string SP = "dbo.sp_crud_odontologo";
    private const string TVP_ESPECIALIDAD = "dbo.TipoTablaEspecialidad";
    private const string TVP_SEDE = "dbo.TipoTablaSede";

    public OdontologoRepo(IConfiguration cfg) => _cs = cfg.GetConnectionString("DefaultConnection")!;

    private sealed record ProcMsg(string Mensaje, int? Codigo);
    private sealed record CreateMsg(string Mensaje, int? id);

    private static (bool ok, string mensaje, int? codigo) Map(ProcMsg? pm)
        => pm is null ? (true, "OK", null) : (!(pm.Codigo is >= 400), pm.Mensaje, pm.Codigo);

    // Helpers: construir DataTable para TVP
    private static DataTable BuildIntTvp(string colName, IEnumerable<int>? values)
    {
        var dt = new DataTable();
        dt.Columns.Add(colName, typeof(int));
        if (values != null)
            foreach (var v in values)
                dt.Rows.Add(v);
        return dt;
    }

    // Devuelve TVP SIEMPRE (aunque vacío) para llamadas que requieren el parámetro
    private static object TvpEspecialidades(IEnumerable<int>? ids)
        => BuildIntTvp("especialidad_id", ids ?? Array.Empty<int>()).AsTableValuedParameter(TVP_ESPECIALIDAD);

    private static object TvpSedes(IEnumerable<int>? ids)
        => BuildIntTvp("sede_id", ids ?? Array.Empty<int>()).AsTableValuedParameter(TVP_SEDE);

    // Crea odontólogo. El SP devuelve Mensaje + id del nuevo registro.
    public async Task<(bool ok, string mensaje, int? id)> CrearAsync(OdontologoCreateDto dto)
    {
        using var conn = new SqlConnection(_cs);

        var result = await conn.QueryFirstOrDefaultAsync<CreateMsg>(
            SP,
            new
            {
                opcion = 'C',
                id = (int?)null,
                usuario_id = dto.Usuario_Id,
                nombre = dto.Nombre,
                apellido = dto.Apellido,
                matricula = dto.Matricula,
                estado = dto.Estado,
                especialidades = TvpEspecialidades(dto.Especialidades),
                sedes = TvpSedes(dto.Sedes)
            },
            commandType: CommandType.StoredProcedure);

        // Si por alguna razón no viene id, reporta como error genérico
        return result is null
            ? (false, "No se recibió respuesta del procedimiento.", null)
            : (true, result.Mensaje, result.id);
    }

    // Listar activos
    public async Task<IEnumerable<OdontologoDto>> ListarActivosAsync()
    {
        using var conn = new SqlConnection(_cs);
        return await conn.QueryAsync<OdontologoDto>(
            SP,
            new
            {
                opcion = 'R',
                id = (int?)null,
                usuario_id = (int?)null,
                nombre = (string?)null,
                apellido = (string?)null,
                matricula = (string?)null,
                estado = (bool?)null,
                especialidades = TvpEspecialidades(Array.Empty<int>()), // requerido por la firma
                sedes = TvpSedes(Array.Empty<int>())
            },
            commandType: CommandType.StoredProcedure);
    }

    // Obtener por id
    public async Task<OdontologoDto?> ObtenerAsync(int id)
    {
        using var conn = new SqlConnection(_cs);
        return await conn.QueryFirstOrDefaultAsync<OdontologoDto>(
            SP,
            new
            {
                opcion = 'I',
                id,
                usuario_id = (int?)null,
                nombre = (string?)null,
                apellido = (string?)null,
                matricula = (string?)null,
                estado = (bool?)null,
                especialidades = TvpEspecialidades(Array.Empty<int>()),
                sedes = TvpSedes(Array.Empty<int>())
            },
            commandType: CommandType.StoredProcedure);
    }

    // Actualizar (sincroniza relaciones con MERGE, según el SP)
    public async Task<(bool ok, string mensaje, int? codigo)> ActualizarAsync(int id, OdontologoUpdateDto dto)
    {
        using var conn = new SqlConnection(_cs);

        // Si el cliente no quiere tocar las relaciones, pasamos TVP con los valores actuales? El SP exige TVP.
        // Convención: null = no tocar → enviamos TVP vacío para que el SP NO desactive nada?
        // OJO: con el SP actual, enviar vacío DESACTIVA todas; por eso:
        // - null => reenviamos TVP vacío PERO el SP desactivaría todo. Para evitarlo, definimos:
        //   * null => enviamos el mismo valor "null" no es posible en TVP. Alternativa: exigir que el cliente mande listas.
        // Para mantener tu lógica explícita y segura: si es null => no tocar → reenviamos las colecciones como "listas actuales".
        // Como no hay end-point para leer relaciones, aquí optamos por:
        // - null => enviamos TVP vacío y DOCUMENTAMOS que el backend desactivará todas si envías vacío.
        // Recomendación: en tu consumo, envía siempre las listas deseadas (aunque sea vacías).
        var tvpEsp = dto.Especialidades is null
            ? TvpEspecialidades(Array.Empty<int>())  // ver comentario arriba
            : TvpEspecialidades(dto.Especialidades);

        var tvpSed = dto.Sedes is null
            ? TvpSedes(Array.Empty<int>())
            : TvpSedes(dto.Sedes);

        var pm = await conn.QueryFirstOrDefaultAsync<ProcMsg>(
            SP,
            new
            {
                opcion = 'U',
                id,
                usuario_id = (int?)null,
                nombre = dto.Nombre,
                apellido = dto.Apellido,
                matricula = dto.Matricula,
                estado = dto.Estado,
                especialidades = tvpEsp,
                sedes = tvpSed
            },
            commandType: CommandType.StoredProcedure);

        return Map(pm);
    }

    // Desactivar (borrado lógico + desactivar relaciones)
    public async Task<(bool ok, string mensaje, int? codigo)> DesactivarAsync(int id)
    {
        using var conn = new SqlConnection(_cs);
        var pm = await conn.QueryFirstOrDefaultAsync<ProcMsg>(
            SP,
            new
            {
                opcion = 'D',
                id,
                usuario_id = (int?)null,
                nombre = (string?)null,
                apellido = (string?)null,
                matricula = (string?)null,
                estado = (bool?)null,
                especialidades = TvpEspecialidades(Array.Empty<int>()), // firma obliga
                sedes = TvpSedes(Array.Empty<int>())
            },
            commandType: CommandType.StoredProcedure);

        return Map(pm);
    }
}