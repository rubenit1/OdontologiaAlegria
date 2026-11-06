CREATE OR ALTER PROCEDURE [dbo].[sp_crud_canal_confirmacion]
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
            IF EXISTS (SELECT 1 FROM canal_confirmacion WHERE nombre = @nombre)
            BEGIN
                SELECT 'Error: Ya existe un canal de confirmación con ese nombre.' AS Mensaje, 500 AS Codigo;
                RETURN;
            END

            INSERT INTO canal_confirmacion (nombre, estado)
            VALUES (@nombre, ISNULL(@estado, 1));

            SELECT 'Canal de confirmación creado correctamente.' AS Mensaje, 200 AS Codigo;
        END

        ELSE IF @opcion = 'R'
        BEGIN
            SELECT * FROM canal_confirmacion WHERE estado = 1;
        END

        ELSE IF @opcion = 'I'
        BEGIN
            SELECT * FROM canal_confirmacion WHERE id = @id;
        END

        ELSE IF @opcion = 'U'
        BEGIN
            IF NOT EXISTS (SELECT 1 FROM canal_confirmacion WHERE id = @id)
            BEGIN
                 SELECT 'Error: No existe un canal de confirmación con ese ID.' AS Mensaje, 404 AS Codigo;
                 RETURN;
            END

            UPDATE canal_confirmacion
            SET  
                nombre = ISNULL(@nombre, nombre),
                estado = ISNULL(@estado, estado)
            WHERE id = @id;

            SELECT 'Canal de confirmación actualizado correctamente.' AS Mensaje, 200 AS Codigo;
        END

        ELSE IF @opcion = 'D'
        BEGIN
            IF NOT EXISTS (SELECT 1 FROM canal_confirmacion WHERE id = @id)
            BEGIN
                 SELECT 'Error: No existe un canal de confirmación con ese ID.' AS Mensaje, 404 AS Codigo;
                 RETURN;
            END
            
            IF EXISTS (SELECT 1 FROM canal_confirmacion WHERE id = @id AND estado = 0)
            BEGIN
                 SELECT 'Error: El canal de confirmación ya se encuentra inactivo.' AS Mensaje, 409 AS Codigo;
                 RETURN;
            END

            UPDATE canal_confirmacion SET estado = 0 WHERE id = @id;
            SELECT 'Canal de confirmación desactivado correctamente.' AS Mensaje , 200 AS Codigo;
        END

    END TRY
    BEGIN CATCH
        SELECT 'Error interno: ' + ERROR_MESSAGE() AS Mensaje, 500 AS Codigo;
    END CATCH
END
