CREATE OR ALTER PROCEDURE [dbo].[sp_crud_padecimiento_catalogo]
    @opcion CHAR(1),
    @id INT = NULL,
    @nombre VARCHAR(255) = NULL,
    @descripcion VARCHAR(MAX) = NULL,
    @estado BIT = NULL
AS
BEGIN
    SET NOCOUNT ON;

    BEGIN TRY

        IF @opcion = 'C'
        BEGIN

            IF EXISTS (SELECT 1 FROM padecimiento_catalogo WHERE nombre = @nombre)
            BEGIN
                SELECT 'Error: Ya existe un padecimiento con ese nombre.' AS Mensaje, 500 AS Codigo;
                RETURN;
            END

            INSERT INTO padecimiento_catalogo (nombre, descripcion, estado)
            VALUES (@nombre, @descripcion, ISNULL(@estado, 1));

            SELECT 'Padecimiento creado correctamente.' AS Mensaje, 200 AS Codigo;
        END

        ELSE IF @opcion = 'R'
        BEGIN
            SELECT * FROM padecimiento_catalogo WHERE estado = 1;
        END

        ELSE IF @opcion = 'I'
        BEGIN
            SELECT * FROM padecimiento_catalogo WHERE id = @id;
        END

        ELSE IF @opcion = 'U'
        BEGIN
            IF NOT EXISTS (SELECT 1 FROM padecimiento_catalogo WHERE id = @id)
            BEGIN
                 SELECT 'Error: No existe un padecimiento con ese ID.' AS Mensaje, 404 AS Codigo;
                 RETURN;
            END

            UPDATE padecimiento_catalogo
            SET  
                nombre = ISNULL(@nombre, nombre),
                descripcion = ISNULL(@descripcion, descripcion),
                estado = ISNULL(@estado, estado)
            WHERE id = @id;

            SELECT 'Padecimiento actualizado correctamente.' AS Mensaje, 200 AS Codigo;
        END

        ELSE IF @opcion = 'D'
        BEGIN

            IF NOT EXISTS (SELECT 1 FROM padecimiento_catalogo WHERE id = @id)
            BEGIN
                 SELECT 'Error: No existe un padecimiento con ese ID.' AS Mensaje, 404 AS Codigo;
                 RETURN;
            END
            
            IF EXISTS (SELECT 1 FROM padecimiento_catalogo WHERE id = @id AND estado = 0)
            BEGIN
                 SELECT 'Error: El padecimiento ya se encuentra inactivo.' AS Mensaje, 409 AS Codigo;
                 RETURN;
            END

            UPDATE padecimiento_catalogo SET estado = 0 WHERE id = @id;
            SELECT 'Padecimiento desactivado correctamente.' AS Mensaje, 200 AS Codigo;
        END

    END TRY
    BEGIN CATCH
        SELECT 'Error interno: ' + ERROR_MESSAGE() AS Mensaje, 500 AS Codigo;
    END CATCH
END
