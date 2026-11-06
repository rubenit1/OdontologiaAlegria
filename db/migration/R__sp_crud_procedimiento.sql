CREATE OR ALTER PROCEDURE [dbo].[sp_crud_procedimiento]
    @opcion CHAR(1),
    @id INT = NULL,
    @nombre VARCHAR(255) = NULL,
    @descripcion VARCHAR(MAX) = NULL,
    @duracion_estimada_min INT = NULL,
    @estado BIT = NULL
AS
BEGIN
    SET NOCOUNT ON;

    BEGIN TRY
        IF @opcion = 'C'
        BEGIN

            IF EXISTS (SELECT 1 FROM procedimiento WHERE nombre = @nombre)
            BEGIN
                SELECT 'Error: Ya existe un procedimiento con ese nombre.' AS Mensaje, 500 AS Codigo;
                RETURN;
            END

            INSERT INTO procedimiento (nombre, descripcion, duracion_estimada_min, estado)
            VALUES (@nombre, @descripcion, @duracion_estimada_min, ISNULL(@estado, 1));

            SELECT 'Procedimiento creado correctamente.' AS Mensaje, 200 AS Codigo;
        END

        ELSE IF @opcion = 'R'
        BEGIN
            SELECT * FROM procedimiento WHERE estado = 1;
        END

        ELSE IF @opcion = 'I'
        BEGIN
            SELECT * FROM procedimiento WHERE id = @id;
        END

        ELSE IF @opcion = 'U'
        BEGIN
            IF NOT EXISTS (SELECT 1 FROM procedimiento WHERE id = @id)
            BEGIN
                 SELECT 'Error: No existe un procedimiento con ese ID.' AS Mensaje, 404 AS Codigo;
                 RETURN;
            END

            UPDATE procedimiento
            SET  
                nombre = ISNULL(@nombre, nombre),
                descripcion = ISNULL(@descripcion, descripcion),
                duracion_estimada_min = ISNULL(@duracion_estimada_min, duracion_estimada_min),
                estado = ISNULL(@estado, estado)
            WHERE id = @id;

            SELECT 'Procedimiento actualizado correctamente.' AS Mensaje, 200 AS Codigo;
        END

        ELSE IF @opcion = 'D'
        BEGIN
            IF NOT EXISTS (SELECT 1 FROM procedimiento WHERE id = @id)
            BEGIN
                 SELECT 'Error: No existe un procedimiento con ese ID.' AS Mensaje, 404 AS Codigo;
                 RETURN;
            END
            
            IF EXISTS (SELECT 1 FROM procedimiento WHERE id = @id AND estado = 0)
            BEGIN
                 SELECT 'Error: El procedimiento ya se encuentra inactivo.' AS Mensaje, 409 AS Codigo;
                 RETURN;
            END

            UPDATE procedimiento SET estado = 0 WHERE id = @id;
            SELECT 'Procedimiento desactivado correctamente.' AS Mensaje, 200 AS Codigo;
        END

    END TRY
    BEGIN CATCH
        SELECT 'Error interno: ' + ERROR_MESSAGE() AS Mensaje, 500 AS Codigo;
    END CATCH
END
