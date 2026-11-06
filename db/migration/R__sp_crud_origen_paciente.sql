CREATE OR ALTER PROCEDURE [dbo].[sp_crud_origen_paciente]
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
            IF EXISTS (SELECT 1 FROM origen_paciente WHERE nombre = @nombre)
            BEGIN
                SELECT 'Error: Ya existe un origen de paciente con ese nombre.' AS Mensaje, 500 AS Codigo;
                RETURN;
            END

            INSERT INTO origen_paciente (nombre, estado)
            VALUES (@nombre, ISNULL(@estado, 1));

            SELECT 'Origen de paciente creado correctamente.' AS Mensaje, 200 AS Codigo;
        END

        ELSE IF @opcion = 'R'
        BEGIN
            SELECT * FROM origen_paciente WHERE estado = 1;
        END

        ELSE IF @opcion = 'I'
        BEGIN
            SELECT * FROM origen_paciente WHERE id = @id;
        END

        ELSE IF @opcion = 'U'
        BEGIN

            IF NOT EXISTS (SELECT 1 FROM origen_paciente WHERE id = @id)
            BEGIN
                 SELECT 'Error: No existe un origen de paciente con ese ID.' AS Mensaje, 404 AS Codigo;
                 RETURN;
            END

            UPDATE origen_paciente
            SET  
                nombre = ISNULL(@nombre, nombre),
                estado = ISNULL(@estado, estado)
            WHERE id = @id;

            SELECT 'Origen de paciente actualizado correctamente.' AS Mensaje, 200 AS Codigo;
        END

        ELSE IF @opcion = 'D'
        BEGIN

            IF NOT EXISTS (SELECT 1 FROM origen_paciente WHERE id = @id)
            BEGIN
                 SELECT 'Error: No existe un origen de paciente con ese ID.' AS Mensaje, 404 AS Codigo;
                 RETURN;
            END
            
            IF EXISTS (SELECT 1 FROM origen_paciente WHERE id = @id AND estado = 0)
            BEGIN
                 SELECT 'Error: El origen de paciente ya se encuentra inactivo.' AS Mensaje, 409 AS Codigo;
                 RETURN;
            END

            UPDATE origen_paciente SET estado = 0 WHERE id = @id;
            SELECT 'Origen de paciente desactivado correctamente.' AS Mensaje, 200 AS Codigo;
        END

    END TRY
    BEGIN CATCH
        SELECT 'Error interno: ' + ERROR_MESSAGE() AS Mensaje, 500 AS Codigo;
    END CATCH
END
