CREATE OR ALTER PROCEDURE [dbo].[sp_crud_tratamiento_catalogo]
    @opcion VARCHAR(10),
    @id INT = NULL,
    @categoria_id INT = NULL,
    @nombre VARCHAR(100) = NULL,
    @descripcion VARCHAR(500) = NULL,
    @precio DECIMAL(18,2) = NULL,
    @usuario_id INT = NULL
AS
BEGIN
    SET NOCOUNT ON;
    BEGIN TRY
        -- C: CREAR
        IF @opcion = 'C'
        BEGIN
            INSERT INTO dbo.tratamiento_catalogo (
                categoria_id, 
                nombre, 
                descripcion, 
                precio, 
                activo, 
                fecha_creacion,
                modificado_por_usuario_id
            )
            VALUES (
                @categoria_id, 
                @nombre, 
                @descripcion, 
                @precio, 
                1, 
                GETDATE(),
                @usuario_id
            );
            
            DECLARE @nuevo_id INT = SCOPE_IDENTITY();
            SELECT 'Tratamiento creado correctamente.' AS Mensaje, 201 AS Codigo, @nuevo_id AS id;
        END

        -- R: LEER TODOS
        ELSE IF @opcion = 'R'
        BEGIN
            SELECT t.id, t.categoria_id AS categoriaId, t.nombre, c.nombre as categoriaNombre, t.precio, t.descripcion
            FROM dbo.tratamiento_catalogo t
            INNER JOIN dbo.categoria_tratamiento c ON t.categoria_id = c.id
            WHERE t.activo = 1
            ORDER BY t.nombre;
        END

        -- BUSCAR: Búsqueda por nombre
        ELSE IF @opcion = 'BUSCAR'
        BEGIN
            SELECT t.id, t.categoria_id AS categoriaId, t.nombre, c.nombre as categoriaNombre, t.precio, t.descripcion
            FROM dbo.tratamiento_catalogo t
            INNER JOIN dbo.categoria_tratamiento c ON t.categoria_id = c.id
            WHERE t.activo = 1 AND t.nombre LIKE '%' + ISNULL(@nombre, '') + '%'
            ORDER BY t.nombre;
        END

        -- I: LEER UNO
        ELSE IF @opcion = 'I'
        BEGIN
            SELECT t.id, t.categoria_id AS categoriaId, t.nombre, t.precio, t.descripcion, c.nombre as categoriaNombre 
            FROM dbo.tratamiento_catalogo t
            INNER JOIN dbo.categoria_tratamiento c ON t.categoria_id = c.id
            WHERE t.id = @id;
        END

        -- U: ACTUALIZAR
        ELSE IF @opcion = 'U'
        BEGIN
            UPDATE dbo.tratamiento_catalogo
            SET categoria_id = ISNULL(@categoria_id, categoria_id),
                nombre = ISNULL(@nombre, nombre),
                descripcion = ISNULL(@descripcion, descripcion),
                precio = ISNULL(@precio, precio),
                fecha_modificacion = GETDATE(),
                modificado_por_usuario_id = @usuario_id
            WHERE id = @id;
            SELECT 'Tratamiento actualizado correctamente.' AS Mensaje, 200 AS Codigo;
        END

        -- D: ELIMINAR (Lógico)
        ELSE IF @opcion = 'D'
        BEGIN
            UPDATE dbo.tratamiento_catalogo 
            SET activo = 0, 
                fecha_modificacion = GETDATE(),
                modificado_por_usuario_id = @usuario_id
            WHERE id = @id;
            SELECT 'Tratamiento eliminado correctamente.' AS Mensaje, 201 AS Codigo; -- Cambiado a 201 por compatibilidad si es necesario
        END

    END TRY
    BEGIN CATCH
        SELECT 'Error interno (DB): ' + ERROR_MESSAGE() AS Mensaje, 500 AS Codigo, 0 AS id;
    END CATCH
END
