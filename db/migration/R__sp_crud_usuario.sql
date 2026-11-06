CREATE OR ALTER PROCEDURE [dbo].[sp_crud_usuario] 
    @opcion CHAR(1),
    @id INT = NULL,
    @nombre_usuario VARCHAR(255) = NULL,
    @password_hash VARCHAR(255) = NULL,
    @rol_id INT = NULL,
    @email VARCHAR(255) = NULL,
    @estado BIT = NULL
AS
BEGIN
    SET NOCOUNT ON;

    BEGIN TRY

        IF @opcion = 'C'
        BEGIN
            IF EXISTS (SELECT 1 FROM dbo.usuario WHERE nombre_usuario = @nombre_usuario)
            BEGIN
                SELECT 'Error: El nombre de usuario ya está en uso.' AS Mensaje, 409 AS Codigo, NULL AS Id;
                RETURN;
            END
            IF EXISTS (SELECT 1 FROM dbo.usuario WHERE email = @email)
            BEGIN
                SELECT 'Error: El email ya está registrado.' AS Mensaje, 409 AS Codigo, NULL AS Id;
                RETURN;
            END
            IF @nombre_usuario IS NULL OR @password_hash IS NULL OR @rol_id IS NULL OR @email IS NULL
            BEGIN
                SELECT 'Error: Faltan datos obligatorios para la creación (Usuario, Hash, Rol, Email).' AS Mensaje, 400 AS Codigo, NULL AS Id;
                RETURN;
            END

            INSERT INTO dbo.usuario (nombre_usuario, password_hash, rol_id, email, estado, fecha_creacion, ultimo_acceso)
            VALUES (@nombre_usuario, @password_hash, @rol_id, @email, ISNULL(@estado, 1), GETDATE(), NULL);

            DECLARE @nuevo_id INT = SCOPE_IDENTITY();

            -- ÉXITO (estandarizado)
            SELECT 'Usuario creado correctamente.' AS Mensaje, 201 AS Codigo, @nuevo_id AS Id;
        END

        ELSE IF @opcion = 'R'
        BEGIN
            -- (Listado sigue igual; no se cambia)
            SELECT  
                u.id, u.nombre_usuario, u.email, u.estado, u.fecha_creacion, u.ultimo_acceso, r.nombre AS rol_nombre
            FROM dbo.usuario u
            INNER JOIN dbo.rol r ON u.rol_id = r.id
            WHERE u.estado = 1;
        END

        ELSE IF @opcion = 'I'
        BEGIN
            -- (Detalle sigue igual; no se cambia)
            SELECT  
                u.id, u.nombre_usuario, u.email, u.rol_id, r.nombre AS rol_nombre, u.estado, u.fecha_creacion, u.ultimo_acceso
            FROM dbo.usuario u
            INNER JOIN dbo.rol r ON u.rol_id = r.id
            WHERE u.id = @id;
        END

        ELSE IF @opcion = 'U'
        BEGIN
            IF NOT EXISTS (SELECT 1 FROM dbo.usuario WHERE id = @id)
            BEGIN
                SELECT 'Error: No existe un usuario con ese ID.' AS Mensaje, 404 AS Codigo, NULL AS Id;
                RETURN;
            END

            IF @email IS NOT NULL AND EXISTS (SELECT 1 FROM dbo.usuario WHERE email = @email AND id <> @id)
            BEGIN
                SELECT 'Error: El email que intenta asignar ya pertenece a otro usuario.' AS Mensaje, 409 AS Codigo, NULL AS Id;
                RETURN;
            END
            IF @nombre_usuario IS NOT NULL AND EXISTS (SELECT 1 FROM dbo.usuario WHERE nombre_usuario = @nombre_usuario AND id <> @id)
            BEGIN
                SELECT 'Error: El nombre de usuario que intenta asignar ya pertenece a otro usuario.' AS Mensaje, 409 AS Codigo, NULL AS Id;
                RETURN;
            END

            UPDATE dbo.usuario
            SET 
                password_hash = ISNULL(@password_hash, password_hash), 
                nombre_usuario = ISNULL(@nombre_usuario, nombre_usuario),
                rol_id = ISNULL(@rol_id, rol_id),
                email = ISNULL(@email, email),
                estado = ISNULL(@estado, estado)
            WHERE id = @id;

            -- ÉXITO (estandarizado)
            SELECT 'Usuario actualizado correctamente.' AS Mensaje, 200 AS Codigo, @id AS Id; 
        END

        ELSE IF @opcion = 'D'
        BEGIN
            IF NOT EXISTS (SELECT 1 FROM dbo.usuario WHERE id = @id)
            BEGIN
                SELECT 'Error: No existe un usuario con ese ID.' AS Mensaje, 404 AS Codigo, NULL AS Id;
                RETURN;
            END

            UPDATE dbo.usuario SET estado = 0 WHERE id = @id;

            -- ÉXITO (estandarizado)
            SELECT 'Usuario desactivado correctamente.' AS Mensaje, 200 AS Codigo, @id AS Id;
        END

        
    END TRY
    BEGIN CATCH
 
        SELECT 'Error interno: ' + ERROR_MESSAGE() AS Mensaje, 500 AS Codigo;
    END CATCH
END
