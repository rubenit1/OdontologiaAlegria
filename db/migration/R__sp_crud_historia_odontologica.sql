-- 3. STORED PROCEDURE CON FORMATO DE ERRORES PROFESIONAL
CREATE OR ALTER PROCEDURE [dbo].[sp_crud_historia_odontologica]
    @opcion CHAR(1),
    @id INT = NULL,
    @paciente_id INT = NULL,
    @experiencia_anterior VARCHAR(20) = NULL,
    @motivo_emergencia BIT = 0,
    @motivo_consulta_general BIT = 0,
    @motivo_implantes BIT = 0,
    @motivo_rehabilitacion BIT = 0,
    @motivo_ortodoncia BIT = 0,
    @motivo_cirugia BIT = 0,
    @motivo_estetica BIT = 0,
    @motivo_operatoria BIT = 0,
    @motivo_endodoncia BIT = 0,
    @motivo_periodoncia BIT = 0,
    @motivo_laser BIT = 0,
    @satisfecho_apariencia BIT = NULL,
    @satisfecho_apariencia_desc VARCHAR(500) = NULL,
    @presenta_dolor BIT = NULL,
    @sensibilidad_frio_calor_dulce BIT = NULL,
    @sangrado_encias BIT = NULL,
    @mal_sabor_aliento BIT = NULL,
    @dientes_flojos_movilidad BIT = NULL,
    @comida_atrapada BIT = NULL,
    @aprieta_rechina_dientes BIT = NULL,
    @respira_nariz BIT = NULL,
    @cepillado_diario INT = NULL,
    @usa_hilo_dental BIT = NULL,
    @observaciones VARCHAR(1000) = NULL,
    @usuario VARCHAR(60) = NULL
AS
BEGIN
    SET NOCOUNT ON;

    -- ==================== CREATE ====================
    IF @opcion = 'C'
    BEGIN
        IF @paciente_id IS NULL 
        BEGIN 
            SELECT 'Error: El ID del paciente es obligatorio.' AS Mensaje, 400 AS Codigo; 
            RETURN; 
        END

        IF EXISTS (SELECT 1 FROM historia_odontologica WHERE paciente_id = @paciente_id AND estado = 1)
        BEGIN
            SELECT 'Error: Ya existe una historia odontológica activa para este paciente.' AS Mensaje, 409 AS Codigo;
            RETURN;
        END

        BEGIN TRY
            INSERT INTO historia_odontologica (
                paciente_id, experiencia_anterior, motivo_emergencia, motivo_consulta_general, 
                motivo_implantes, motivo_rehabilitacion, motivo_ortodoncia, motivo_cirugia, 
                motivo_estetica, motivo_operatoria, motivo_endodoncia, motivo_periodoncia, motivo_laser,
                satisfecho_apariencia, satisfecho_apariencia_desc, presenta_dolor, sensibilidad_frio_calor_dulce,
                sangrado_encias, mal_sabor_aliento, dientes_flojos_movilidad, comida_atrapada,
                aprieta_rechina_dientes, respira_nariz, cepillado_diario, usa_hilo_dental, observaciones,
                usuario_creacion
            )
            VALUES (
                @paciente_id, @experiencia_anterior, @motivo_emergencia, @motivo_consulta_general,
                @motivo_implantes, @motivo_rehabilitacion, @motivo_ortodoncia, @motivo_cirugia,
                @motivo_estetica, @motivo_operatoria, @motivo_endodoncia, @motivo_periodoncia, @motivo_laser,
                @satisfecho_apariencia, @satisfecho_apariencia_desc, @presenta_dolor, @sensibilidad_frio_calor_dulce,
                @sangrado_encias, @mal_sabor_aliento, @dientes_flojos_movilidad, @comida_atrapada,
                @aprieta_rechina_dientes, @respira_nariz, @cepillado_diario, @usa_hilo_dental, @observaciones,
                @usuario
            );
            
            SELECT SCOPE_IDENTITY() AS id, 'Historia odontológica creada exitosamente.' AS Mensaje, 201 AS Codigo;
        END TRY
        BEGIN CATCH
            SELECT 'Error al crear: ' + ERROR_MESSAGE() AS Mensaje, 500 AS Codigo;
        END CATCH
    END

    -- ==================== UPDATE ====================
    ELSE IF @opcion = 'U'
    BEGIN
        IF NOT EXISTS (SELECT 1 FROM historia_odontologica WHERE id = @id)
        BEGIN
            SELECT 'Error: Registro no encontrado.' AS Mensaje, 404 AS Codigo;
            RETURN;
        END

        BEGIN TRY
            UPDATE historia_odontologica SET
                experiencia_anterior = @experiencia_anterior,
                motivo_emergencia = @motivo_emergencia, motivo_consulta_general = @motivo_consulta_general,
                motivo_implantes = @motivo_implantes, motivo_rehabilitacion = @motivo_rehabilitacion,
                motivo_ortodoncia = @motivo_ortodoncia, motivo_cirugia = @motivo_cirugia,
                motivo_estetica = @motivo_estetica, motivo_operatoria = @motivo_operatoria,
                motivo_endodoncia = @motivo_endodoncia, motivo_periodoncia = @motivo_periodoncia,
                motivo_laser = @motivo_laser,
                satisfecho_apariencia = @satisfecho_apariencia, satisfecho_apariencia_desc = @satisfecho_apariencia_desc,
                presenta_dolor = @presenta_dolor, sensibilidad_frio_calor_dulce = @sensibilidad_frio_calor_dulce,
                sangrado_encias = @sangrado_encias, mal_sabor_aliento = @mal_sabor_aliento,
                dientes_flojos_movilidad = @dientes_flojos_movilidad, comida_atrapada = @comida_atrapada,
                aprieta_rechina_dientes = @aprieta_rechina_dientes, respira_nariz = @respira_nariz,
                cepillado_diario = @cepillado_diario, usa_hilo_dental = @usa_hilo_dental,
                observaciones = @observaciones,
                usuario_modifico = @usuario, fecha_modifico = GETDATE()
            WHERE id = @id;
            
            SELECT @id AS id, 'Historia odontológica actualizada correctamente.' AS Mensaje, 204 AS Codigo;
        END TRY
        BEGIN CATCH
            SELECT 'Error al actualizar: ' + ERROR_MESSAGE() AS Mensaje, 500 AS Codigo;
        END CATCH
    END

    -- ==================== READ ====================
    ELSE IF @opcion = 'G'
    BEGIN
        SELECT * FROM historia_odontologica WHERE paciente_id = @paciente_id AND estado = 1;
    END
END
