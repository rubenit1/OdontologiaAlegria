-- Regla de comisión por tratamiento (columnas de tratamiento_catalogo).
-- R: lista tratamientos activos con su precio y su regla | U: actualiza solo la regla.
-- No toca el precio al paciente.
CREATE OR ALTER PROCEDURE dbo.sp_comision_tratamiento
    @opcion CHAR(1),                 -- R, U
    @id INT = NULL,
    @tipo_comision VARCHAR(20) = NULL,   -- PORCENTAJE | MONTO_FIJO
    @base_honorario DECIMAL(10,2) = NULL,
    @monto_doctor DECIMAL(10,2) = NULL,
    @monto_clinica DECIMAL(10,2) = NULL,
    @usuario_id INT = NULL
AS
BEGIN
    SET NOCOUNT ON;

    IF @opcion = 'R'
    BEGIN
        SELECT t.id AS Id, t.nombre AS Nombre, c.nombre AS CategoriaNombre, t.precio AS Precio,
               ISNULL(t.TipoComision, 'PORCENTAJE') AS TipoComision,
               t.BaseHonorario, t.MontoDoctor, t.MontoClinica
        FROM dbo.tratamiento_catalogo t
        LEFT JOIN dbo.categoria_tratamiento c ON c.id = t.categoria_id
        WHERE t.activo = 1
        ORDER BY c.nombre, t.nombre;
        RETURN;
    END

    IF @opcion = 'U'
    BEGIN
        IF NOT EXISTS (SELECT 1 FROM dbo.tratamiento_catalogo WHERE id = @id AND activo = 1)
        BEGIN SELECT 'El tratamiento no existe.' AS Mensaje, 404 AS Codigo; RETURN; END

        IF @tipo_comision NOT IN ('PORCENTAJE','MONTO_FIJO')
        BEGIN SELECT 'tipo_comision debe ser PORCENTAJE o MONTO_FIJO.' AS Mensaje, 400 AS Codigo; RETURN; END

        IF @tipo_comision = 'MONTO_FIJO' AND (@monto_doctor IS NULL OR @monto_doctor < 0)
        BEGIN SELECT 'El monto fijo del doctor es obligatorio.' AS Mensaje, 400 AS Codigo; RETURN; END

        IF @base_honorario < 0
        BEGIN SELECT 'La base no puede ser negativa.' AS Mensaje, 400 AS Codigo; RETURN; END

        UPDATE dbo.tratamiento_catalogo
           SET TipoComision  = @tipo_comision,
               BaseHonorario = CASE WHEN @tipo_comision = 'PORCENTAJE' THEN @base_honorario ELSE NULL END,
               MontoDoctor   = CASE WHEN @tipo_comision = 'MONTO_FIJO' THEN @monto_doctor  ELSE NULL END,
               MontoClinica  = CASE WHEN @tipo_comision = 'MONTO_FIJO' THEN @monto_clinica ELSE NULL END,
               fecha_modificacion = GETDATE(),
               modificado_por_usuario_id = @usuario_id
         WHERE id = @id;
        SELECT 'Regla de comisión actualizada.' AS Mensaje, 200 AS Codigo;
        RETURN;
    END

    SELECT 'Opción no válida.' AS Mensaje, 400 AS Codigo;
END
