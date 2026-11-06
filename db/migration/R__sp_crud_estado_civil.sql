CREATE OR ALTER PROCEDURE [dbo].[sp_crud_estado_civil]
    @opcion CHAR(1),
    @id INT = NULL,
    @nombre VARCHAR(255) = NULL,
    @estado BIT = NULL
AS
BEGIN
    SET NOCOUNT ON;

    BEGIN TRY
        IF @opcion = 'C'
        BEGIN
            IF EXISTS (SELECT 1 FROM estado_civil WHERE nombre = @nombre)
            BEGIN
                SELECT 'Error: Ya existe un estado civil con ese nombre.' AS Mensaje, 500 AS Codigo;
                RETURN;
            END

            INSERT INTO estado_civil (nombre, estado)
            VALUES (@nombre, ISNULL(@estado, 1));

            SELECT 'Estado civil creado correctamente.' AS Mensaje, 200 AS Codigo;
        END

        ELSE IF @opcion = 'R'
        BEGIN
            SELECT * FROM estado_civil WHERE estado = 1;
        END

        ELSE IF @opcion = 'I'
        BEGIN
            SELECT * FROM estado_civil WHERE id = @id;
        END

        ELSE IF @opcion = 'U'
        BEGIN
            IF NOT EXISTS (SELECT 1 FROM estado_civil WHERE id = @id)
            BEGIN
                 SELECT 'Error: No existe un estado civil con ese ID.' AS Mensaje, 404 AS Codigo;
                 RETURN;
            END

            UPDATE estado_civil
            SET  
                nombre = ISNULL(@nombre, nombre),
                estado = ISNULL(@estado, estado)
            WHERE id = @id;

            SELECT 'Estado civil actualizado correctamente.' AS Mensaje, 200 AS Codigo;
        END

        ELSE IF @opcion = 'D'
        BEGIN
            IF NOT EXISTS (SELECT 1 FROM estado_civil WHERE id = @id)
            BEGIN
                 SELECT 'Error: No existe un estado civil con ese ID.' AS Mensaje, 404 AS Codigo;
                 RETURN;
            END
            
            IF EXISTS (SELECT 1 FROM estado_civil WHERE id = @id AND estado = 0)
            BEGIN
                 SELECT 'Error: El estado civil ya se encuentra inactivo.' AS Mensaje, 409 AS Codigo;
                 RETURN;
            END

            UPDATE estado_civil SET estado = 0 WHERE id = @id;
            SELECT 'Estado civil desactivado correctamente.' AS Mensaje, 200 AS Codigo;
        END

    END TRY
    BEGIN CATCH
        SELECT 'Error interno: ' + ERROR_MESSAGE() AS Mensaje, 500 AS Codigo;
    END CATCH
END
