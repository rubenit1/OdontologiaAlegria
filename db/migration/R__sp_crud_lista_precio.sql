CREATE OR ALTER PROCEDURE [dbo].[sp_crud_lista_precio]
    @opcion CHAR(1),
    @id INT = NULL,
    @procedimiento_id INT = NULL,
    @material_id INT = NULL,
    @nombre_opcion VARCHAR(255) = NULL,
    @monto DECIMAL(12,2) = NULL,
    @estado BIT = NULL
AS
BEGIN
    SET NOCOUNT ON;

    BEGIN TRY
        
        IF @opcion = 'C'
        BEGIN

            IF EXISTS (SELECT 1 FROM lista_precio WHERE nombre_opcion = @nombre_opcion)
            BEGIN
                SELECT 'Error: Ya existe una lista de precio con ese nombre.' AS Mensaje, 500 AS Codigo;
                RETURN;
            END

            -- Validamos que exista el procedimeinto
            IF NOT EXISTS (SELECT 1 FROM procedimiento WHERE id = @procedimiento_id)
            BEGIN
                SELECT 'Error: El procedimiento especificado no existe.' AS Mensaje, 500 AS Codigo;
                RETURN;
            END

            -- Validar si el material existe este permite nulos asi que esta se activa si se agrega material.
            IF @material_id IS NOT NULL AND NOT EXISTS (SELECT 1 FROM material WHERE id = @material_id)
            BEGIN
                SELECT 'Error: El material especificado no existe.' AS Mensaje, 500 AS Codigo;
                RETURN;
            END
            
            INSERT INTO lista_precio (procedimiento_id, material_id, nombre_opcion, monto, estado)
            VALUES (@procedimiento_id, @material_id, @nombre_opcion, @monto, ISNULL(@estado, 1));

            SELECT 'Opción de lista de precio creada correctamente.' AS Mensaje, 200 AS Codigo;
        END

        ELSE IF @opcion = 'R'
        BEGIN
            SELECT * FROM lista_precio WHERE estado = 1;
        END

        ELSE IF @opcion = 'I'
        BEGIN
            SELECT * FROM lista_precio WHERE id = @id;
        END

        ELSE IF @opcion = 'U'
        BEGIN

            IF NOT EXISTS (SELECT 1 FROM lista_precio WHERE id = @id)
            BEGIN
                 SELECT 'Error: No existe una opción de lista de precio con ese ID.' AS Mensaje, 404 AS Codigo;
                 RETURN;
            END

			--mismo proceso de arriba valid si existe
            IF @procedimiento_id IS NOT NULL AND NOT EXISTS (SELECT 1 FROM procedimiento WHERE id = @procedimiento_id)
            BEGIN
                SELECT 'Error: El nuevo procedimiento especificado no existe.' AS Mensaje, 500 AS Codigo;
                RETURN;
            END
            
            -- mismo proceso de ayer si existe lo valida
            IF @material_id IS NOT NULL AND NOT EXISTS (SELECT 1 FROM material WHERE id = @material_id)
            BEGIN
                SELECT 'Error: El nuevo material especificado no existe.' AS Mensaje, 500 AS Codigo;
                RETURN;
            END

            UPDATE lista_precio
            SET  
                procedimiento_id = ISNULL(@procedimiento_id, procedimiento_id),
                material_id = ISNULL(@material_id, material_id),
                nombre_opcion = ISNULL(@nombre_opcion, nombre_opcion),
                monto = ISNULL(@monto, monto),
                estado = ISNULL(@estado, estado)
            WHERE id = @id;

            SELECT 'Opción de lista de precio actualizada correctamente.' AS Mensaje, 200 AS Codigo;
        END

        ELSE IF @opcion = 'D'
        BEGIN

            IF NOT EXISTS (SELECT 1 FROM lista_precio WHERE id = @id)
            BEGIN
                 SELECT 'Error: No existe una opción de lista de precio con ese ID.' AS Mensaje, 404 AS Codigo;
                 RETURN;
            END
            
            IF EXISTS (SELECT 1 FROM lista_precio WHERE id = @id AND estado = 0)
            BEGIN
                 SELECT 'Error: La opción de lista de precio ya se encuentra inactiva.' AS Mensaje, 409 AS Codigo;
                 RETURN;
            END

            UPDATE lista_precio SET estado = 0 WHERE id = @id;
            SELECT 'Opción de lista de precio desactivada correctamente.' AS Mensaje, 200 AS Codigo;
        END

    END TRY
    BEGIN CATCH
        SELECT 'Error interno: ' + ERROR_MESSAGE() AS Mensaje, 500 AS Codigo;
    END CATCH
END
