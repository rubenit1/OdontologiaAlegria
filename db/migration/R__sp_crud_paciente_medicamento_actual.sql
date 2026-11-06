CREATE OR ALTER PROCEDURE [dbo].[sp_crud_paciente_medicamento_actual]
    @opcion CHAR(1),
    @paciente_id INT = NULL,
    @medicamento_id INT = NULL,
    @dosis VARCHAR(255) = NULL,
    @frecuencia VARCHAR(255) = NULL,
    @estado BIT = 1
AS
BEGIN
    SET NOCOUNT ON;

    BEGIN TRY

        IF @opcion = 'C'
        BEGIN
            IF @paciente_id IS NULL OR @medicamento_id IS NULL
            BEGIN
                SELECT 'Error: paciente_id y medicamento_id son obligatorios para registrar.' AS Mensaje, 400 AS Codigo;
                RETURN;
            END
            
            -- Valida llaves
            IF NOT EXISTS (SELECT 1 FROM dbo.paciente WHERE id = @paciente_id)
            BEGIN
                SELECT 'Error: El paciente asociado no existe.' AS Mensaje, 404 AS Codigo;
                RETURN;
            END
            IF NOT EXISTS (SELECT 1 FROM dbo.medicamento_catalogo WHERE id = @medicamento_id)
            BEGIN
                SELECT 'Error: El medicamento no existe en el catálogo.' AS Mensaje, 404 AS Codigo;
                RETURN;
            END

            -- Preveniene duplñicados
            IF EXISTS (SELECT 1 FROM dbo.paciente_medicamento_actual WHERE paciente_id = @paciente_id AND medicamento_id = @medicamento_id AND estado = 1)
            BEGIN
                SELECT 'Advertencia: Este medicamento ya está registrado como activo. Usar opción U para actualizar dosis/frecuencia.' AS Mensaje, 200 AS Codigo;
                RETURN;
            END

            INSERT INTO dbo.paciente_medicamento_actual (paciente_id, medicamento_id, dosis, frecuencia, estado)
            VALUES (@paciente_id, @medicamento_id, @dosis, @frecuencia, ISNULL(@estado, 1));
            
            SELECT 'Medicamento actual registrado correctamente.' AS Mensaje, 200 AS Codigo;
        END

        ELSE IF @opcion = 'R'
        BEGIN
            IF @paciente_id IS NULL
            BEGIN
                SELECT 'Error: paciente_id es requerido para listar los medicamentos.' AS Mensaje, 400 AS Codigo;
                RETURN;
            END
            
            SELECT
                pma.paciente_id,
                pma.medicamento_id,
                mc.nombre_generico AS nombre_medicamento, 
                pma.dosis,
                pma.frecuencia,
                pma.estado
            FROM dbo.paciente_medicamento_actual pma
            INNER JOIN dbo.medicamento_catalogo mc ON pma.medicamento_id = mc.id
            WHERE pma.paciente_id = @paciente_id AND pma.estado = 1; 
        END

        ELSE IF @opcion = 'U'
        BEGIN
            IF @paciente_id IS NULL OR @medicamento_id IS NULL
            BEGIN
                SELECT 'Error: paciente_id y medicamento_id son obligatorios para actualizar.' AS Mensaje, 400 AS Codigo;
                RETURN;
            END

            IF NOT EXISTS (SELECT 1 FROM dbo.paciente_medicamento_actual WHERE paciente_id = @paciente_id AND medicamento_id = @medicamento_id)
            BEGIN
                SELECT 'Error: El medicamento paciente-catálogo no existe.' AS Mensaje, 404 AS Codigo;
                RETURN;
            END

            UPDATE dbo.paciente_medicamento_actual
            SET  
                dosis = ISNULL(@dosis, dosis),
                frecuencia = ISNULL(@frecuencia, frecuencia),
                estado = ISNULL(@estado, estado)
            WHERE paciente_id = @paciente_id AND medicamento_id = @medicamento_id;

            SELECT 'Medicamento actual del paciente actualizado correctamente.' AS Mensaje, 200 AS Codigo;
        END

        ELSE IF @opcion = 'D'
        BEGIN
            IF @paciente_id IS NULL OR @medicamento_id IS NULL
            BEGIN
                SELECT 'Error: paciente_id y medicamento_id son obligatorios para desactivar.' AS Mensaje, 400 AS Codigo;
                RETURN;
            END
            
            IF NOT EXISTS (SELECT 1 FROM dbo.paciente_medicamento_actual WHERE paciente_id = @paciente_id AND medicamento_id = @medicamento_id AND estado = 1)
            BEGIN
                SELECT 'Advertencia: El medicamento actual no existe o ya está inactivo.' AS Mensaje, 404 AS Codigo;
                RETURN;
            END

            UPDATE dbo.paciente_medicamento_actual
            SET estado = 0
            WHERE paciente_id = @paciente_id AND medicamento_id = @medicamento_id;

            SELECT 'Medicamento actual desactivado (eliminación lógica) correctamente.' AS Mensaje, 200 AS Codigo;
        END
        
    END TRY
    BEGIN CATCH
        SELECT 'Error interno: ' + ERROR_MESSAGE() AS Mensaje, 500 AS Codigo;
    END CATCH
END
