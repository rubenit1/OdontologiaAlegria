CREATE OR ALTER PROCEDURE [dbo].[sp_crud_cita]
    @opcion CHAR(1),
    @id INT = NULL,
    @paciente_id INT = NULL,
    @odontologo_id INT = NULL,
    @sede_id INT = NULL,
    @consultorio_id INT = NULL,
    @fecha_hora_inicio DATETIME = NULL,
    @fecha_hora_fin DATETIME = NULL,
    @motivo_id INT = NULL,
    @estado_id INT = NULL,
    @creada_por_usuario_id INT = NULL,
    @gcal_event_id VARCHAR(255) = NULL,
    @notas TEXT = NULL,
    @estado_seguimiento VARCHAR(50) = NULL,
    @notas_seguimiento TEXT = NULL
AS
BEGIN
    SET NOCOUNT ON;

    -- Estados que deben ignorarse en validaciones
    DECLARE @ESTADOS_INACTIVOS TABLE (id INT);
    INSERT INTO @ESTADOS_INACTIVOS (id) VALUES (3), (4); -- Finalizada, Cancelada
    
    DECLARE @ESTADO_CANCELADA INT = 4;
    
    -- 🔥 VARIABLE PARA EMERGENCIAS 🔥
    DECLARE @ID_MOTIVO_EMERGENCIA INT = 3; -- ID de "Emergencia" en motivo_cita
    DECLARE @ES_EMERGENCIA BIT = 0;
    
    BEGIN TRANSACTION
    BEGIN TRY
        
        IF @opcion = 'C'
        BEGIN
            -- Validar datos obligatorios
            IF @paciente_id IS NULL OR @odontologo_id IS NULL OR @sede_id IS NULL OR @consultorio_id IS NULL
                OR @fecha_hora_inicio IS NULL OR @fecha_hora_fin IS NULL OR @motivo_id IS NULL OR @estado_id IS NULL
            BEGIN
                SELECT 'Error: Faltan datos obligatorios para agendar la cita.' AS Mensaje, 400 AS Codigo;
                ROLLBACK TRANSACTION; RETURN;
            END
            
            -- Validar tiempo
            IF @fecha_hora_inicio >= @fecha_hora_fin
            BEGIN
                SELECT 'Error: La fecha/hora de inicio debe ser anterior a la fecha/hora de fin.' AS Mensaje, 400 AS Codigo;
                ROLLBACK TRANSACTION; RETURN;
            END

            -- 🔥 DETERMINAR SI ES EMERGENCIA 🔥
            IF @motivo_id = @ID_MOTIVO_EMERGENCIA
            BEGIN
                SET @ES_EMERGENCIA = 1;
            END

            -- 🚨 SI ES EMERGENCIA: SALTAR TODAS LAS VALIDACIONES 🚨
            IF @ES_EMERGENCIA = 0
            BEGIN
                -- ✅ SOLO VALIDAR SI NO ES EMERGENCIA ✅

                -- Validación de Bloqueo de Agenda
                IF EXISTS (
                    SELECT 1 
                    FROM dbo.agenda_bloqueo ab
                    WHERE ab.sede_id = @sede_id
                      AND (ab.odontologo_id = @odontologo_id OR ab.consultorio_id = @consultorio_id) 
                      AND (ab.fecha_inicio < @fecha_hora_fin AND ab.fecha_fin > @fecha_hora_inicio)
                      AND ab.estado_activo = 1
                )
                BEGIN
                    SELECT 'Error: El odontólogo o el consultorio tienen un bloqueo de agenda programado en ese horario.' AS Mensaje, 409 AS Codigo;
                    ROLLBACK TRANSACTION; RETURN;
                END

                -- Validación de disponibilidad del Odontólogo
                IF EXISTS (
                    SELECT 1 
                    FROM dbo.cita c
                    WHERE c.odontologo_id = @odontologo_id 
                      AND c.sede_id = @sede_id
                      AND c.estado_id NOT IN (SELECT id FROM @ESTADOS_INACTIVOS) 
                      AND (c.fecha_hora_inicio < @fecha_hora_fin AND c.fecha_hora_fin > @fecha_hora_inicio)
                )
                BEGIN
                    SELECT 'Error: El odontólogo ya está ocupado con otra cita activa en ese horario.' AS Mensaje, 409 AS Codigo;
                    ROLLBACK TRANSACTION; RETURN;
                END

                -- Validación de disponibilidad del Consultorio
                IF EXISTS (
                    SELECT 1 
                    FROM dbo.cita c
                    WHERE c.consultorio_id = @consultorio_id 
                      AND c.sede_id = @sede_id
                      AND c.estado_id NOT IN (SELECT id FROM @ESTADOS_INACTIVOS)
                      AND (c.fecha_hora_inicio < @fecha_hora_fin AND c.fecha_hora_fin > @fecha_hora_inicio)
                )
                BEGIN
                    SELECT 'Error: El consultorio ya está ocupado con otra cita activa en ese horario.' AS Mensaje, 409 AS Codigo;
                    ROLLBACK TRANSACTION; RETURN;
                END
            END
            -- 🔥 SI ES EMERGENCIA: NO VALIDA NADA, SOLO INSERTA 🔥

            -- INSERT (IGUAL PARA TODOS)
            INSERT INTO dbo.cita (paciente_id, odontologo_id, sede_id, consultorio_id, fecha_hora_inicio, fecha_hora_fin, motivo_id, estado_id, creada_por_usuario_id, gcal_event_id, notas)
            VALUES (@paciente_id, @odontologo_id, @sede_id, @consultorio_id, @fecha_hora_inicio, @fecha_hora_fin, @motivo_id, @estado_id, @creada_por_usuario_id, @gcal_event_id, @notas);

            DECLARE @mensaje_resultado VARCHAR(200);
            IF @ES_EMERGENCIA = 1
                SET @mensaje_resultado = 'Cita de EMERGENCIA agendada correctamente (sin validaciones de disponibilidad).';
            ELSE
                SET @mensaje_resultado = 'Cita agendada correctamente.';

            SELECT @mensaje_resultado AS Mensaje, SCOPE_IDENTITY() AS Id;
        END

        ELSE IF @opcion = 'R'
        BEGIN
            SELECT
                c.id,
                c.paciente_id,
                p.nombre + ' ' + p.apellido AS nombre_paciente, 
                c.odontologo_id,
                o.nombre AS nombre_odontologo, 
                c.sede_id,
                s.nombre AS nombre_sede,
                c.consultorio_id,
                co.nombre AS nombre_consultorio,
                c.fecha_hora_inicio,
                c.fecha_hora_fin,
                c.motivo_id,
                mc.nombre AS motivo_nombre, -- 🔥 AGREGADO para ver si es emergencia
                c.estado_id,
                es.nombre AS estado_cita,
                c.notas,
                c.gcal_event_id,
                c.estado_seguimiento,
                c.notas_seguimiento
            FROM dbo.cita c
            INNER JOIN dbo.paciente p ON c.paciente_id = p.id 
            INNER JOIN dbo.odontologo o ON c.odontologo_id = o.id 
            INNER JOIN dbo.sede s ON c.sede_id = s.id 
            INNER JOIN dbo.consultorio co ON c.consultorio_id = co.id
            INNER JOIN dbo.estado_cita es ON c.estado_id = es.id 
            INNER JOIN dbo.motivo_cita mc ON c.motivo_id = mc.id -- 🔥 JOIN agregado
            WHERE (@id IS NULL OR c.id = @id)
              AND (@paciente_id IS NULL OR c.paciente_id = @paciente_id)
              AND (@odontologo_id IS NULL OR c.odontologo_id = @odontologo_id)
              AND (@sede_id IS NULL OR c.sede_id = @sede_id)
              AND (@estado_id IS NULL OR c.estado_id = @estado_id)
            ORDER BY c.fecha_hora_inicio;
        END

        ELSE IF @opcion = 'U'
        BEGIN
            IF @id IS NULL 
            BEGIN
                SELECT 'Error: El ID de la cita es obligatorio para actualizar.' AS Mensaje, 400 AS Codigo;
                ROLLBACK TRANSACTION; RETURN;
            END

            IF NOT EXISTS (SELECT 1 FROM dbo.cita WHERE id = @id)
            BEGIN
                SELECT 'Error: La cita con el ID especificado no existe.' AS Mensaje, 404 AS Codigo;
                ROLLBACK TRANSACTION; RETURN;
            END

            IF @fecha_hora_inicio IS NOT NULL AND @fecha_hora_fin IS NOT NULL AND @fecha_hora_inicio >= @fecha_hora_fin
            BEGIN
                SELECT 'Error: La fecha/hora de inicio debe ser anterior a la fecha/hora de fin.' AS Mensaje, 400 AS Codigo;
                ROLLBACK TRANSACTION; RETURN;
            END

            -- 🔥 DETERMINAR SI LA CITA ACTUAL O LA NUEVA ES EMERGENCIA 🔥
            DECLARE @motivo_actual INT;
            SELECT @motivo_actual = motivo_id FROM dbo.cita WHERE id = @id;
            
            IF ISNULL(@motivo_id, @motivo_actual) = @ID_MOTIVO_EMERGENCIA
            BEGIN
                SET @ES_EMERGENCIA = 1;
            END

            -- Solo validar si NO es emergencia
            IF @ES_EMERGENCIA = 0 AND (@fecha_hora_inicio IS NOT NULL OR @fecha_hora_fin IS NOT NULL OR @odontologo_id IS NOT NULL OR @consultorio_id IS NOT NULL OR @sede_id IS NOT NULL)
            BEGIN
                DECLARE @NewOdontologoId INT = ISNULL(@odontologo_id, (SELECT odontologo_id FROM dbo.cita WHERE id = @id));
                DECLARE @NewConsultorioId INT = ISNULL(@consultorio_id, (SELECT consultorio_id FROM dbo.cita WHERE id = @id));
                DECLARE @NewSedeId INT = ISNULL(@sede_id, (SELECT sede_id FROM dbo.cita WHERE id = @id));
                DECLARE @NewInicio DATETIME = ISNULL(@fecha_hora_inicio, (SELECT fecha_hora_inicio FROM dbo.cita WHERE id = @id));
                DECLARE @NewFin DATETIME = ISNULL(@fecha_hora_fin, (SELECT fecha_hora_fin FROM dbo.cita WHERE id = @id));

                IF EXISTS (SELECT 1 FROM dbo.agenda_bloqueo ab WHERE ab.sede_id = @NewSedeId AND (ab.odontologo_id = @NewOdontologoId OR ab.consultorio_id = @NewConsultorioId) AND (ab.fecha_inicio < @NewFin AND ab.fecha_fin > @NewInicio) AND ab.estado_activo = 1)
                BEGIN
                    SELECT 'Error: El odontólogo o el consultorio tienen un bloqueo de agenda programado en el nuevo horario/sede.' AS Mensaje, 409 AS Codigo;
                    ROLLBACK TRANSACTION; RETURN;
                END

                IF EXISTS (SELECT 1 FROM dbo.cita c WHERE c.odontologo_id = @NewOdontologoId AND c.sede_id = @NewSedeId AND c.estado_id NOT IN (SELECT id FROM @ESTADOS_INACTIVOS) AND c.id <> @id AND (c.fecha_hora_inicio < @NewFin AND c.fecha_hora_fin > @NewInicio))
                BEGIN
                    SELECT 'Error: El odontólogo no está disponible en el nuevo horario/sede.' AS Mensaje, 409 AS Codigo;
                    ROLLBACK TRANSACTION; RETURN;
                END

                IF EXISTS (SELECT 1 FROM dbo.cita c WHERE c.consultorio_id = @NewConsultorioId AND c.sede_id = @NewSedeId AND c.estado_id NOT IN (SELECT id FROM @ESTADOS_INACTIVOS) AND c.id <> @id AND (c.fecha_hora_inicio < @NewFin AND c.fecha_hora_fin > @NewInicio))
                BEGIN
                    SELECT 'Error: El consultorio no está disponible en el nuevo horario/sede.' AS Mensaje, 409 AS Codigo;
                    ROLLBACK TRANSACTION; RETURN;
                END
            END
            
            UPDATE dbo.cita
            SET 
                paciente_id = ISNULL(@paciente_id, paciente_id),
                odontologo_id = ISNULL(@odontologo_id, odontologo_id),
                sede_id = ISNULL(@sede_id, sede_id),
                consultorio_id = ISNULL(@consultorio_id, consultorio_id),
                fecha_hora_inicio = ISNULL(@fecha_hora_inicio, fecha_hora_inicio),
                fecha_hora_fin = ISNULL(@fecha_hora_fin, fecha_hora_fin),
                motivo_id = ISNULL(@motivo_id, motivo_id),
                estado_id = ISNULL(@estado_id, estado_id),
                gcal_event_id = ISNULL(@gcal_event_id, gcal_event_id),
                notas = ISNULL(@notas, notas)
            WHERE id = @id;

            SELECT 'Cita actualizada correctamente.' AS Mensaje;
        END

        ELSE IF @opcion = 'D'
        BEGIN
            IF @id IS NULL 
            BEGIN
                SELECT 'Error: El ID de la cita es obligatorio para cancelar.' AS Mensaje, 400 AS Codigo;
                ROLLBACK TRANSACTION; RETURN;
            END
            
            IF NOT EXISTS (SELECT 1 FROM dbo.cita WHERE id = @id)
            BEGIN
                SELECT 'Error: La cita con el ID especificado no existe.' AS Mensaje, 404 AS Codigo;
                ROLLBACK TRANSACTION; RETURN;
            END

            UPDATE dbo.cita
            SET estado_id = @ESTADO_CANCELADA 
            WHERE id = @id AND estado_id NOT IN (SELECT id FROM @ESTADOS_INACTIVOS); 

            SELECT 'Cita cancelada correctamente.' AS Mensaje;
        END

        ELSE IF @opcion = 'F'
        BEGIN
            IF @id IS NULL
            BEGIN
                SELECT 'Error: El ID de la cita es obligatorio para actualizar el seguimiento.' AS Mensaje, 400 AS Codigo;
                ROLLBACK TRANSACTION; RETURN;
            END

            UPDATE dbo.cita
            SET 
                estado_seguimiento = @estado_seguimiento,
                notas_seguimiento = @notas_seguimiento
            WHERE id = @id;

            SELECT 'Seguimiento de la cita actualizado correctamente.' AS Mensaje, 200 AS Codigo;
        END

        COMMIT TRANSACTION;
    END TRY
    BEGIN CATCH
        IF @@TRANCOUNT > 0
            ROLLBACK TRANSACTION;

        SELECT 'Error interno: ' + ERROR_MESSAGE() AS Mensaje, 500 AS Codigo;
    END CATCH
END
