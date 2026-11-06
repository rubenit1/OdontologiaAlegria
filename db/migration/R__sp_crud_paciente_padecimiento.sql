CREATE OR ALTER PROCEDURE [dbo].[sp_crud_paciente_padecimiento]
    @opcion CHAR(1),
    @paciente_id INT = NULL,
    @padecimiento_id INT = NULL,
    @observacion TEXT = NULL,
    @estado BIT = 1
AS
BEGIN
    SET NOCOUNT ON;

    BEGIN TRY

        IF @opcion = 'C'
        BEGIN
            IF @paciente_id IS NULL OR @padecimiento_id IS NULL
            BEGIN
                SELECT 'Error: paciente_id y padecimiento_id son obligatorios para registrar.' AS Mensaje, 400 AS Codigo;
                RETURN;
            END
            
            -- Valida las llaves foranerasd
            IF NOT EXISTS (SELECT 1 FROM dbo.paciente WHERE id = @paciente_id)
            BEGIN
                SELECT 'Error: El paciente asociado no existe.' AS Mensaje, 404 AS Codigo;
                RETURN;
            END
            IF NOT EXISTS (SELECT 1 FROM dbo.padecimiento_catalogo WHERE id = @padecimiento_id)
            BEGIN
                SELECT 'Error: El padecimiento no existe en el catálogo.' AS Mensaje, 404 AS Codigo;
                RETURN;
            END

            -- Previene padecimientos duplicados duplicados 
            IF EXISTS (SELECT 1 FROM dbo.paciente_padecimiento WHERE paciente_id = @paciente_id AND padecimiento_id = @padecimiento_id AND estado = 1)
            BEGIN
                SELECT 'Advertencia: Este padecimiento ya está registrado como activo. Usar opción U para actualizar la observación.' AS Mensaje, 200 AS Codigo;
                RETURN;
            END

            INSERT INTO dbo.paciente_padecimiento (paciente_id, padecimiento_id, observacion, estado)
            VALUES (@paciente_id, @padecimiento_id, @observacion, ISNULL(@estado, 1));
            
            SELECT 'Padecimiento registrado correctamente.' AS Mensaje, 200 AS Codigo;
        END

        ELSE IF @opcion = 'R'
        BEGIN
            IF @paciente_id IS NULL
            BEGIN
                SELECT 'Error: paciente_id es requerido para listar los padecimientos.' AS Mensaje, 400 AS Codigo;
                RETURN;
            END
            
            SELECT
                pp.paciente_id,
                pp.padecimiento_id,
                pc.nombre AS nombre_padecimiento, 
                pp.observacion,
                pp.estado
            FROM dbo.paciente_padecimiento pp
            INNER JOIN dbo.padecimiento_catalogo pc ON pp.padecimiento_id = pc.id
            WHERE pp.paciente_id = @paciente_id AND pp.estado = 1;
        END

        ELSE IF @opcion = 'U'
        BEGIN
            IF @paciente_id IS NULL OR @padecimiento_id IS NULL
            BEGIN
                SELECT 'Error: paciente_id y padecimiento_id son obligatorios para actualizar.' AS Mensaje, 400 AS Codigo;
                RETURN;
            END

            IF NOT EXISTS (SELECT 1 FROM dbo.paciente_padecimiento WHERE paciente_id = @paciente_id AND padecimiento_id = @padecimiento_id)
            BEGIN
                SELECT 'Error: El padecimiento paciente-catálogo no existe.' AS Mensaje, 404 AS Codigo;
                RETURN;
            END

            UPDATE dbo.paciente_padecimiento
            SET  
                observacion = ISNULL(@observacion, observacion),
                estado = ISNULL(@estado, estado) -- Permite actualizar el estado
            WHERE paciente_id = @paciente_id AND padecimiento_id = @padecimiento_id;

            SELECT 'Padecimiento del paciente actualizado correctamente.' AS Mensaje, 200 AS Codigo;
        END

        ELSE IF @opcion = 'D'
        BEGIN
            IF @paciente_id IS NULL OR @padecimiento_id IS NULL
            BEGIN
                SELECT 'Error: paciente_id y padecimiento_id son obligatorios para desactivar.' AS Mensaje, 400 AS Codigo;
                RETURN;
            END
            
            IF NOT EXISTS (SELECT 1 FROM dbo.paciente_padecimiento WHERE paciente_id = @paciente_id AND padecimiento_id = @padecimiento_id AND estado = 1)
            BEGIN
                SELECT 'Advertencia: El padecimiento no existe o ya está inactivo.' AS Mensaje, 404 AS Codigo;
                RETURN;
            END

            UPDATE dbo.paciente_padecimiento
            SET estado = 0
            WHERE paciente_id = @paciente_id AND padecimiento_id = @padecimiento_id;

            SELECT 'Padecimiento desactivado (eliminación lógica) correctamente.' AS Mensaje, 200 AS Codigo;
        END
        
    END TRY
    BEGIN CATCH
        SELECT 'Error interno: ' + ERROR_MESSAGE() AS Mensaje, 500 AS Codigo;
    END CATCH
END
