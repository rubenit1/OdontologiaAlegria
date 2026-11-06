CREATE OR ALTER PROCEDURE [dbo].[sp_guardar_pieza_odontograma]
    @exploracion_id INT,
    @pieza_dental_id INT,
    @usuario_id INT,
    @observaciones VARCHAR(MAX) = NULL,
    @hallazgos_data dbo.HallazgoTableType READONLY,
    @tratamientos_data dbo.TratamientoSugeridoTableType READONLY
AS
BEGIN
    SET NOCOUNT ON;
    BEGIN TRANSACTION;
    BEGIN TRY
        
        DECLARE @odontograma_id INT;

        -- 1. Upsert en la tabla principal Odontograma
        IF EXISTS (SELECT 1 FROM odontograma WHERE exploracion_id = @exploracion_id AND pieza_dental_id = @pieza_dental_id)
        BEGIN
            UPDATE odontograma 
            SET observaciones = @observaciones,
                modificado_por_usuario_id = @usuario_id,
                fecha_modificacion = GETDATE(),
                estado = 1
            WHERE exploracion_id = @exploracion_id AND pieza_dental_id = @pieza_dental_id;

            SELECT @odontograma_id = id FROM odontograma 
            WHERE exploracion_id = @exploracion_id AND pieza_dental_id = @pieza_dental_id;
        END
        ELSE
        BEGIN
            INSERT INTO odontograma (exploracion_id, pieza_dental_id, observaciones, creado_por_usuario_id, fecha_creacion, estado)
            VALUES (@exploracion_id, @pieza_dental_id, @observaciones, @usuario_id, GETDATE(), 1);
            
            SET @odontograma_id = SCOPE_IDENTITY();
        END

        -- 2. Sincronizar Hallazgos con Superficies (Limpiar e Insertar)
        DELETE FROM odontograma_hallazgo WHERE odontograma_id = @odontograma_id;
        INSERT INTO odontograma_hallazgo (odontograma_id, hallazgo_id, superficie_id)
        SELECT @odontograma_id, hallazgo_id, superficie_id FROM @hallazgos_data;

        -- 3. Sincronizar Tratamientos
        DELETE FROM odontograma_tratamiento_sugerido WHERE odontograma_id = @odontograma_id;
        INSERT INTO odontograma_tratamiento_sugerido (odontograma_id, tratamiento_catalogo_id, prioridad, notas)
        SELECT @odontograma_id, tratamiento_catalogo_id, prioridad, notas FROM @tratamientos_data;

        -- 4. Sincronizar la tabla de superficies general (para reportes legacy)
        DELETE FROM odontograma_superficie WHERE odontograma_id = @odontograma_id;
        INSERT INTO odontograma_superficie (odontograma_id, superficie_dental_id)
        SELECT DISTINCT @odontograma_id, superficie_id 
        FROM @hallazgos_data 
        WHERE superficie_id IS NOT NULL;

        COMMIT TRANSACTION;
        SELECT 'Pieza dental guardada correctamente con detalle de superficies.' AS Mensaje, 200 AS Codigo, @odontograma_id AS Id;

    END TRY
    BEGIN CATCH
        ROLLBACK TRANSACTION;
        SELECT 'Error: ' + ERROR_MESSAGE() AS Mensaje, 500 AS Codigo;
    END CATCH
END;
