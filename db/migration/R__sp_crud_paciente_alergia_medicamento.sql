CREATE OR ALTER PROCEDURE [dbo].[sp_crud_paciente_alergia_medicamento]
    @opcion CHAR(1),
    @paciente_id INT = NULL,
    @medicamento_id INT = NULL,
    @reaccion_observada TEXT = NULL,
    @estado BIT = 1
AS
BEGIN
    SET NOCOUNT ON;

    BEGIN TRY

        IF @opcion = 'C'
        BEGIN
            IF @paciente_id IS NULL OR @medicamento_id IS NULL
            BEGIN
                SELECT 'Error: paciente_id y medicamento_id son obligatorios para registrar la alergia.' AS Mensaje, 400 AS Codigo;
                RETURN;
            END
            
            -- Valida las llaves foraneas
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

            -- Previene alergias duplicados 
            IF EXISTS (SELECT 1 FROM dbo.paciente_alergia_medicamento WHERE paciente_id = @paciente_id AND medicamento_id = @medicamento_id AND estado = 1)
            BEGIN
                SELECT 'Advertencia: Esta alergia ya está registrada como activa. Usar opción U para actualizar la reacción.' AS Mensaje, 200 AS Codigo;
                RETURN;
            END

            -- INSERT con el nuevo campo 
            INSERT INTO dbo.paciente_alergia_medicamento (paciente_id, medicamento_id, reaccion_observada, estado)
            VALUES (@paciente_id, @medicamento_id, @reaccion_observada, ISNULL(@estado, 1));
            
            SELECT 'Alergia a medicamento registrada correctamente.' AS Mensaje, 200 AS codigo;
        END

        ELSE IF @opcion = 'R'
        BEGIN
            IF @paciente_id IS NULL
            BEGIN
                SELECT 'Error: paciente_id es requerido para listar las alergias.' AS Mensaje, 400 AS Codigo;
                RETURN;
            END
            
            SELECT
                pam.paciente_id,
                pam.medicamento_id,
                mc.nombre_generico AS nombre_medicamento,
				pam.reaccion_observada,
                pam.estado
            FROM dbo.paciente_alergia_medicamento pam
            INNER JOIN dbo.medicamento_catalogo mc ON pam.medicamento_id = mc.id
            WHERE pam.paciente_id = @paciente_id AND pam.estado = 1;
        END

        ELSE IF @opcion = 'U'
        BEGIN
            IF @paciente_id IS NULL OR @medicamento_id IS NULL
            BEGIN
                SELECT 'Error: paciente_id y medicamento_id son obligatorios para actualizar.' AS Mensaje, 400 AS Codigo;
                RETURN;
            END

            IF NOT EXISTS (SELECT 1 FROM dbo.paciente_alergia_medicamento WHERE paciente_id = @paciente_id AND medicamento_id = @medicamento_id)
            BEGIN
                SELECT 'Error: La alergia paciente-medicamento no existe.' AS Mensaje, 404 AS Codigo;
                RETURN;
            END

            UPDATE dbo.paciente_alergia_medicamento
            SET  
                reaccion_observada = ISNULL(@reaccion_observada, reaccion_observada),
                estado = ISNULL(@estado, estado)
            WHERE paciente_id = @paciente_id AND medicamento_id = @medicamento_id;

            SELECT 'Alergia a medicamento actualizada correctamente.' AS Mensaje, 200 AS Codigo;
        END

        ELSE IF @opcion = 'D'
        BEGIN
            IF @paciente_id IS NULL OR @medicamento_id IS NULL
            BEGIN
                SELECT 'Error: paciente_id y medicamento_id son obligatorios para desactivar.' AS Mensaje, 400 AS Codigo;
                RETURN;
            END
            
            IF NOT EXISTS (SELECT 1 FROM dbo.paciente_alergia_medicamento WHERE paciente_id = @paciente_id AND medicamento_id = @medicamento_id AND estado = 1)
            BEGIN
                SELECT 'Advertencia: La alergia no existe o ya está inactiva.' AS Mensaje, 404 AS Codigo;
                RETURN;
            END

            UPDATE dbo.paciente_alergia_medicamento
            SET estado = 0
            WHERE paciente_id = @paciente_id AND medicamento_id = @medicamento_id;

            SELECT 'Alergia a medicamento desactivada (eliminación lógica) correctamente.' AS Mensaje, 200 AS Codigo;;
        END
    END TRY
    BEGIN CATCH
        SELECT 'Error interno: ' + ERROR_MESSAGE() AS Mensaje, 500 AS Codigo;
    END CATCH
END
