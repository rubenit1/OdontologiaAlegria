-- ============================================================
-- SP actualizado: R e I con columnas explícitas + JOIN grupo
-- ============================================================
CREATE OR ALTER PROCEDURE [dbo].[sp_crud_medicamento_catalogo]
    @opcion          CHAR(1),
    @id              INT          = NULL,
    @nombre_generico VARCHAR(255) = NULL,
    @nombre_comercial VARCHAR(255) = NULL,
    @estado          BIT          = NULL
AS
BEGIN
    SET NOCOUNT ON;
    BEGIN TRY

        IF @opcion = 'C'
        BEGIN
            IF EXISTS (SELECT 1 FROM dbo.medicamento_catalogo WHERE nombre_generico = @nombre_generico)
            BEGIN
                SELECT 'Error: Ya existe un medicamento con ese nombre genérico.' AS Mensaje, 500 AS Codigo;
                RETURN;
            END
            INSERT INTO dbo.medicamento_catalogo (nombre_generico, nombre_comercial, estado)
            VALUES (@nombre_generico, @nombre_comercial, ISNULL(@estado, 1));
            SELECT 'Medicamento creado correctamente.' AS Mensaje, 200 AS Codigo;
        END

        ELSE IF @opcion = 'R'
        BEGIN
            SELECT
                mc.id,
                mc.nombre_generico      AS Nombre_Generico,
                mc.nombre_comercial     AS Nombre_Comercial,
                mc.estado,
                mc.grupo_id             AS GrupoId,
                g.nombre                AS GrupoNombre,
                mc.dosis_json           AS DosisJson,
                mc.frecuencia_json      AS FrecuenciaJson,
                mc.dias_maximos         AS DiasMaximos,
                mc.advertencia_auto     AS AdvertenciaAuto,
                mc.instruccion_auto     AS InstruccionAuto,
                mc.requiere_acompanante AS RequiereAcompanante,
                mc.es_ansiolisis_ligera AS EsAnsiolisisLigera
            FROM dbo.medicamento_catalogo mc
            LEFT JOIN dbo.medicamento_grupo g ON g.id = mc.grupo_id
            WHERE mc.estado = 1
            ORDER BY g.orden, mc.nombre_generico;
        END

        ELSE IF @opcion = 'I'
        BEGIN
            SELECT
                mc.id,
                mc.nombre_generico      AS Nombre_Generico,
                mc.nombre_comercial     AS Nombre_Comercial,
                mc.estado,
                mc.grupo_id             AS GrupoId,
                g.nombre                AS GrupoNombre,
                mc.dosis_json           AS DosisJson,
                mc.frecuencia_json      AS FrecuenciaJson,
                mc.dias_maximos         AS DiasMaximos,
                mc.advertencia_auto     AS AdvertenciaAuto,
                mc.instruccion_auto     AS InstruccionAuto,
                mc.requiere_acompanante AS RequiereAcompanante,
                mc.es_ansiolisis_ligera AS EsAnsiolisisLigera
            FROM dbo.medicamento_catalogo mc
            LEFT JOIN dbo.medicamento_grupo g ON g.id = mc.grupo_id
            WHERE mc.id = @id;
        END

        ELSE IF @opcion = 'U'
        BEGIN
            IF NOT EXISTS (SELECT 1 FROM dbo.medicamento_catalogo WHERE id = @id)
            BEGIN
                SELECT 'Error: No existe un medicamento con ese ID.' AS Mensaje, 404 AS Codigo; RETURN;
            END
            UPDATE dbo.medicamento_catalogo
            SET nombre_generico  = ISNULL(@nombre_generico,  nombre_generico),
                nombre_comercial = ISNULL(@nombre_comercial, nombre_comercial),
                estado           = ISNULL(@estado,           estado)
            WHERE id = @id;
            SELECT 'Medicamento actualizado correctamente.' AS Mensaje, 200 AS Codigo;
        END

        ELSE IF @opcion = 'D'
        BEGIN
            IF NOT EXISTS (SELECT 1 FROM dbo.medicamento_catalogo WHERE id = @id)
            BEGIN
                SELECT 'Error: No existe un medicamento con ese ID.' AS Mensaje, 404 AS Codigo; RETURN;
            END
            IF EXISTS (SELECT 1 FROM dbo.medicamento_catalogo WHERE id = @id AND estado = 0)
            BEGIN
                SELECT 'Error: El medicamento ya se encuentra inactivo.' AS Mensaje, 409 AS Codigo; RETURN;
            END
            UPDATE dbo.medicamento_catalogo SET estado = 0 WHERE id = @id;
            SELECT 'Medicamento desactivado correctamente.' AS Mensaje, 200 AS Codigo;
        END

    END TRY
    BEGIN CATCH
        SELECT 'Error interno: ' + ERROR_MESSAGE() AS Mensaje, 500 AS Codigo;
    END CATCH
END
