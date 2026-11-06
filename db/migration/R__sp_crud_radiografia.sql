CREATE OR ALTER PROCEDURE sp_crud_radiografia
    @opcion CHAR(1),
    @id INT = NULL,
    @exploracion_id INT = NULL,
    @categoria VARCHAR(20) = NULL,
    @blob_name VARCHAR(500) = NULL,
    @observaciones NVARCHAR(MAX) = NULL,
    @dientes_incluidos VARCHAR(100) = NULL,
    @creado_por_usuario_id INT = NULL
AS
BEGIN
    SET NOCOUNT ON;

    -- ====================================
    -- C = CREATE (Crear radiografía)
    -- ====================================
    IF @opcion = 'C'
    BEGIN
        -- Validar que la exploración existe
        IF NOT EXISTS (SELECT 1 FROM exploracion_clinica WHERE id = @exploracion_id)
        BEGIN
            SELECT 'La exploración clínica no existe' AS Mensaje, 404 AS Codigo, NULL AS id;
            RETURN;
        END

        -- Validar categoría
        IF @categoria NOT IN ('Maxilar', 'Mandibula')
        BEGIN
            SELECT 'Categoría inválida. Valores permitidos: Maxilar, Mandibula' AS Mensaje, 400 AS Codigo, NULL AS id;
            RETURN;
        END

        -- Insertar radiografía
        INSERT INTO radiografia (
            exploracion_id,
            categoria,
            blob_name,
            observaciones,
            dientes_incluidos,
            fecha,
            creado_por_usuario_id,
            fecha_creacion,
            estado
        )
        VALUES (
            @exploracion_id,
            @categoria,
            @blob_name,
            @observaciones,
            @dientes_incluidos,
            GETDATE(),
            @creado_por_usuario_id,
            SYSUTCDATETIME(),
            1
        );

        SELECT
            'Radiografía creada exitosamente' AS Mensaje,
            201 AS Codigo,
            SCOPE_IDENTITY() AS id;
    END

    -- ====================================
    -- R = READ (Listar por exploración)
    -- ====================================
    ELSE IF @opcion = 'R'
    BEGIN
        SELECT
            r.id AS Id,
            r.exploracion_id AS ExploracionId,
            r.categoria AS Categoria,
            r.blob_name AS BlobName,
            r.observaciones AS Observaciones,
            r.dientes_incluidos AS DientesIncluidos,
            r.fecha AS Fecha,
            r.creado_por_usuario_id AS CreadoPorUsuarioId,
            r.fecha_creacion AS FechaCreacion,
            r.estado AS Estado
        FROM radiografia r
        WHERE r.exploracion_id = @exploracion_id
          AND r.estado = 1
        ORDER BY r.categoria, r.fecha DESC;
    END

    -- ====================================
    -- I = INDIVIDUAL (Obtener por ID)
    -- ====================================
    ELSE IF @opcion = 'I'
    BEGIN
        SELECT
            r.id AS Id,
            r.exploracion_id AS ExploracionId,
            r.categoria AS Categoria,
            r.blob_name AS BlobName,
            r.observaciones AS Observaciones,
            r.dientes_incluidos AS DientesIncluidos,
            r.fecha AS Fecha,
            r.creado_por_usuario_id AS CreadoPorUsuarioId,
            r.fecha_creacion AS FechaCreacion,
            r.estado AS Estado
        FROM radiografia r
        WHERE r.id = @id;
    END

    -- ====================================
    -- U = UPDATE (Actualizar)
    -- ====================================
    ELSE IF @opcion = 'U'
    BEGIN
        IF NOT EXISTS (SELECT 1 FROM radiografia WHERE id = @id AND estado = 1)
        BEGIN
            SELECT 'Radiografía no encontrada o ya desactivada' AS Mensaje, 404 AS Codigo;
            RETURN;
        END

        UPDATE radiografia
        SET
            categoria = ISNULL(@categoria, categoria),
            blob_name = ISNULL(@blob_name, blob_name),
            observaciones = ISNULL(@observaciones, observaciones),
            dientes_incluidos = ISNULL(@dientes_incluidos, dientes_incluidos)
        WHERE id = @id AND estado = 1;

        SELECT 'Radiografía actualizada correctamente' AS Mensaje, 200 AS Codigo;
    END

    -- ====================================
    -- D = DELETE (Soft delete)
    -- ====================================
    ELSE IF @opcion = 'D'
    BEGIN
        IF NOT EXISTS (SELECT 1 FROM radiografia WHERE id = @id AND estado = 1)
        BEGIN
            SELECT 'Radiografía no encontrada o ya desactivada' AS Mensaje, 404 AS Codigo;
            RETURN;
        END

        UPDATE radiografia
        SET estado = 0
        WHERE id = @id;

        SELECT 'Radiografía desactivada correctamente' AS Mensaje, 200 AS Codigo;
    END
END
