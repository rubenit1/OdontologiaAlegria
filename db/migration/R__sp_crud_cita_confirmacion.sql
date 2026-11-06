CREATE OR ALTER PROCEDURE [dbo].[sp_crud_cita_confirmacion]
    @opcion CHAR(1),
    @id INT = NULL,
    @cita_id INT = NULL,
    @canal_id INT = NULL,
    @resultado_id INT = NULL, -- Clave: Si este valor se actualiza, actualiza en automatico la cita
    @usuario_id INT = NULL
AS
BEGIN
    SET NOCOUNT ON;
    
	--variables temporales para este SP
    DECLARE @ID_RESULTADO_CONFIRMADA INT;
    DECLARE @ID_RESULTADO_CANCELADO INT;
    DECLARE @ID_ESTADO_AGENDADO INT;
    DECLARE @ID_ESTADO_CONFIRMADA INT;
    DECLARE @ID_ESTADO_CANCELADA INT;
  
	--seleccion de datos de resultado
    SELECT @ID_RESULTADO_CONFIRMADA = id FROM dbo.resultado_confirmacion WHERE nombre = 'Confirmada';
    SELECT @ID_RESULTADO_CANCELADO = id FROM dbo.resultado_confirmacion WHERE nombre = 'Cancelada'; 
	
	--seleccion de estados.
    SELECT @ID_ESTADO_AGENDADO = id FROM dbo.estado_cita WHERE nombre = 'Agendado'; 
    SELECT @ID_ESTADO_CONFIRMADA = id FROM dbo.estado_cita WHERE nombre = 'Confirmada';
    SELECT @ID_ESTADO_CANCELADA = id FROM dbo.estado_cita WHERE nombre = 'Cancelada';
    
    DECLARE @intento SMALLINT;

    BEGIN TRANSACTION
    BEGIN TRY
        
        IF @opcion = 'C'
        BEGIN
            -- [Validaciones de datos obligatorios...]
            IF @cita_id IS NULL OR @canal_id IS NULL OR @resultado_id IS NULL OR @usuario_id IS NULL
            BEGIN
                SELECT 'Error: Faltan datos obligatorios.' AS Mensaje, 400 AS Codigo;
                ROLLBACK TRANSACTION; RETURN;
            END
            
            -- Determinar el número de intento
            SELECT @intento = ISNULL(MAX(intento), 0) + 1 FROM dbo.cita_confirmacion WHERE cita_id = @cita_id;

            -- Inserción del registro de confirmación
            INSERT INTO dbo.cita_confirmacion (cita_id, intento, canal_id, resultado_id, fecha_hora, usuario_id)
            VALUES (@cita_id, @intento, @canal_id, @resultado_id, GETDATE(), @usuario_id);

            -- Lógica CRÍTICA: Actualizar el estado de la cita cita
            -- Esta lógica se dispara con cada NUEVO intento que sea Confirmada o Cancelada.
            
            IF @resultado_id = @ID_RESULTADO_CONFIRMADA
            BEGIN
                UPDATE dbo.cita SET estado_id = @ID_ESTADO_CONFIRMADA WHERE id = @cita_id AND estado_id = @ID_ESTADO_AGENDADO; 
            END
            ELSE IF @resultado_id = @ID_RESULTADO_CANCELADO 
            BEGIN
                UPDATE dbo.cita SET estado_id = @ID_ESTADO_CANCELADA WHERE id = @cita_id AND estado_id IN (@ID_ESTADO_AGENDADO, @ID_ESTADO_CONFIRMADA); 
            END

            SELECT 'Intento de confirmación de cita registrado. Intento número: ' + CAST(@intento AS VARCHAR) AS Mensaje, SCOPE_IDENTITY() AS Id;
        END

        ELSE IF @opcion = 'R'
        BEGIN
            -- [Lógica READ no modificada]
            IF @cita_id IS NULL AND @id IS NULL 
            BEGIN
                SELECT 'Error: Se requiere cita_id o id para leer los registros.' AS Mensaje, 400 AS Codigo;
                ROLLBACK TRANSACTION; RETURN;
            END
            
            SELECT
                cc.id, cc.cita_id, cc.intento, cc.fecha_hora,
                cc.canal_id, ca.nombre AS nombre_canal, 
                cc.resultado_id, res.nombre AS nombre_resultado, 
                cc.usuario_id
            FROM dbo.cita_confirmacion cc
            LEFT JOIN dbo.canal_confirmacion ca ON cc.canal_id = ca.id
            LEFT JOIN dbo.resultado_confirmacion res ON cc.resultado_id = res.id
            WHERE (@id IS NULL OR cc.id = @id) 
                AND (@cita_id IS NULL OR cc.cita_id = @cita_id)
            ORDER BY cc.fecha_hora DESC;
        END

        -- ********** U - UPDATE (Actualizar un registro de intento y re-evaluar la cita
        ELSE IF @opcion = 'U'
        BEGIN
            IF @id IS NULL 
            BEGIN
                SELECT 'Error: El ID del intento es obligatorio para actualizar.' AS Mensaje, 400 AS Codigo;
                ROLLBACK TRANSACTION; RETURN;
            END

            DECLARE @CurrentCitaId INT;
            SELECT @CurrentCitaId = cita_id FROM dbo.cita_confirmacion WHERE id = @id;
            
            IF @CurrentCitaId IS NULL
            BEGIN
                SELECT 'Error: El ID de confirmación no existe.' AS Mensaje, 404 AS Codigo;
                ROLLBACK TRANSACTION; RETURN;
            END

            -- 1. Actualizar el registro de intento
            UPDATE dbo.cita_confirmacion
            SET  
                canal_id = ISNULL(@canal_id, canal_id),
                resultado_id = ISNULL(@resultado_id, resultado_id),
                usuario_id = ISNULL(@usuario_id, usuario_id)
            WHERE id = @id;

            -- 2. Lógica CRÍTICA: Re-evaluar el estado de la cita principal si se actualizó el resultado
            IF @resultado_id IS NOT NULL 
            BEGIN
                -- Si el resultado actualizado es CONFIRMADA
                IF @resultado_id = @ID_RESULTADO_CONFIRMADA
                BEGIN
                    -- Solo actualiza si estaba en estado AGENDADO
                    UPDATE dbo.cita
                    SET estado_id = @ID_ESTADO_CONFIRMADA 
                    WHERE id = @CurrentCitaId 
                      AND estado_id = @ID_ESTADO_AGENDADO; 
                END
                -- Si el resultado actualizado es CANCELADA
                ELSE IF @resultado_id = @ID_RESULTADO_CANCELADO 
                BEGIN
                    -- Actualiza si la cita estaba AGENDADO o CONFIRMADA
                    UPDATE dbo.cita
                    SET estado_id = @ID_ESTADO_CANCELADA
                    WHERE id = @CurrentCitaId 
                      AND estado_id IN (@ID_ESTADO_AGENDADO, @ID_ESTADO_CONFIRMADA); 
                END
                -- Para cualquier otro resultado (ej. No Contesta, Ocupado), la cita se mantiene en Agendado
            END

            SELECT 'Intento de confirmación actualizado y estado de cita re-evaluado.' AS Mensaje;
        END

        ELSE IF @opcion = 'D'
        BEGIN

            IF @id IS NULL 
            BEGIN
                SELECT 'Error: El ID del intento es obligatorio para eliminar.' AS Mensaje, 400 AS Codigo;
                ROLLBACK TRANSACTION; RETURN;
            END
            
            DELETE FROM dbo.cita_confirmacion
            WHERE id = @id; 

            IF @@ROWCOUNT = 0
            BEGIN
                SELECT 'Error: El intento de confirmación no existe.' AS Mensaje, 404 AS Codigo;
                ROLLBACK TRANSACTION; RETURN;
            END

            SELECT 'Intento de confirmación eliminado correctamente (Borrado Físico).' AS Mensaje;
        END


        COMMIT TRANSACTION;
    END TRY
    BEGIN CATCH
        IF @@TRANCOUNT > 0
            ROLLBACK TRANSACTION;

        SELECT 'Error interno: ' + ERROR_MESSAGE() AS Mensaje, 500 AS Codigo;
    END CATCH
END
