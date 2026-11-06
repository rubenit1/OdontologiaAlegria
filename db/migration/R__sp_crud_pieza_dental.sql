CREATE OR ALTER PROCEDURE [dbo].[sp_crud_pieza_dental]
    @opcion CHAR(1),
    @id INT = NULL,
    @codigo_fdi VARCHAR(10) = NULL,
    @nombre VARCHAR(255) = NULL,
    @cuadrante INT = NULL,
    @estado BIT = NULL
AS
BEGIN
    SET NOCOUNT ON;

    BEGIN TRY
        IF @opcion = 'C'
        BEGIN

            -- Validar si el codigo_fdi si ya existe sistema de numeración de la Federación Dental Internacional
            IF EXISTS (SELECT 1 FROM pieza_dental WHERE codigo_fdi = @codigo_fdi)
            BEGIN
                SELECT 'Error: Ya existe una pieza dental con ese código FDI.' AS Mensaje, 500 AS Codigo;
                RETURN;
            END

            -- Validar el nombre si se proporciona
            IF @nombre IS NOT NULL AND EXISTS (SELECT 1 FROM pieza_dental WHERE nombre = @nombre)
            BEGIN
                SELECT 'Error: Ya existe una pieza dental con ese nombre.' AS Mensaje, 500 AS Codigo;
                RETURN;
            END

            INSERT INTO pieza_dental (codigo_fdi, nombre, cuadrante, estado)
            VALUES (@codigo_fdi, @nombre, @cuadrante, ISNULL(@estado, 1));

            SELECT 'Pieza dental creada correctamente.' AS Mensaje, 200 AS Codigo;
        END

        ELSE IF @opcion = 'R'
        BEGIN
            SELECT * FROM pieza_dental WHERE estado = 1;
        END

        ELSE IF @opcion = 'I'
        BEGIN
            SELECT * FROM pieza_dental WHERE id = @id;
        END

        ELSE IF @opcion = 'U'
        BEGIN
            IF NOT EXISTS (SELECT 1 FROM pieza_dental WHERE id = @id)
            BEGIN
                 SELECT 'Error: No existe una pieza dental con ese ID.' AS Mensaje, 404 AS Codigo;
                 RETURN;
            END

            UPDATE pieza_dental
            SET  
                codigo_fdi = ISNULL(@codigo_fdi, codigo_fdi),
                nombre = ISNULL(@nombre, nombre),
                cuadrante = ISNULL(@cuadrante, cuadrante),
                estado = ISNULL(@estado, estado)
            WHERE id = @id;

            SELECT 'Pieza dental actualizada correctamente.' AS Mensaje, 200 AS Codigo;
        END

        ELSE IF @opcion = 'D'
        BEGIN
            IF NOT EXISTS (SELECT 1 FROM pieza_dental WHERE id = @id)
            BEGIN
                 SELECT 'Error: No existe una pieza dental con ese ID.' AS Mensaje, 404 AS Codigo;
                 RETURN;
            END
            
            IF EXISTS (SELECT 1 FROM pieza_dental WHERE id = @id AND estado = 0)
            BEGIN
                 SELECT 'Error: La pieza dental ya se encuentra inactiva.' AS Mensaje, 409 AS Codigo;
                 RETURN;
            END

            UPDATE pieza_dental SET estado = 0 WHERE id = @id;
            SELECT 'Pieza dental desactivada correctamente.' AS Mensaje, 200 AS Codigo;
        END

    END TRY
    BEGIN CATCH
        SELECT 'Error interno: ' + ERROR_MESSAGE() AS Mensaje, 500 AS Codigo;
    END CATCH
END
