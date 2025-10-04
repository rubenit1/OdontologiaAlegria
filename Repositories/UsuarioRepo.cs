using System.Data;
using Dapper;
using Microsoft.Data.SqlClient;
using DTOs.Usuario;

public sealed class UsuarioRepo
{
    private readonly string _cs;
    private const string SP = "dbo.sp_crud_usuario";

    public UsuarioRepo(IConfiguration cfg) => _cs = cfg.GetConnectionString("DefaultConnection")!;

    // Usamos UN SOLO record para mapear las 2 columnas que devuelve el SP (Mensaje, Codigo/ID)
    private sealed record ProcMsg(string Mensaje, int? Codigo);

    // Helper Unificado: Mapea mensajes de éxito/error (usado por U y D).
    // Si Codigo es < 400, es éxito (ok=true) y el código es null, de lo contrario es error.
    private static (bool ok, string mensaje, int? codigo) Map(ProcMsg? pm)
        => pm is null
            ? (true, "Operación exitosa.", null)
            : (!(pm.Codigo is >= 400), pm.Mensaje, pm.Codigo);

    // C: Crea usuario. Devuelve el ID en caso de éxito O el Código de error.
    public async Task<(bool ok, string mensaje, int? idOrCode)> CrearAsync(UsuarioCreateDto dto)
    {
        using var conn = new SqlConnection(_cs);
        var res = await conn.QueryFirstOrDefaultAsync<ProcMsg>(
            SP,
            new
            {
                opcion = 'C',
                nombre_usuario = dto.Nombre_Usuario,
                password_hash = dto.Password_Hash,
                rol_id = dto.Rol_Id,
                email = dto.Email,
                estado = dto.Estado
            },
            commandType: CommandType.StoredProcedure);

        if (res is null)
            return (false, "No se recibió respuesta del procedimiento.", 500);

        // El SP devuelve el ID del nuevo usuario en 'Codigo' (un valor < 400, típicamente > 0).
        if (res.Codigo.HasValue && res.Codigo.Value < 400)
        {
            // ÉXITO: Codigo es el nuevo ID.
            return (true, res.Mensaje, res.Codigo);
        }

        // FALLO: Codigo es un código de error (400, 409, 500).
        return (false, res.Mensaje, res.Codigo);
    }

    // R: Lista de usuarios activos
    public async Task<IEnumerable<UsuarioListDto>> ListarActivosAsync()
    {
        using var conn = new SqlConnection(_cs);
        return await conn.QueryAsync<UsuarioListDto>(
            SP,
            new { opcion = 'R' },
            commandType: CommandType.StoredProcedure);
    }

    // I: Detalle por id 
    public async Task<UsuarioDetailDto?> ObtenerAsync(int id)
    {
        using var conn = new SqlConnection(_cs);
        return await conn.QueryFirstOrDefaultAsync<UsuarioDetailDto>(
            SP,
            new { opcion = 'I', id },
            commandType: CommandType.StoredProcedure);
    }

    // U: Actualizar 
    public async Task<(bool ok, string mensaje, int? codigo)> ActualizarAsync(int id, UsuarioUpdateDto dto)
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

        return Map(pm);
    }

    // D: Desactivar (soft delete)
    public async Task<(bool ok, string mensaje, int? codigo)> DesactivarAsync(int id)
    {
        using var conn = new SqlConnection(_cs);
        var pm = await conn.QueryFirstOrDefaultAsync<ProcMsg>(
            SP,
            new { opcion = 'D', id },
            commandType: CommandType.StoredProcedure);

        return Map(pm);
    }
}