CREATE OR ALTER PROCEDURE [dbo].[sp_crud_sede]
    @opcion CHAR(1),
    @id INT = NULL,
    @nombre VARCHAR(255) = NULL,
    @direccion VARCHAR(255) = NULL,
    @estado BIT = NULL
AS
BEGIN
    SET NOCOUNT ON;

    BEGIN TRY
        IF @opcion = 'C'
        BEGIN
            
            IF EXISTS (SELECT 1 FROM sede WHERE nombre = @nombre)
            BEGIN
                SELECT 'Error: Ya existe una sede con ese nombre.' AS Mensaje, 500 AS Codigo;
                RETURN;
            END

            INSERT INTO sede (nombre, direccion, estado)
            VALUES (@nombre, @direccion, ISNULL(@estado, 1));

            SELECT 'Sede creada correctamente.' AS Mensaje, 200 AS Codigo;
        END

        ELSE IF @opcion = 'R'
        BEGIN
            SELECT * FROM sede WHERE estado = 1;
        END

        ELSE IF @opcion = 'I'
        BEGIN
            SELECT * FROM sede WHERE id = @id;
        END

        ELSE IF @opcion = 'U'
        BEGIN

            IF NOT EXISTS (SELECT 1 FROM sede WHERE id = @id)
            BEGIN
                 SELECT 'Error: No existe una sede con ese ID.' AS Mensaje, 404 AS Codigo;
                 RETURN;
            END

            UPDATE sede
            SET  
                nombre = ISNULL(@nombre, nombre),
                direccion = ISNULL(@direccion, direccion),
                estado = ISNULL(@estado, estado)
            WHERE id = @id;

            SELECT 'Sede actualizada correctamente.' AS Mensaje, 200 AS Codigo;
        END

        ELSE IF @opcion = 'D'
        BEGIN

            IF NOT EXISTS (SELECT 1 FROM sede WHERE id = @id)
            BEGIN
                 SELECT 'Error: No existe una sede con ese ID.' AS Mensaje, 404 AS Codigo;
                 RETURN;
            END
            
            IF EXISTS (SELECT 1 FROM sede WHERE id = @id AND estado = 0)
            BEGIN
                 SELECT 'Error: La sede ya se encuentra inactiva.' AS Mensaje, 409 AS Codigo;
                 RETURN;
            END

            UPDATE sede SET estado = 0 WHERE id = @id;
            SELECT 'Sede desactivada correctamente.' AS Mensaje, 200 AS Codigo;
        END

    END TRY
    BEGIN CATCH
        SELECT 'Error interno: ' + ERROR_MESSAGE() AS Mensaje, 500 AS Codigo;
    END CATCH
END
