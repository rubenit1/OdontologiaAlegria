using Dapper;
using DTOs.Receta;
using Microsoft.Data.SqlClient;
using System.Security.Cryptography;
using System.Text;

public class RecetaRepo
{
    private readonly string _cs;

    public RecetaRepo(IConfiguration cfg)
        => _cs = cfg.GetConnectionString("DefaultConnection")!;

    // ── Integridad ──────────────────────────────────────────────────
    // Hash SHA256 del contenido canónico de la receta. Si alguien altera
    // diagnóstico, indicaciones o cualquier ítem, el hash deja de coincidir.
    private static string CalcularHash(string? diagnostico, string? indicaciones, IEnumerable<RecetaItemDto> items)
    {
        var sb = new StringBuilder();
        sb.Append(diagnostico?.Trim() ?? "").Append('|');
        sb.Append(indicaciones?.Trim() ?? "").Append("||");
        foreach (var it in items.OrderBy(i => i.Orden))
        {
            sb.Append(it.NombreMedicamento?.Trim() ?? "").Append('~');
            sb.Append(it.Dosis?.Trim() ?? "").Append('~');
            sb.Append(it.Frecuencia?.Trim() ?? "").Append('~');
            sb.Append(it.Duracion?.Trim() ?? "").Append('~');
            sb.Append(it.Instrucciones?.Trim() ?? "").Append('~');
            sb.Append(it.Orden).Append(';');
        }
        var bytes = SHA256.HashData(Encoding.UTF8.GetBytes(sb.ToString()));
        return Convert.ToHexString(bytes); // 64 chars
    }

    private static string GenerarCodigo()
        => Guid.NewGuid().ToString("N")[..12].ToUpperInvariant();

    public async Task<int> CrearAsync(RecetaCreateDto dto)
    {
        using var conn = new SqlConnection(_cs);
        await conn.OpenAsync();
        using var tx = conn.BeginTransaction();

        // Ordenar ítems y calcular integridad antes de insertar
        for (int i = 0; i < dto.Items.Count; i++)
            dto.Items[i].Orden = i + 1;

        var itemsDto = dto.Items.Select(it => new RecetaItemDto
        {
            NombreMedicamento = it.NombreMedicamento,
            Dosis = it.Dosis,
            Frecuencia = it.Frecuencia,
            Duracion = it.Duracion,
            Instrucciones = it.Instrucciones,
            Orden = it.Orden
        });
        var hash   = CalcularHash(dto.Diagnostico, dto.IndicacionesGenerales, itemsDto);
        var codigo = GenerarCodigo();

        var recetaId = await conn.ExecuteScalarAsync<int>(@"
            INSERT INTO receta (paciente_id, odontologo_id, cita_id, diagnostico, indicaciones_generales, codigo_verificacion, hash_contenido)
            OUTPUT INSERTED.id
            VALUES (@PacienteId, @OdontologoId, @CitaId, @Diagnostico, @IndicacionesGenerales, @codigo, @hash)",
            new { dto.PacienteId, dto.OdontologoId, dto.CitaId, dto.Diagnostico, dto.IndicacionesGenerales, codigo, hash }, tx);

        foreach (var item in dto.Items)
        {
            await conn.ExecuteAsync(@"
                INSERT INTO receta_item (receta_id, medicamento_id, nombre_medicamento, dosis, frecuencia, duracion, instrucciones, orden)
                VALUES (@recetaId, @MedicamentoId, @NombreMedicamento, @Dosis, @Frecuencia, @Duracion, @Instrucciones, @Orden)",
                new
                {
                    recetaId,
                    item.MedicamentoId,
                    item.NombreMedicamento,
                    item.Dosis,
                    item.Frecuencia,
                    item.Duracion,
                    item.Instrucciones,
                    item.Orden
                }, tx);
        }

        tx.Commit();
        return recetaId;
    }

    // Verifica que la receta no haya sido alterada (recalcula hash y compara)
    public async Task<VerificacionRecetaDto?> VerificarPorCodigoAsync(string codigo)
    {
        var receta = await ObtenerPorCodigoAsync(codigo);
        if (receta is null) return null;

        var hashGuardado = await ObtenerHashAsync(receta.Id);

        var resultado = new VerificacionRecetaDto
        {
            Encontrada = true,
            Receta = receta,
            Anulada = receta.Estado == "ANULADA",
        };

        if (string.IsNullOrEmpty(hashGuardado))
        {
            // Recetas previas a la feature: sin hash, no verificables
            resultado.Verificable = false;
            resultado.Integra = false;
            return resultado;
        }

        var hashActual = CalcularHash(receta.Diagnostico, receta.IndicacionesGenerales, receta.Items);
        resultado.Verificable = true;
        resultado.Integra = string.Equals(hashActual, hashGuardado, StringComparison.OrdinalIgnoreCase);
        return resultado;
    }

    private async Task<string?> ObtenerHashAsync(int recetaId)
    {
        using var conn = new SqlConnection(_cs);
        return await conn.ExecuteScalarAsync<string?>(
            "SELECT hash_contenido FROM receta WHERE id = @recetaId", new { recetaId });
    }

    public async Task<RecetaDto?> ObtenerPorCodigoAsync(string codigo)
    {
        using var conn = new SqlConnection(_cs);
        var id = await conn.ExecuteScalarAsync<int?>(
            "SELECT id FROM receta WHERE codigo_verificacion = @codigo", new { codigo });
        return id.HasValue ? await ObtenerAsync(id.Value) : null;
    }

    // Verificación PÚBLICA (farmacias): exige código + DPI del paciente como
    // segundo factor para impedir enumeración masiva de códigos. Si el par no
    // coincide, devuelve null (no revela si el código existe o no).
    public async Task<VerificacionRecetaDto?> VerificarPublicoAsync(string codigo, string dpi)
    {
        using var conn = new SqlConnection(_cs);

        var dpiNorm = new string((dpi ?? "").Where(char.IsDigit).ToArray());
        if (string.IsNullOrEmpty(dpiNorm)) return null;

        // Buscar receta por código cuyo paciente tenga ese DPI (comparación normalizada)
        var id = await conn.ExecuteScalarAsync<int?>(@"
            SELECT r.id
            FROM receta r
            INNER JOIN paciente p ON r.paciente_id = p.id
            WHERE r.codigo_verificacion = @codigo
              AND REPLACE(REPLACE(ISNULL(p.dpi,''), ' ', ''), '-', '') = @dpiNorm",
            new { codigo, dpiNorm });

        if (id is null) return null;  // código no existe o DPI no coincide → no se distingue

        var receta = await ObtenerAsync(id.Value);
        if (receta is null) return null;

        var hashGuardado = await ObtenerHashAsync(receta.Id);
        var resultado = new VerificacionRecetaDto
        {
            Encontrada = true,
            Receta = receta,
            Anulada = receta.Estado == "ANULADA",
        };

        if (string.IsNullOrEmpty(hashGuardado))
        {
            resultado.Verificable = false;
            resultado.Integra = false;
            return resultado;
        }

        var hashActual = CalcularHash(receta.Diagnostico, receta.IndicacionesGenerales, receta.Items);
        resultado.Verificable = true;
        resultado.Integra = string.Equals(hashActual, hashGuardado, StringComparison.OrdinalIgnoreCase);
        return resultado;
    }

    public async Task<RecetaDto?> ObtenerAsync(int id)
    {
        using var conn = new SqlConnection(_cs);

        var receta = await conn.QueryFirstOrDefaultAsync<RecetaDto>(@"
            SELECT
                r.id,
                r.paciente_id,
                p.nombre + ' ' + p.apellido  AS paciente_nombre,
                p.email                       AS paciente_email,
                p.telefono                    AS paciente_telefono,
                r.odontologo_id,
                o.nombre + ' ' + o.apellido  AS odontologo_nombre,
                o.matricula                  AS odontologo_matricula,
                r.cita_id,
                r.fecha,
                r.diagnostico,
                r.indicaciones_generales,
                r.estado,
                r.codigo_verificacion
            FROM receta r
            INNER JOIN paciente   p ON r.paciente_id   = p.id
            INNER JOIN odontologo o ON r.odontologo_id = o.id
            WHERE r.id = @id", new { id });

        if (receta is null) return null;

        receta.Items = (await conn.QueryAsync<RecetaItemDto>(@"
            SELECT id, receta_id, medicamento_id, nombre_medicamento, dosis, frecuencia, duracion, instrucciones, orden
            FROM receta_item
            WHERE receta_id = @id
            ORDER BY orden", new { id })).AsList();

        return receta;
    }

    public async Task<IEnumerable<RecetaDto>> ListarPorPacienteAsync(int pacienteId)
    {
        using var conn = new SqlConnection(_cs);
        var recetas = (await conn.QueryAsync<RecetaDto>(@"
            SELECT
                r.id,
                r.paciente_id,
                p.nombre + ' ' + p.apellido  AS paciente_nombre,
                p.email                       AS paciente_email,
                p.telefono                    AS paciente_telefono,
                r.odontologo_id,
                o.nombre + ' ' + o.apellido  AS odontologo_nombre,
                o.matricula                  AS odontologo_matricula,
                r.cita_id,
                r.fecha,
                r.diagnostico,
                r.indicaciones_generales,
                r.estado,
                r.codigo_verificacion
            FROM receta r
            INNER JOIN paciente   p ON r.paciente_id   = p.id
            INNER JOIN odontologo o ON r.odontologo_id = o.id
            WHERE r.paciente_id = @pacienteId
            ORDER BY r.created_at DESC", new { pacienteId })).AsList();

        if (recetas.Count > 0)
        {
            var ids = recetas.Select(r => r.Id).ToArray();
            var items = (await conn.QueryAsync<RecetaItemDto>(@"
                SELECT id, receta_id, medicamento_id, nombre_medicamento,
                       dosis, frecuencia, duracion, instrucciones, orden
                FROM receta_item
                WHERE receta_id IN @ids
                ORDER BY receta_id, orden", new { ids })).ToLookup(i => i.RecetaId);

            foreach (var r in recetas)
                r.Items = items[r.Id].ToList();
        }

        return recetas;
    }

    public async Task AnularAsync(int id)
    {
        using var conn = new SqlConnection(_cs);
        await conn.ExecuteAsync("UPDATE receta SET estado = 'ANULADA' WHERE id = @id", new { id });
    }
}
