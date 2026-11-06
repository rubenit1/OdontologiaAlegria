CREATE OR ALTER PROCEDURE [dbo].[sp_crud_historial_clinico]
    @opcion CHAR(1),
    @id INT = NULL,
    @cita_id INT = NULL,
    @paciente_id INT = NULL,
    @odontologo_id INT = NULL,
    @motivo_consulta VARCHAR(MAX) = NULL, 
    @diagnostico VARCHAR(MAX) = NULL,
    @observaciones VARCHAR(MAX) = NULL
AS
BEGIN
    SET NOCOUNT ON;

    BEGIN TRANSACTION
    BEGIN TRY
        
        IF @opcion = 'C'
        BEGIN
            IF @cita_id IS NULL OR @paciente_id IS NULL OR @odontologo_id IS NULL OR @motivo_consulta IS NULL OR @diagnostico IS NULL
            BEGIN
                SELECT 'Error: Las claves y los campos de texto obligatorios (motivo_consulta, diagnostico) no pueden ser nulos.' AS Mensaje, 400 AS Codigo;
                ROLLBACK TRANSACTION; RETURN;
            END
            
            INSERT INTO dbo.historial_clinico (cita_id, paciente_id, odontologo_id, motivo_consulta, diagnostico, observaciones, fecha_creacion)
            VALUES (@cita_id, @paciente_id, @odontologo_id, @motivo_consulta, @diagnostico, @observaciones, GETDATE());

            SELECT 'Historial Clínico registrado correctamente.' AS Mensaje, 201 AS Codigo;
        END

        ELSE IF @opcion = 'R'
        BEGIN
            SELECT
                hc.id, 
                hc.cita_id, c.fecha_hora_inicio AS fecha_cita, 
                hc.paciente_id, p.nombre AS nombre_paciente, 
                hc.odontologo_id, o.nombre AS nombre_odontologo, 
                hc.motivo_consulta,
                hc.diagnostico,
                hc.observaciones,
                hc.fecha_creacion
            FROM dbo.historial_clinico hc
            LEFT JOIN dbo.cita c ON hc.cita_id = c.id
            LEFT JOIN dbo.paciente p ON hc.paciente_id = p.id
            LEFT JOIN dbo.odontologo o ON hc.odontologo_id = o.id
            WHERE (@id IS NULL OR hc.id = @id)
                AND (@paciente_id IS NULL OR hc.paciente_id = @paciente_id)
                AND (@cita_id IS NULL OR hc.cita_id = @cita_id)
            ORDER BY hc.fecha_creacion DESC;
        END

        ELSE IF @opcion = 'U'
        BEGIN
            IF @id IS NULL 
            BEGIN
                SELECT 'Error: El ID del historial es obligatorio para actualizar.' AS Mensaje, 400 AS Codigo;
                ROLLBACK TRANSACTION; RETURN;
            END

            IF NOT EXISTS (SELECT 1 FROM dbo.historial_clinico WHERE id = @id)
            BEGIN
                SELECT 'Error: El registro de historial clínico no existe.' AS Mensaje, 404 AS Codigo;
                ROLLBACK TRANSACTION; RETURN;
            END

            UPDATE dbo.historial_clinico
            SET  
                motivo_consulta = ISNULL(@motivo_consulta, motivo_consulta),
                diagnostico = ISNULL(@diagnostico, diagnostico),
                observaciones = ISNULL(@observaciones, observaciones)
            WHERE id = @id;

            SELECT 'Historial Clínico actualizado correctamente. (Nota: La auditoría de cambios debe hacerse en la capa de aplicación o mediante triggers).' AS Mensaje, 204 AS Codigo;
        END

    --    ELSE IF @opcion = 'D'
    --    BEGIN
    --        SELECT 'Advertencia: El borrado de registros de historial clínico no está permitido por integridad de datos. Se recomienda anular la cita asociada si es necesario.' AS Mensaje, 403 AS Codigo;
    --        ROLLBACK TRANSACTION; RETURN;
    --    END

    COMMIT TRANSACTION;
    END TRY
    BEGIN CATCH
        IF @@TRANCOUNT > 0
            ROLLBACK TRANSACTION;

        SELECT 'Error interno: ' + ERROR_MESSAGE() AS Mensaje, 500 AS Codigo;
    END CATCH
END
