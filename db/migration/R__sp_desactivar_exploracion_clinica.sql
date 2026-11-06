CREATE OR ALTER PROCEDURE sp_desactivar_exploracion_clinica
    @exploracion_id INT,
    @usuario_modificacion_id INT
AS
BEGIN
    SET NOCOUNT ON;
    BEGIN TRANSACTION;
    BEGIN TRY

        -- Desactivar tablas dependientes (Soft Delete)
        UPDATE radiografia SET estado = 0 WHERE exploracion_id = @exploracion_id;
        
        UPDATE ots
        SET ots.estado = 0
        FROM odontograma_tratamiento_sugerido ots
        JOIN odontograma o ON ots.odontograma_id = o.id
        WHERE o.exploracion_id = @exploracion_id;

        UPDATE odontograma
        SET estado = 0,
            modificado_por_usuario_id = @usuario_modificacion_id,
            fecha_modificacion = GETDATE()
        WHERE exploracion_id = @exploracion_id;

        -- Desactivar el maestro
        UPDATE exploracion_clinica
        SET estado = 0,
            modificado_por_usuario_id = @usuario_modificacion_id,
            fecha_modificacion = GETDATE()
        WHERE id = @exploracion_id;

        COMMIT TRANSACTION;
        SELECT 'Exploración desactivada correctamente.' AS Mensaje, 200 AS Codigo;

    END TRY
    BEGIN CATCH
        ROLLBACK TRANSACTION;
        SELECT 'Error: ' + ERROR_MESSAGE() AS Mensaje, 500 AS Codigo;
    END CATCH
END;
