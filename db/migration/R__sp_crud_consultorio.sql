CREATE OR ALTER PROCEDURE [dbo].[sp_crud_consultorio]
    @opcion CHAR(1),
    @id INT = NULL,
    @sede_id INT = NULL,  -- 
    @nombre NVARCHAR(100) = NULL,
    @estado BIT = NULL
AS
BEGIN
    SET NOCOUNT ON;

    BEGIN TRY

        IF @opcion = 'C'
        BEGIN
            IF EXISTS (SELECT 1 FROM consultorio WHERE nombre = @nombre AND sede_id = @sede_id)
            BEGIN
                SELECT 'Error: Ya existe un consultorio con ese nombre en esta sede.' AS Mensaje, 500 AS Codigo;
                RETURN;
            END

            IF NOT EXISTS (SELECT 1 FROM sede WHERE id = @sede_id)
            BEGIN
                SELECT 'Error: La sede especificada no existe.' AS Mensaje, 500 AS Codigo;
                RETURN;
            END
            
            INSERT INTO consultorio (sede_id, nombre, estado)
            VALUES (@sede_id, @nombre, ISNULL(@estado, 1));

            SELECT 'Consultorio creado correctamente.' AS Mensaje, 200 AS Codigo;
        END

        -- 🔥 MODIFICACIÓN AQUÍ 🔥
        ELSE IF @opcion = 'R'
        BEGIN
            -- Si se proporciona sede_id, filtrar por sede
            -- Si NO se proporciona, traer todos (para administración)
            SELECT 
                c.id,
                c.sede_id,
                s.nombre AS sede_nombre,  
                c.nombre,
                c.estado
            FROM consultorio c
            INNER JOIN sede s ON c.sede_id = s.id
            WHERE c.estado = 1
              AND (@sede_id IS NULL OR c.sede_id = @sede_id)  -- 🔥 FILTRO POR SEDE
            ORDER BY c.sede_id, c.nombre;
        END

        ELSE IF @opcion = 'I'
        BEGIN
            SELECT 
                c.id,
                c.sede_id,
                s.nombre AS sede_nombre,
                c.nombre,
                c.estado
            FROM consultorio c
            INNER JOIN sede s ON c.sede_id = s.id
            WHERE c.id = @id;
        END

        ELSE IF @opcion = 'U'
        BEGIN
            IF NOT EXISTS (SELECT 1 FROM consultorio WHERE id = @id)
            BEGIN
                 SELECT 'Error: No existe un consultorio con ese ID.' AS Mensaje, 404 AS Codigo;
                 RETURN;
            END

            IF @sede_id IS NOT NULL AND NOT EXISTS (SELECT 1 FROM sede WHERE id = @sede_id)
            BEGIN
                SELECT 'Error: La nueva sede especificada no existe.' AS Mensaje, 500 AS Codigo;
                RETURN;
            END

            UPDATE consultorio
            SET  
                sede_id = ISNULL(@sede_id, sede_id),
                nombre = ISNULL(@nombre, nombre),
                estado = ISNULL(@estado, estado)
            WHERE id = @id;

            SELECT 'Consultorio actualizado correctamente.' AS Mensaje, 200 AS Codigo;
        END

        ELSE IF @opcion = 'D'
        BEGIN
            IF NOT EXISTS (SELECT 1 FROM consultorio WHERE id = @id)
            BEGIN
                 SELECT 'Error: No existe un consultorio con ese ID.' AS Mensaje, 404 AS Codigo;
                 RETURN;
            END
            
            IF EXISTS (SELECT 1 FROM consultorio WHERE id = @id AND estado = 0)
            BEGIN
                 SELECT 'Error: El consultorio ya se encuentra inactivo.' AS Mensaje, 409 AS Codigo;
                 RETURN;
            END

            UPDATE consultorio SET estado = 0 WHERE id = @id;
            SELECT 'Consultorio desactivado correctamente.' AS Mensaje, 200 AS Codigo;
        END

    END TRY
    BEGIN CATCH
        SELECT 'Error interno: ' + ERROR_MESSAGE() AS Mensaje, 500 AS Codigo;
    END CATCH
END
