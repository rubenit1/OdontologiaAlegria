CREATE OR ALTER PROCEDURE [dbo].[sp_crud_categoria_tratamiento]
    @opcion CHAR(1),
    @id INT = NULL,
    @nombre VARCHAR(100) = NULL,
    @descripcion VARCHAR(500) = NULL
AS
BEGIN
    SET NOCOUNT ON;
    BEGIN TRY
        
        -- C: CREAR
        IF @opcion = 'C'
        BEGIN
            IF EXISTS (SELECT 1 FROM dbo.categoria_tratamiento WHERE nombre = @nombre AND activo = 1)
            BEGIN
                SELECT 'Error: Ya existe una categoría con ese nombre.' AS Mensaje, 409 AS Codigo, NULL AS id;
                RETURN;
            END

            INSERT INTO dbo.categoria_tratamiento (nombre, descripcion, activo)
            VALUES (@nombre, @descripcion, 1);
            
            DECLARE @nuevo_id INT = SCOPE_IDENTITY();
            SELECT 'Categoría creada correctamente.' AS Mensaje, 201 AS Codigo, @nuevo_id AS id;
        END

        -- R: LEER TODOS (Lista para dropdowns)
        ELSE IF @opcion = 'R'
        BEGIN
            SELECT id, nombre, descripcion 
            FROM dbo.categoria_tratamiento 
            WHERE activo = 1 
            ORDER BY nombre;
        END

        -- I: LEER UNO
        ELSE IF @opcion = 'I'
        BEGIN
            SELECT id, nombre, descripcion 
            FROM dbo.categoria_tratamiento 
            WHERE id = @id;
        END

        -- U: ACTUALIZAR
        ELSE IF @opcion = 'U'
        BEGIN
            IF NOT EXISTS (SELECT 1 FROM dbo.categoria_tratamiento WHERE id = @id) 
            BEGIN SELECT 'Error: No existe el ID.' AS Mensaje, 404 AS Codigo; RETURN; END

            UPDATE dbo.categoria_tratamiento
            SET nombre = ISNULL(@nombre, nombre),
                descripcion = ISNULL(@descripcion, descripcion)
            WHERE id = @id;
            SELECT 'Categoría actualizada correctamente.' AS Mensaje, 200 AS Codigo;
        END

        -- D: ELIMINAR (Lógico)
        ELSE IF @opcion = 'D'
        BEGIN
            IF NOT EXISTS (SELECT 1 FROM dbo.categoria_tratamiento WHERE id = @id) 
            BEGIN SELECT 'Error: No existe el ID.' AS Mensaje, 404 AS Codigo; RETURN; END

            UPDATE dbo.categoria_tratamiento SET activo = 0 WHERE id = @id;
            SELECT 'Categoría eliminada correctamente.' AS Mensaje, 200 AS Codigo;
        END

    END TRY
    BEGIN CATCH
        SELECT 'Error interno: ' + ERROR_MESSAGE() AS Mensaje, 500 AS Codigo;
    END CATCH
END
