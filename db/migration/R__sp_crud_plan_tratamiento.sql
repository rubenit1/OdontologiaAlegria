CREATE OR ALTER PROCEDURE [dbo].[sp_crud_plan_tratamiento]
    @opcion CHAR(1),
    @id INT = NULL,
    @paciente_id INT = NULL,
    @usuario_creador_id INT = NULL,
    @estatus_plan_id INT = NULL,
    @nombre_plan VARCHAR(100) = NULL,
    @observaciones VARCHAR(500) = NULL
AS
BEGIN
    SET NOCOUNT ON;

    BEGIN TRANSACTION
    BEGIN TRY
        
        IF @opcion = 'C'
        BEGIN
            IF @paciente_id IS NULL OR @usuario_creador_id IS NULL
            BEGIN
                SELECT 'Error: El ID del paciente y el ID del usuario creador son obligatorios.' AS Mensaje, 400 AS Codigo;
                ROLLBACK TRANSACTION; RETURN;
            END

            INSERT INTO dbo.plan_tratamiento (
                paciente_id, 
                usuario_creador_id,
                fecha_creacion, 
                estatus_plan_id,
                nombre_plan,
                observaciones,
                total_bruto,
                total_descuento,
                total_final,
                activo
            )
            VALUES (
                @paciente_id, 
                @usuario_creador_id, 
                GETDATE(), 
                ISNULL(@estatus_plan_id, 1),
                ISNULL(@nombre_plan, 'Plan de Tratamiento'),
                @observaciones,
                0.00,
                0.00,
                0.00,
                1
            );

            DECLARE @nuevo_id INT = SCOPE_IDENTITY();
            SELECT 'Plan de tratamiento registrado correctamente.' AS Mensaje, 201 AS Codigo, @nuevo_id AS id;
        END

        ELSE IF @opcion = 'R'
        BEGIN
            SELECT
                pt.id, 
                pt.paciente_id, 
                p.nombre + ' ' + ISNULL(p.apellido, '') AS paciente_nombre,
                pt.usuario_creador_id, 
                u.nombre_usuario AS nombre_usuario_creador, 
                pt.fecha_creacion,
                pt.estatus_plan_id,
                ep.nombre AS estatus_nombre,
                pt.nombre_plan,
                pt.observaciones,
                pt.total_bruto,
                pt.total_descuento,
                pt.total_final,
                pt.fecha_cierre
            FROM dbo.plan_tratamiento pt
            LEFT JOIN dbo.paciente p ON pt.paciente_id = p.id 
            LEFT JOIN dbo.usuario u ON pt.usuario_creador_id = u.id
            LEFT JOIN dbo.cat_estatus_plan ep ON pt.estatus_plan_id = ep.id
            WHERE (@id IS NULL OR pt.id = @id)
                AND (@paciente_id IS NULL OR pt.paciente_id = @paciente_id)
                AND pt.activo = 1
            ORDER BY pt.fecha_creacion DESC;
        END

        -- ✅ AGREGAR ESTA OPCIÓN 'I' (INDIVIDUAL)
        ELSE IF @opcion = 'I'
        BEGIN
            SELECT
                pt.id, 
                pt.paciente_id, 
                p.nombre + ' ' + ISNULL(p.apellido, '') AS paciente_nombre,
                pt.usuario_creador_id, 
                u.nombre_usuario AS usuarioCreadorNombre, 
                pt.fecha_creacion,
                pt.estatus_plan_id,
                ep.nombre AS estatus_nombre,
                pt.nombre_plan,
                pt.observaciones,
                pt.total_bruto,
                pt.total_descuento,
                pt.total_final,
                pt.fecha_cierre
            FROM dbo.plan_tratamiento pt
            LEFT JOIN dbo.paciente p ON pt.paciente_id = p.id 
            LEFT JOIN dbo.usuario u ON pt.usuario_creador_id = u.id
            LEFT JOIN dbo.cat_estatus_plan ep ON pt.estatus_plan_id = ep.id
            WHERE pt.id = @id AND pt.activo = 1;
        END

        ELSE IF @opcion = 'U'
        BEGIN
            IF @id IS NULL 
            BEGIN
                SELECT 'Error: El ID del Plan de Tratamiento es obligatorio para actualizar.' AS Mensaje, 400 AS Codigo;
                ROLLBACK TRANSACTION; RETURN;
            END

            IF NOT EXISTS (SELECT 1 FROM dbo.plan_tratamiento WHERE id = @id AND activo = 1)
            BEGIN
                SELECT 'Error: El Plan de Tratamiento no existe.' AS Mensaje, 404 AS Codigo;
                ROLLBACK TRANSACTION; RETURN;
            END

            UPDATE dbo.plan_tratamiento
            SET  
                nombre_plan = ISNULL(@nombre_plan, nombre_plan),
                observaciones = ISNULL(@observaciones, observaciones),
                estatus_plan_id = ISNULL(@estatus_plan_id, estatus_plan_id)
            WHERE id = @id;

            SELECT 'Plan de Tratamiento actualizado correctamente.' AS Mensaje, 200 AS Codigo;
        END

        ELSE IF @opcion = 'D'
        BEGIN
            IF @id IS NULL 
            BEGIN
                SELECT 'Error: El ID del Plan de Tratamiento es obligatorio para anular.' AS Mensaje, 400 AS Codigo;
                ROLLBACK TRANSACTION; RETURN;
            END

            UPDATE dbo.plan_tratamiento
            SET activo = 0, fecha_borrado = GETDATE(), usuario_borro_id = @usuario_creador_id
            WHERE id = @id AND activo = 1; 

            IF @@ROWCOUNT = 0
            BEGIN
                SELECT 'Error: El Plan de Tratamiento no existe o ya fue eliminado.' AS Mensaje, 404 AS Codigo;
                ROLLBACK TRANSACTION; RETURN;
            END

            SELECT 'Plan de Tratamiento eliminado correctamente.' AS Mensaje, 200 AS Codigo;
        END

        COMMIT TRANSACTION;
    END TRY
    BEGIN CATCH
        IF @@TRANCOUNT > 0
            ROLLBACK TRANSACTION;

        SELECT 'Error interno: ' + ERROR_MESSAGE() AS Mensaje, 500 AS Codigo;
    END CATCH
END
