CREATE OR ALTER PROCEDURE [dbo].[sp_crud_preferencia_catalogo]
    @opcion CHAR(1),
    @id INT = NULL,
    @nombre VARCHAR(255) = NULL,
    @tipo VARCHAR(255) = NULL,
    @estado BIT = NULL
AS
BEGIN
    SET NOCOUNT ON;

    BEGIN TRY
        IF @opcion = 'C'
        BEGIN
            
            IF EXISTS (SELECT 1 FROM preferencia_catalogo WHERE nombre = @nombre)
            BEGIN
                SELECT 'Error: Ya existe una preferencia con ese nombre.' AS Mensaje, 500 AS Codigo;
                RETURN;
            END

            INSERT INTO preferencia_catalogo (nombre, tipo, estado)
            VALUES (@nombre, @tipo, ISNULL(@estado, 1));

            SELECT 'Preferencia creada correctamente.' AS Mensaje, 200 AS Codigo;
        END

        ELSE IF @opcion = 'R'
        BEGIN
            SELECT * FROM preferencia_catalogo WHERE estado = 1;
        END

        ELSE IF @opcion = 'I'
        BEGIN
            SELECT * FROM preferencia_catalogo WHERE id = @id;
        END

        ELSE IF @opcion = 'U'
        BEGIN
            IF NOT EXISTS (SELECT 1 FROM preferencia_catalogo WHERE id = @id)
            BEGIN
                 SELECT 'Error: No existe una preferencia con ese ID.' AS Mensaje, 404 AS Codigo;
                 RETURN;
            END

            UPDATE preferencia_catalogo
            SET  
                nombre = ISNULL(@nombre, nombre),
                tipo = ISNULL(@tipo, tipo),
                estado = ISNULL(@estado, estado)
            WHERE id = @id;

            SELECT 'Preferencia actualizada correctamente.' AS Mensaje, 200 AS Codigo;
        END

        ELSE IF @opcion = 'D'
        BEGIN
            IF NOT EXISTS (SELECT 1 FROM preferencia_catalogo WHERE id = @id)
            BEGIN
                 SELECT 'Error: No existe una preferencia con ese ID.' AS Mensaje, 404 AS Codigo;
                 RETURN;
            END
            
            IF EXISTS (SELECT 1 FROM preferencia_catalogo WHERE id = @id AND estado = 0)
            BEGIN
                 SELECT 'Error: La preferencia ya se encuentra inactiva.' AS Mensaje, 409 AS Codigo;
                 RETURN;
            END

            UPDATE preferencia_catalogo SET estado = 0 WHERE id = @id;
            SELECT 'Preferencia desactivada correctamente.' AS Mensaje, 200 AS Codigo;
        END

    END TRY
    BEGIN CATCH
        SELECT 'Error interno: ' + ERROR_MESSAGE() AS Mensaje, 500 AS Codigo;
    END CATCH
END
