using System.Data;
using Dapper;
using Microsoft.Data.SqlClient;
using DTOs.Usuario;

public sealed class UsuarioRepo
{
    private readonly string _cs;
    private const string SP = "dbo.sp_crud_usuario";

    public UsuarioRepo(IConfiguration cfg) => _cs = cfg.GetConnectionString("DefaultConnection")!;

    private sealed record CreateMsg(string Mensaje, int? id);
    private sealed record ProcMsg(string Mensaje, int? Codigo);

    private static (bool ok, string mensaje) MapOk(ProcMsg? pm)
        => (pm is null || !(pm.Codigo is >= 400)) ? (true, pm?.Mensaje ?? "OK")
                                                  : (false, pm.Mensaje);

    // Crea usuario. Devuelve el id del nuevo registro.
    public async Task<(bool ok, string mensaje, int? id)> CrearAsync(UsuarioCreateDto dto)
    {
        using var conn = new SqlConnection(_cs);
        var res = await conn.QueryFirstOrDefaultAsync<CreateMsg>(
            SP,
            new
            {
                opcion = 'C',
                id = (int?)null,
                nombre_usuario = dto.Nombre_Usuario,
                password_hash = dto.Password_Hash,
                rol_id = dto.Rol_Id,
                email = dto.Email,
                estado = dto.Estado
            },
            commandType: CommandType.StoredProcedure);

        return res is null
            ? (false, "No se recibió respuesta del procedimiento.", null)
            : (true, res.Mensaje, res.id);
    }

    // Lista de usuarios activos (R)
    public async Task<IEnumerable<UsuarioListDto>> ListarActivosAsync()
    {
        using var conn = new SqlConnection(_cs);
        return await conn.QueryAsync<UsuarioListDto>(
            SP,
            new
            {
                opcion = 'R',
                id = (int?)null,
                nombre_usuario = (string?)null,
                password_hash = (string?)null,
                rol_id = (int?)null,
                email = (string?)null,
                estado = (bool?)null
            },
            commandType: CommandType.StoredProcedure);
    }

    // Detalle por id (I)
    public async Task<UsuarioDetailDto?> ObtenerAsync(int id)
    {
        using var conn = new SqlConnection(_cs);
        return await conn.QueryFirstOrDefaultAsync<UsuarioDetailDto>(
            SP,
            new
            {
                opcion = 'I',
                id,
                nombre_usuario = (string?)null,
                password_hash = (string?)null,
                rol_id = (int?)null,
                email = (string?)null,
                estado = (bool?)null
            },
            commandType: CommandType.StoredProcedure);
    }

    // Actualizar (U)
    public async Task<(bool ok, string mensaje)> ActualizarAsync(int id, UsuarioUpdateDto dto)
    {
        using var conn = new SqlConnection(_cs);
        var pm = await conn.QueryFirstOrDefaultAsync<ProcMsg>(
            SP,
            new
            {
                opcion = 'U',
                id,
                nombre_usuario = dto.Nombre_Usuario,
                password_hash = dto.Password_Hash,
                rol_id = dto.Rol_Id,
                email = dto.Email,
                estado = dto.Estado
            },
            commandType: CommandType.StoredProcedure);

        return MapOk(pm);
    }

    // Desactivar (D)
    public async Task<(bool ok, string mensaje)> DesactivarAsync(int id)
    {
        using var conn = new SqlConnection(_cs);
        var pm = await conn.QueryFirstOrDefaultAsync<ProcMsg>(
            SP,
            new
            {
                opcion = 'D',
                id,
                nombre_usuario = (string?)null,
                password_hash = (string?)null,
                rol_id = (int?)null,
                email = (string?)null,
                estado = (bool?)null
            },
            commandType: CommandType.StoredProcedure);

        return MapOk(pm);
    }
}