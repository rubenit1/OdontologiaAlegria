CREATE OR ALTER PROCEDURE [dbo].[sp_crud_material]
    @opcion CHAR(1),
    @id INT = NULL,
    @nombre VARCHAR(255) = NULL,
    @estado BIT = NULL,
    @calidad_id INT = NULL
AS
BEGIN
    SET NOCOUNT ON;

    BEGIN TRY

        IF @opcion = 'C'
        BEGIN
       
	        IF EXISTS (SELECT 1 FROM material WHERE nombre = @nombre)
            BEGIN
                SELECT 'Error: Ya existe un material con ese nombre.' AS Mensaje, 500 AS Codigo;
                RETURN;
            END

			-- Validamos si existe la calidad
            IF @calidad_id IS NOT NULL AND NOT EXISTS (SELECT 1 FROM calidad WHERE id = @calidad_id)
            BEGIN
                SELECT 'Error: La calidad especificada no existe.' AS Mensaje, 500 AS Codigo;
                RETURN;
            END
			
            INSERT INTO material (nombre, estado, calidad_id)
            VALUES (@nombre, ISNULL(@estado, 1), @calidad_id);

            SELECT 'Material creado correctamente.' AS Mensaje, 200 AS Codigo;
        END

        ELSE IF @opcion = 'R'
        BEGIN
            SELECT * FROM material WHERE estado = 1;
        END

        ELSE IF @opcion = 'I'
        BEGIN
            SELECT * FROM material WHERE id = @id;
        END

        ELSE IF @opcion = 'U'
        BEGIN
            
            IF NOT EXISTS (SELECT 1 FROM material WHERE id = @id)
            BEGIN
                 SELECT 'Error: No existe un material con ese ID.' AS Mensaje, 404 AS Codigo;
                 RETURN;
            END

            -- Validamos calidad si se intenta cambiar.
            IF @calidad_id IS NOT NULL AND NOT EXISTS (SELECT 1 FROM calidad WHERE id = @calidad_id)
            BEGIN
                SELECT 'Error: La nueva calidad especificada no existe.' AS Mensaje, 500 AS Codigo;
                RETURN;
            END

            UPDATE material
            SET  
                nombre = ISNULL(@nombre, nombre),
                estado = ISNULL(@estado, estado),
                calidad_id = ISNULL(@calidad_id, calidad_id)
            WHERE id = @id;

            SELECT 'Material actualizado correctamente.' AS Mensaje, 200 AS Codigo;
        END

        ELSE IF @opcion = 'D'
        BEGIN

            IF NOT EXISTS (SELECT 1 FROM material WHERE id = @id)
            BEGIN
                 SELECT 'Error: No existe un material con ese ID.' AS Mensaje, 404 AS Codigo;
                 RETURN;
            END
            
            IF EXISTS (SELECT 1 FROM material WHERE id = @id AND estado = 0)
            BEGIN
                 SELECT 'Error: El material ya se encuentra inactivo.' AS Mensaje, 409 AS Codigo;
                 RETURN;
            END

            UPDATE material SET estado = 0 WHERE id = @id;
            SELECT 'Material desactivado correctamente.' AS Mensaje, 200 AS Codigo;
        END

    END TRY
    BEGIN CATCH
        SELECT 'Error interno: ' + ERROR_MESSAGE() AS Mensaje, 500 AS Codigo;
    END CATCH
END
