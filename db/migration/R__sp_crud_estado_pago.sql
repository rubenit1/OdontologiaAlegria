CREATE OR ALTER PROCEDURE sp_crud_estado_pago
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
            IF EXISTS (SELECT 1 FROM estado_pago WHERE nombre = @nombre)
            BEGIN
                SELECT 'Error: Ya existe un estado de pago con ese nombre.' AS Mensaje, 500 AS Codigo;
                RETURN;
            END

            INSERT INTO estado_pago (nombre, estado)
            VALUES (@nombre, ISNULL(@estado, 1));

            SELECT 'Estado de pago creado correctamente.' AS Mensaje;
        END

        ELSE IF @opcion = 'R'
        BEGIN
            SELECT * FROM estado_pago WHERE estado = 1;
        END

        ELSE IF @opcion = 'I'
        BEGIN
            SELECT * FROM estado_pago WHERE id = @id;
        END

        ELSE IF @opcion = 'U'
        BEGIN
            IF NOT EXISTS (SELECT 1 FROM estado_pago WHERE id = @id)
            BEGIN
                 SELECT 'Error: No existe un estado de pago con ese ID.' AS Mensaje, 404 AS Codigo;
                 RETURN;
            END

            UPDATE estado_pago
            SET  
                nombre = ISNULL(@nombre, nombre),
                estado = ISNULL(@estado, estado)
            WHERE id = @id;

            SELECT 'Estado de pago actualizado correctamente.' AS Mensaje;
        END

        ELSE IF @opcion = 'D'
        BEGIN
            IF NOT EXISTS (SELECT 1 FROM estado_pago WHERE id = @id)
            BEGIN
                 SELECT 'Error: No existe un estado de pago con ese ID.' AS Mensaje, 404 AS Codigo;
                 RETURN;
            END
            
            IF EXISTS (SELECT 1 FROM estado_pago WHERE id = @id AND estado = 0)
            BEGIN
                 SELECT 'Error: El estado de pago ya se encuentra inactivo.' AS Mensaje, 409 AS Codigo;
                 RETURN;
            END

            UPDATE estado_pago SET estado = 0 WHERE id = @id;
            SELECT 'Estado de pago desactivado correctamente.' AS Mensaje;
        END

    END TRY
    BEGIN CATCH
        SELECT 'Error interno: ' + ERROR_MESSAGE() AS Mensaje, 500 AS Codigo;
    END CATCH
END
