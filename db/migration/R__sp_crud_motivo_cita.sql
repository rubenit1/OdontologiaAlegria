CREATE OR ALTER PROCEDURE [dbo].[sp_crud_motivo_cita]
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
            IF EXISTS (SELECT 1 FROM motivo_cita WHERE nombre = @nombre)
            BEGIN
                SELECT 'Error: Ya existe un motivo de cita con ese nombre.' AS Mensaje, 500 AS Codigo;
                RETURN;
            END

            INSERT INTO motivo_cita (nombre, estado)
            VALUES (@nombre, ISNULL(@estado, 1));

            SELECT 'Motivo de cita creado correctamente.' AS Mensaje, 200 AS Codigo;
        END

        ELSE IF @opcion = 'R'
        BEGIN
            SELECT * FROM motivo_cita WHERE estado = 1;
        END

        ELSE IF @opcion = 'I'
        BEGIN
            SELECT * FROM motivo_cita WHERE id = @id;
        END

        ELSE IF @opcion = 'U'
        BEGIN
            IF NOT EXISTS (SELECT 1 FROM motivo_cita WHERE id = @id)
            BEGIN
                 SELECT 'Error: No existe un motivo de cita con ese ID.' AS Mensaje, 404 AS Codigo;
                 RETURN;
            END

            UPDATE motivo_cita
            SET  
                nombre = ISNULL(@nombre, nombre),
                estado = ISNULL(@estado, estado)
            WHERE id = @id;

            SELECT 'Motivo de cita actualizado correctamente.' AS Mensaje, 200 AS Codigo;
        END

        ELSE IF @opcion = 'D'
        BEGIN
            IF NOT EXISTS (SELECT 1 FROM motivo_cita WHERE id = @id)
            BEGIN
                 SELECT 'Error: No existe un motivo de cita con ese ID.' AS Mensaje, 404 AS Codigo;
                 RETURN;
            END
            
            IF EXISTS (SELECT 1 FROM motivo_cita WHERE id = @id AND estado = 0)
            BEGIN
                 SELECT 'Error: El motivo de cita ya se encuentra inactivo.' AS Mensaje, 409 AS Codigo;
                 RETURN;
            END

            UPDATE motivo_cita SET estado = 0 WHERE id = @id;
            SELECT 'Motivo de cita desactivado correctamente.' AS Mensaje, 200 AS Codigo;
        END

    END TRY
    BEGIN CATCH
        SELECT 'Error interno: ' + ERROR_MESSAGE() AS Mensaje, 500 AS Codigo;
    END CATCH
END
