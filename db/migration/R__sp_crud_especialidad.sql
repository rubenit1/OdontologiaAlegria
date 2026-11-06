CREATE OR ALTER PROCEDURE [dbo].[sp_crud_especialidad]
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
            IF EXISTS (SELECT 1 FROM especialidad WHERE nombre = @nombre)
            BEGIN
                SELECT 'Error: Ya existe una especialidad con ese nombre.' AS Mensaje, 500 AS Codigo;
                RETURN;
            END

            INSERT INTO especialidad (nombre, estado)
            VALUES (@nombre, ISNULL(@estado, 1));

            SELECT 'Especialidad creada correctamente.' AS Mensaje, 200 AS Codigo;
        END

        ELSE IF @opcion = 'R'
        BEGIN
            SELECT * FROM especialidad WHERE estado = 1;
        END

        ELSE IF @opcion = 'I'
        BEGIN
            SELECT * FROM especialidad WHERE id = @id;
        END

        ELSE IF @opcion = 'U'
        BEGIN
            IF NOT EXISTS (SELECT 1 FROM especialidad WHERE id = @id)
            BEGIN
                 SELECT 'Error: No existe una especialidad con ese ID.' AS Mensaje, 404 AS Codigo;
                 RETURN;
            END

            UPDATE especialidad
            SET  
                nombre = ISNULL(@nombre, nombre),
                estado = ISNULL(@estado, estado)
            WHERE id = @id;

            SELECT 'Especialidad actualizada correctamente.' AS Mensaje, 200 AS Codigo;
        END

        ELSE IF @opcion = 'D'
        BEGIN
            IF NOT EXISTS (SELECT 1 FROM especialidad WHERE id = @id)
            BEGIN
                 SELECT 'Error: No existe una especialidad con ese ID.' AS Mensaje, 404 AS Codigo;
                 RETURN;
            END
            
            IF EXISTS (SELECT 1 FROM especialidad WHERE id = @id AND estado = 0)
            BEGIN
                 SELECT 'Error: La especialidad ya se encuentra inactiva.' AS Mensaje, 409 AS Codigo;
                 RETURN;
            END

            UPDATE especialidad SET estado = 0 WHERE id = @id;
            SELECT 'Especialidad desactivada correctamente.' AS Mensaje, 200 AS Codigo;
        END

    END TRY
    BEGIN CATCH
        SELECT 'Error interno: ' + ERROR_MESSAGE() AS Mensaje, 500 AS Codigo;
    END CATCH
END
