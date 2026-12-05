-- =====================================================================
-- sp_guardar_marcas_exploracion (P19 · S-020, S-021, V10)
-- Guarda las marcas de mordida y de estudios complementarios de una
-- exploración. Lo llaman sp_crear_exploracion_clinica y
-- sp_actualizar_exploracion_clinica DENTRO de su transacción: este SP no
-- abre transacción ni devuelve result sets; responde por @codigo/@mensaje.
--
--   · @mordidas_enviadas = 1: las marcas activas quedan igual a @mordidas
--     (quitar = Estado 0; volver a marcar reactiva la misma fila) y
--     tipo_mordida_id = la primera marca por Orden (NULL si no hay).
--   · @mordidas_enviadas = 0 y @tipo_mordida_legado no nulo (frontend
--     anterior a P19): agrega esa marca sin quitar otras.
--   · @estudios_enviados = 1: igual con los estudios; requiere_escaneo y
--     requiere_ateneo se sincronizan desde las marcas.
--     RequiereRadiografiasComplementarias no se toca (no dice cuál).
--   · @estudios_enviados = 0 (frontend anterior): si requiere_escaneo o
--     requiere_ateneo valen 1, agrega o reactiva esa marca sin quitar otras.
-- =====================================================================
CREATE OR ALTER PROCEDURE dbo.sp_guardar_marcas_exploracion
    @exploracion_id      INT,
    @mordidas            dbo.ExploracionMordidaTableType READONLY,
    @mordidas_enviadas   BIT = 0,
    @tipo_mordida_legado INT = NULL,
    @estudios            dbo.ExploracionEstudioTableType READONLY,
    @estudios_enviados   BIT = 0,
    @codigo              INT OUTPUT,
    @mensaje             VARCHAR(200) OUTPUT
AS
BEGIN
    SET NOCOUNT ON;
    SET @codigo = 200;
    SET @mensaje = 'OK';

    -- ---------- Validaciones (antes de escribir) ----------
    IF NOT EXISTS (SELECT 1 FROM dbo.exploracion_clinica WHERE id = @exploracion_id)
    BEGIN
        SELECT @codigo = 404, @mensaje = 'Exploración clínica no encontrada.';
        RETURN;
    END

    IF @mordidas_enviadas = 1 AND EXISTS (
        SELECT 1 FROM @mordidas m
        WHERE NOT EXISTS (SELECT 1 FROM dbo.tipo_mordida t WHERE t.id = m.TipoMordidaId AND t.estado = 1))
    BEGIN
        SELECT @codigo = 400, @mensaje = 'Hay un tipo de mordida que no existe o está inactivo.';
        RETURN;
    END

    IF @mordidas_enviadas = 0 AND @tipo_mordida_legado IS NOT NULL
       AND NOT EXISTS (SELECT 1 FROM dbo.tipo_mordida t WHERE t.id = @tipo_mordida_legado)
    BEGIN
        SELECT @codigo = 400, @mensaje = 'El tipo de mordida no existe.';
        RETURN;
    END

    IF @estudios_enviados = 1 AND EXISTS (
        SELECT 1 FROM @estudios e
        WHERE NOT EXISTS (SELECT 1 FROM dbo.EstudioComplementario c
                          WHERE c.Id = e.EstudioComplementarioId AND c.Estado = 1))
    BEGIN
        SELECT @codigo = 400, @mensaje = 'Hay un estudio complementario que no existe o está inactivo.';
        RETURN;
    END

    IF @estudios_enviados = 1 AND EXISTS (SELECT 1 FROM @estudios WHERE Cantidad < 1 OR Cantidad > 32)
    BEGIN
        SELECT @codigo = 400, @mensaje = 'La cantidad de un estudio debe estar entre 1 y 32.';
        RETURN;
    END

    -- ---------- Mordida ----------
    IF @mordidas_enviadas = 1
    BEGIN
        UPDATE em SET em.Estado = 0
        FROM dbo.ExploracionMordida em
        WHERE em.ExploracionId = @exploracion_id
          AND em.Estado = 1
          AND NOT EXISTS (SELECT 1 FROM @mordidas m WHERE m.TipoMordidaId = em.TipoMordidaId);

        UPDATE em SET em.Estado = 1
        FROM dbo.ExploracionMordida em
        JOIN @mordidas m ON m.TipoMordidaId = em.TipoMordidaId
        WHERE em.ExploracionId = @exploracion_id
          AND em.Estado = 0;

        INSERT INTO dbo.ExploracionMordida (ExploracionId, TipoMordidaId)
        SELECT @exploracion_id, m.TipoMordidaId
        FROM @mordidas m
        WHERE NOT EXISTS (SELECT 1 FROM dbo.ExploracionMordida em
                          WHERE em.ExploracionId = @exploracion_id AND em.TipoMordidaId = m.TipoMordidaId);

        UPDATE dbo.exploracion_clinica
        SET tipo_mordida_id = (SELECT TOP 1 t.id
                               FROM dbo.ExploracionMordida em
                               JOIN dbo.tipo_mordida t ON t.id = em.TipoMordidaId
                               WHERE em.ExploracionId = @exploracion_id AND em.Estado = 1
                               ORDER BY ISNULL(t.Orden, 999), t.id)
        WHERE id = @exploracion_id;
    END
    ELSE IF @tipo_mordida_legado IS NOT NULL
    BEGIN
        UPDATE dbo.ExploracionMordida SET Estado = 1
        WHERE ExploracionId = @exploracion_id AND TipoMordidaId = @tipo_mordida_legado AND Estado = 0;

        IF NOT EXISTS (SELECT 1 FROM dbo.ExploracionMordida
                       WHERE ExploracionId = @exploracion_id AND TipoMordidaId = @tipo_mordida_legado)
            INSERT INTO dbo.ExploracionMordida (ExploracionId, TipoMordidaId)
            VALUES (@exploracion_id, @tipo_mordida_legado);
    END

    -- ---------- Estudios ----------
    IF @estudios_enviados = 1
    BEGIN
        UPDATE ee SET ee.Estado = 0
        FROM dbo.ExploracionEstudio ee
        WHERE ee.ExploracionId = @exploracion_id
          AND ee.Estado = 1
          AND NOT EXISTS (SELECT 1 FROM @estudios e WHERE e.EstudioComplementarioId = ee.EstudioComplementarioId);

        -- La cantidad solo cuenta en los estudios que la permiten (periapical).
        UPDATE ee
        SET ee.Estado    = 1,
            ee.EnClinica = e.EnClinica,
            ee.Cantidad  = CASE WHEN c.PermiteCantidad = 1 THEN e.Cantidad ELSE 1 END
        FROM dbo.ExploracionEstudio ee
        JOIN @estudios e ON e.EstudioComplementarioId = ee.EstudioComplementarioId
        JOIN dbo.EstudioComplementario c ON c.Id = e.EstudioComplementarioId
        WHERE ee.ExploracionId = @exploracion_id;

        INSERT INTO dbo.ExploracionEstudio (ExploracionId, EstudioComplementarioId, EnClinica, Cantidad)
        SELECT @exploracion_id, e.EstudioComplementarioId, e.EnClinica,
               CASE WHEN c.PermiteCantidad = 1 THEN e.Cantidad ELSE 1 END
        FROM @estudios e
        JOIN dbo.EstudioComplementario c ON c.Id = e.EstudioComplementarioId
        WHERE NOT EXISTS (SELECT 1 FROM dbo.ExploracionEstudio ee
                          WHERE ee.ExploracionId = @exploracion_id
                            AND ee.EstudioComplementarioId = e.EstudioComplementarioId);

        UPDATE ec
        SET requiere_escaneo = CASE WHEN EXISTS (
                    SELECT 1 FROM dbo.ExploracionEstudio ee
                    JOIN dbo.EstudioComplementario c ON c.Id = ee.EstudioComplementarioId
                    WHERE ee.ExploracionId = ec.id AND ee.Estado = 1 AND c.Nombre = 'Escaneo')
                THEN 1 ELSE 0 END,
            requiere_ateneo = CASE WHEN EXISTS (
                    SELECT 1 FROM dbo.ExploracionEstudio ee
                    JOIN dbo.EstudioComplementario c ON c.Id = ee.EstudioComplementarioId
                    WHERE ee.ExploracionId = ec.id AND ee.Estado = 1 AND c.Nombre = 'Ateneo')
                THEN 1 ELSE 0 END
        FROM dbo.exploracion_clinica ec
        WHERE ec.id = @exploracion_id;
    END
    ELSE
    BEGIN
        -- Frontend anterior a P19: si marcó "Requiere escaneo/ateneo", que
        -- también quede la marca (sin modalidad). No quita marcas.
        INSERT INTO dbo.ExploracionEstudio (ExploracionId, EstudioComplementarioId, EnClinica)
        SELECT ec.id, c.Id, NULL
        FROM dbo.exploracion_clinica ec
        JOIN dbo.EstudioComplementario c
          ON (c.Nombre = 'Escaneo' AND ec.requiere_escaneo = 1)
          OR (c.Nombre = 'Ateneo'  AND ec.requiere_ateneo = 1)
        WHERE ec.id = @exploracion_id
          AND NOT EXISTS (SELECT 1 FROM dbo.ExploracionEstudio ee
                          WHERE ee.ExploracionId = ec.id AND ee.EstudioComplementarioId = c.Id);

        UPDATE ee SET ee.Estado = 1
        FROM dbo.ExploracionEstudio ee
        JOIN dbo.EstudioComplementario c ON c.Id = ee.EstudioComplementarioId
        JOIN dbo.exploracion_clinica ec ON ec.id = ee.ExploracionId
        WHERE ee.ExploracionId = @exploracion_id
          AND ee.Estado = 0
          AND ((c.Nombre = 'Escaneo' AND ec.requiere_escaneo = 1)
            OR (c.Nombre = 'Ateneo'  AND ec.requiere_ateneo = 1));
    END
END;
