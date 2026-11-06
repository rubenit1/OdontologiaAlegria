CREATE OR ALTER PROCEDURE sp_crud_acompanante
    @opcion CHAR(1),
    @id INT = NULL,
    @paciente_id INT = NULL,
    @nombre VARCHAR(255) = NULL,
    @parentesco VARCHAR(255) = NULL,
    @es_habitual BIT = NULL,
    @estado BIT = NULL 
AS
BEGIN
    SET NOCOUNT ON;

    BEGIN TRANSACTION
    BEGIN TRY
        

        IF @opcion = 'C'
        BEGIN
            IF @paciente_id IS NULL OR @nombre IS NULL
            BEGIN
                SELECT 'Error: El ID del paciente y el nombre del acompañante son obligatorios.' AS Mensaje, 400 AS Codigo;
                ROLLBACK TRANSACTION; RETURN;
            END
            
            INSERT INTO dbo.acompanante (paciente_id, nombre, parentesco, es_habitual, estado)
            VALUES (@paciente_id, @nombre, @parentesco, ISNULL(@es_habitual, 0), ISNULL(@estado, 1));

            SELECT 'Acompañante registrado correctamente.' AS Mensaje, 201 AS Codigo;
        END

        ELSE IF @opcion = 'R'
        BEGIN

            IF @estado IS NULL AND @id IS NULL AND @paciente_id IS NULL
            BEGIN
                SET @estado = 1; 
            END

            SELECT
                a.id, 
                a.paciente_id, p.nombre AS nombre_paciente,
                a.nombre,
                a.parentesco,
                a.es_habitual,
                a.estado,
                CASE a.estado WHEN 1 THEN 'Activo' ELSE 'Inactivo/Borrado' END AS estado_descripcion
            FROM dbo.acompanante a
            LEFT JOIN dbo.paciente p ON a.paciente_id = p.id
            WHERE (@id IS NULL OR a.id = @id)
                AND (@paciente_id IS NULL OR a.paciente_id = @paciente_id)
                AND (@estado IS NULL OR a.estado = @estado);
        END

        ELSE IF @opcion = 'U'
        BEGIN
            IF @id IS NULL 
            BEGIN
                SELECT 'Error: El ID del Acompañante es obligatorio para actualizar.' AS Mensaje, 400 AS Codigo;
                ROLLBACK TRANSACTION; RETURN;
            END

            IF NOT EXISTS (SELECT 1 FROM dbo.acompanante WHERE id = @id)
            BEGIN
                SELECT 'Error: El Acompañante no existe.' AS Mensaje, 404 AS Codigo;
                ROLLBACK TRANSACTION; RETURN;
            END

            UPDATE dbo.acompanante
            SET  
                paciente_id = ISNULL(@paciente_id, paciente_id),
                nombre = ISNULL(@nombre, nombre),
                parentesco = ISNULL(@parentesco, parentesco),
                es_habitual = ISNULL(@es_habitual, es_habitual),
                estado = ISNULL(@estado, estado)
            WHERE id = @id;

            SELECT 'Acompañante actualizado correctamente.' AS Mensaje, 204 AS Codigo;
        END

        ELSE IF @opcion = 'D'
        BEGIN
            IF @id IS NULL 
            BEGIN
                SELECT 'Error: El ID del Acompañante es obligatorio para anular.' AS Mensaje, 400 AS Codigo;
                ROLLBACK TRANSACTION; RETURN;
            END

            UPDATE dbo.acompanante
            SET estado = 0 -- Borrado Lógico (0)
            WHERE id = @id AND estado = 1; -- Solo si estaba activo (1)

            IF @@ROWCOUNT = 0
            BEGIN
                IF EXISTS (SELECT 1 FROM dbo.acompanante WHERE id = @id AND estado = 0)
                BEGIN
                    SELECT 'Advertencia: El acompañante ya estaba inactivo.' AS Mensaje, 404 AS Codigo;
                END
                ELSE
                BEGIN
                    SELECT 'Error: El Acompañante con el ID especificado no existe.' AS Mensaje, 404 AS Codigo;
                    ROLLBACK TRANSACTION; RETURN;
                END
            END

            SELECT 'Acompañante marcado como eliminado lógicamente (Estado: 0).' AS Mensaje, 204 AS Codigo;
        END

        COMMIT TRANSACTION;
    END TRY
    BEGIN CATCH
        IF @@TRANCOUNT > 0
            ROLLBACK TRANSACTION;

        SELECT 'Error interno: ' + ERROR_MESSAGE() AS Mensaje, 500 AS Codigo;
    END CATCH
END
