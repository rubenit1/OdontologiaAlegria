CREATE OR ALTER PROCEDURE [dbo].[sp_crud_metodo_pago]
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
            IF EXISTS (SELECT 1 FROM metodo_pago WHERE nombre = @nombre)
            BEGIN
                SELECT 'Error: Ya existe un método de pago con ese nombre.' AS Mensaje, 500 AS Codigo;
                RETURN;
            END

            INSERT INTO metodo_pago (nombre, estado)
            VALUES (@nombre, ISNULL(@estado, 1));

            SELECT 'Método de pago creado correctamente.' AS Mensaje, 200 AS Codigo;
        END

        ELSE IF @opcion = 'R'
        BEGIN
            SELECT * FROM metodo_pago WHERE estado = 1;
        END

        ELSE IF @opcion = 'I'
        BEGIN
            SELECT * FROM metodo_pago WHERE id = @id;
        END

        ELSE IF @opcion = 'U'
        BEGIN
            IF NOT EXISTS (SELECT 1 FROM metodo_pago WHERE id = @id)
            BEGIN
                 SELECT 'Error: No existe un método de pago con ese ID.' AS Mensaje, 404 AS Codigo;
                 RETURN;
            END

            UPDATE metodo_pago
            SET  
                nombre = ISNULL(@nombre, nombre),
                estado = ISNULL(@estado, estado)
            WHERE id = @id;

            SELECT 'Método de pago actualizado correctamente.' AS Mensaje, 200 AS Codigo;
        END

        ELSE IF @opcion = 'D'
        BEGIN
            IF NOT EXISTS (SELECT 1 FROM metodo_pago WHERE id = @id)
            BEGIN
                 SELECT 'Error: No existe un método de pago con ese ID.' AS Mensaje, 404 AS Codigo;
                 RETURN;
            END
            
            IF EXISTS (SELECT 1 FROM metodo_pago WHERE id = @id AND estado = 0)
            BEGIN
                 SELECT 'Error: El método de pago ya se encuentra inactivo.' AS Mensaje, 409 AS Codigo;
                 RETURN;
            END

            UPDATE metodo_pago SET estado = 0 WHERE id = @id;
            SELECT 'Método de pago desactivado correctamente.' AS Mensaje, 200 AS Codigo;
        END

    END TRY
    BEGIN CATCH
        SELECT 'Error interno: ' + ERROR_MESSAGE() AS Mensaje, 500 AS Codigo;
    END CATCH
END
