CREATE OR ALTER PROCEDURE [dbo].[sp_crud_antecedente_medico]
    @opcion CHAR(1),
    @id INT = NULL,
    @paciente_id INT = NULL,
    @enf_sistemicas BIT = NULL,
    @enf_sistemicas_desc NVARCHAR(1000) = NULL,
    @medicamentos_regular NVARCHAR(1000) = NULL,
    @trat_bifosfonatos BIT = NULL,
    @trat_bifosfonatos_desc NVARCHAR(1000) = NULL,
    @alergias BIT = NULL,
    @alergias_desc NVARCHAR(1000) = NULL,
    @embarazada BIT = NULL,
    @embarazada_meses INT = NULL,
    @habitos_fuma BIT = NULL,
    @habitos_alcohol BIT = NULL,
    @habitos_unas BIT = NULL,
    @habitos_rechina BIT = NULL,
    @habitos_sustancias BIT = NULL,
    @habitos_otro_desc NVARCHAR(500) = NULL,
    
    -- DOLOR DE CABEZA (ACTUALIZADO)
    @dolor_cabeza BIT = NULL,
    @dolor_cabeza_region_frontal BIT = NULL,
    @dolor_cabeza_region_temporal BIT = NULL,
    @dolor_cabeza_region_occipital BIT = NULL,
    @dolor_cabeza_frecuencia VARCHAR(100) = NULL,
    
    @dolor_oido BIT = NULL,
    @dolor_oido_desc NVARCHAR(500) = NULL,
    @dolor_cuello BIT = NULL,
    @dolor_cuello_desc NVARCHAR(500) = NULL,
    @usuario VARCHAR(60) = NULL,
    
    -- DIABETES
    @diabetes BIT = NULL,
    @diabetes_valor_preprandial DECIMAL(5,2) = NULL,
    @diabetes_valor_postprandial DECIMAL(5,2) = NULL,
    @diabetes_obs NVARCHAR(500) = NULL,
    
    -- PRESIÓN ARTERIAL
    @presion_arterial BIT = NULL,
    @presion_tipo VARCHAR(20) = NULL,
    @presion_rango_actual VARCHAR(20) = NULL,
    @presion_controlado BIT = NULL,
    @presion_control_descripcion VARCHAR(500) = NULL,
    
    -- OTROS PADECIMIENTOS
    @cardiopatias VARCHAR(300) = NULL,
    @problemas_hepaticos_renales VARCHAR(300) = NULL,
    @alteraciones_sanguineas VARCHAR(300) = NULL,
    @alteraciones_hormonales VARCHAR(300) = NULL,
    @osteoporosis VARCHAR(300) = NULL,
    @artitis_reumatismo VARCHAR(300) = NULL,
    @gastritis_reflujo_desc VARCHAR(300) = NULL,
    @problemas_nerviosos_desc VARCHAR(300) = NULL,
    @asma_problemas_respiratorios_desc VARCHAR(300) = NULL,
    @otros_padecimientos_desc VARCHAR(500) = NULL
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

        IF EXISTS (SELECT 1 FROM antecedente_medico WHERE paciente_id = @paciente_id AND estado = 1)
        BEGIN
            SELECT 'Error: Ya existe un antecedente médico activo para este paciente.' AS Mensaje, 409 AS Codigo;
            RETURN;
        END

        BEGIN TRY
            INSERT INTO antecedente_medico (
                paciente_id,
                enf_sistemicas, enf_sistemicas_desc, medicamentos_regular,
                trat_bifosfonatos, trat_bifosfonatos_desc,
                alergias, alergias_desc,
                embarazada, embarazada_meses,
                habitos_fuma, habitos_alcohol, habitos_unas, habitos_rechina, habitos_sustancias, habitos_otro_desc,
                dolor_cabeza, dolor_cabeza_region_frontal, dolor_cabeza_region_temporal, dolor_cabeza_region_occipital, dolor_cabeza_frecuencia,
                dolor_oido, dolor_oido_desc, dolor_cuello, dolor_cuello_desc,
                diabetes, diabetes_valor_preprandial, diabetes_valor_postprandial, diabetes_obs,
                presion_arterial, presion_tipo, presion_rango_actual, presion_controlado, presion_control_descripcion,
                cardiopatias, problemas_hepaticos_renales, alteraciones_sanguineas, alteraciones_hormonales,
                osteoporosis, artitis_reumatismo, gastritis_reflujo_desc, problemas_nerviosos_desc,
                asma_problemas_respiratorios_desc, otros_padecimientos_desc,
                estado, usuario_creacion, fecha_creacion
            )
            VALUES (
                @paciente_id,
                ISNULL(@enf_sistemicas, 0), @enf_sistemicas_desc, @medicamentos_regular,
                ISNULL(@trat_bifosfonatos, 0), @trat_bifosfonatos_desc,
                ISNULL(@alergias, 0), @alergias_desc,
                @embarazada, @embarazada_meses,
                ISNULL(@habitos_fuma, 0), ISNULL(@habitos_alcohol, 0), ISNULL(@habitos_unas, 0),
                ISNULL(@habitos_rechina, 0), ISNULL(@habitos_sustancias, 0), @habitos_otro_desc,
                ISNULL(@dolor_cabeza, 0), @dolor_cabeza_region_frontal, @dolor_cabeza_region_temporal, 
                @dolor_cabeza_region_occipital, @dolor_cabeza_frecuencia,
                ISNULL(@dolor_oido, 0), @dolor_oido_desc,
                ISNULL(@dolor_cuello, 0), @dolor_cuello_desc,
                ISNULL(@diabetes, 0), @diabetes_valor_preprandial, @diabetes_valor_postprandial, @diabetes_obs,
                ISNULL(@presion_arterial, 0), @presion_tipo, @presion_rango_actual, @presion_controlado, @presion_control_descripcion,
                @cardiopatias, @problemas_hepaticos_renales, @alteraciones_sanguineas, @alteraciones_hormonales,
                @osteoporosis, @artitis_reumatismo, @gastritis_reflujo_desc, @problemas_nerviosos_desc,
                @asma_problemas_respiratorios_desc, @otros_padecimientos_desc,
                1, @usuario, GETDATE()
            );

            DECLARE @nuevo_id INT = SCOPE_IDENTITY();
            SELECT @nuevo_id AS id, 'Antecedente médico creado exitosamente.' AS Mensaje, 201 AS Codigo;
        END TRY
        BEGIN CATCH
            SELECT 'Error al crear el antecedente médico: ' + ERROR_MESSAGE() AS Mensaje, 500 AS Codigo;
        END CATCH
    END

    -- ==================== READ ====================
    ELSE IF @opcion = 'R'
    BEGIN
        SELECT 
            id, paciente_id AS pacienteId,
            enf_sistemicas AS enfSistemicas, enf_sistemicas_desc AS enfSistemicasDesc,
            medicamentos_regular AS medicamentosRegular,
            trat_bifosfonatos AS tratamientoBifosfonatos, trat_bifosfonatos_desc AS tratamientoBifosfonatosDesc,
            alergias, alergias_desc AS alergiasDesc,
            embarazada, embarazada_meses AS embarazadaMeses,
            habitos_fuma AS habitosFuma, habitos_alcohol AS habitosAlcohol, habitos_unas AS habitosUnas,
            habitos_rechina AS habitosRechina, habitos_sustancias AS habitosSustancias, habitos_otro_desc AS habitosOtroDesc,
            dolor_cabeza AS dolorCabeza,
            dolor_cabeza_region_frontal AS dolorCabezaRegionFrontal,
            dolor_cabeza_region_temporal AS dolorCabezaRegionTemporal,
            dolor_cabeza_region_occipital AS dolorCabezaRegionOccipital,
            dolor_cabeza_frecuencia AS dolorCabezaFrecuencia,
            dolor_oido AS dolorOido, dolor_oido_desc AS dolorOidoDesc,
            dolor_cuello AS dolorCuello, dolor_cuello_desc AS dolorCuelloDesc,
            diabetes, diabetes_valor_preprandial AS diabetesValorPreprandial,
            diabetes_valor_postprandial AS diabetesValorPostprandial, diabetes_obs AS diabetesObs,
            presion_arterial AS presionArterial, presion_tipo AS presionTipo,
            presion_rango_actual AS presionRangoActual, presion_controlado AS presionControlado,
            presion_control_descripcion AS presionControlDescripcion,
            cardiopatias, problemas_hepaticos_renales AS problemasHepaticosRenales,
            alteraciones_sanguineas AS alteracionesSanguineas, alteraciones_hormonales AS alteracionesHormonales,
            osteoporosis, artitis_reumatismo AS artitisReumatismo,
            gastritis_reflujo_desc AS gastritisReflujoDesc, problemas_nerviosos_desc AS problemasNerviososDesc,
            asma_problemas_respiratorios_desc AS asmaProblemasRespiratoriosDesc,
            otros_padecimientos_desc AS otrosPadecimientosDesc,
            estado
        FROM antecedente_medico
        WHERE estado = 1;
    END

    -- ==================== UPDATE ====================
    ELSE IF @opcion = 'U'
    BEGIN
        IF @id IS NULL
        BEGIN
            SELECT 'Error: El ID del antecedente médico es obligatorio para actualizar.' AS Mensaje, 400 AS Codigo;
            RETURN;
        END

        IF NOT EXISTS (SELECT 1 FROM antecedente_medico WHERE id = @id)
        BEGIN
            SELECT 'Error: El antecedente médico no existe.' AS Mensaje, 404 AS Codigo;
            RETURN;
        END

        BEGIN TRY
            UPDATE antecedente_medico
            SET
                enf_sistemicas = ISNULL(@enf_sistemicas, enf_sistemicas),
                enf_sistemicas_desc = ISNULL(@enf_sistemicas_desc, enf_sistemicas_desc),
                medicamentos_regular = ISNULL(@medicamentos_regular, medicamentos_regular),
                trat_bifosfonatos = ISNULL(@trat_bifosfonatos, trat_bifosfonatos),
                trat_bifosfonatos_desc = ISNULL(@trat_bifosfonatos_desc, trat_bifosfonatos_desc),
                alergias = ISNULL(@alergias, alergias),
                alergias_desc = ISNULL(@alergias_desc, alergias_desc),
                embarazada = ISNULL(@embarazada, embarazada),
                embarazada_meses = ISNULL(@embarazada_meses, embarazada_meses),
                habitos_fuma = ISNULL(@habitos_fuma, habitos_fuma),
                habitos_alcohol = ISNULL(@habitos_alcohol, habitos_alcohol),
                habitos_unas = ISNULL(@habitos_unas, habitos_unas),
                habitos_rechina = ISNULL(@habitos_rechina, habitos_rechina),
                habitos_sustancias = ISNULL(@habitos_sustancias, habitos_sustancias),
                habitos_otro_desc = ISNULL(@habitos_otro_desc, habitos_otro_desc),
                dolor_cabeza = ISNULL(@dolor_cabeza, dolor_cabeza),
                dolor_cabeza_region_frontal = ISNULL(@dolor_cabeza_region_frontal, dolor_cabeza_region_frontal),
                dolor_cabeza_region_temporal = ISNULL(@dolor_cabeza_region_temporal, dolor_cabeza_region_temporal),
                dolor_cabeza_region_occipital = ISNULL(@dolor_cabeza_region_occipital, dolor_cabeza_region_occipital),
                dolor_cabeza_frecuencia = ISNULL(@dolor_cabeza_frecuencia, dolor_cabeza_frecuencia),
                dolor_oido = ISNULL(@dolor_oido, dolor_oido),
                dolor_oido_desc = ISNULL(@dolor_oido_desc, dolor_oido_desc),
                dolor_cuello = ISNULL(@dolor_cuello, dolor_cuello),
                dolor_cuello_desc = ISNULL(@dolor_cuello_desc, dolor_cuello_desc),
                diabetes = ISNULL(@diabetes, diabetes),
                diabetes_valor_preprandial = ISNULL(@diabetes_valor_preprandial, diabetes_valor_preprandial),
                diabetes_valor_postprandial = ISNULL(@diabetes_valor_postprandial, diabetes_valor_postprandial),
                diabetes_obs = ISNULL(@diabetes_obs, diabetes_obs),
                presion_arterial = ISNULL(@presion_arterial, presion_arterial),
                presion_tipo = ISNULL(@presion_tipo, presion_tipo),
                presion_rango_actual = ISNULL(@presion_rango_actual, presion_rango_actual),
                presion_controlado = ISNULL(@presion_controlado, presion_controlado),
                presion_control_descripcion = ISNULL(@presion_control_descripcion, presion_control_descripcion),
                cardiopatias = ISNULL(@cardiopatias, cardiopatias),
                problemas_hepaticos_renales = ISNULL(@problemas_hepaticos_renales, problemas_hepaticos_renales),
                alteraciones_sanguineas = ISNULL(@alteraciones_sanguineas, alteraciones_sanguineas),
                alteraciones_hormonales = ISNULL(@alteraciones_hormonales, alteraciones_hormonales),
                osteoporosis = ISNULL(@osteoporosis, osteoporosis),
                artitis_reumatismo = ISNULL(@artitis_reumatismo, artitis_reumatismo),
                gastritis_reflujo_desc = ISNULL(@gastritis_reflujo_desc, gastritis_reflujo_desc),
                problemas_nerviosos_desc = ISNULL(@problemas_nerviosos_desc, problemas_nerviosos_desc),
                asma_problemas_respiratorios_desc = ISNULL(@asma_problemas_respiratorios_desc, asma_problemas_respiratorios_desc),
                otros_padecimientos_desc = ISNULL(@otros_padecimientos_desc, otros_padecimientos_desc),
                usuario_modifico = @usuario,
                fecha_modifico = GETDATE()
            WHERE id = @id;

            SELECT 'Antecedente médico actualizado correctamente.' AS Mensaje, 204 AS Codigo;
        END TRY
        BEGIN CATCH
            SELECT 'Error al actualizar el antecedente médico: ' + ERROR_MESSAGE() AS Mensaje, 500 AS Codigo;
        END CATCH
    END

    -- ==================== DELETE ====================
    ELSE IF @opcion = 'D'
    BEGIN
        IF @id IS NULL
        BEGIN
            SELECT 'Error: El ID del antecedente médico es obligatorio para eliminar.' AS Mensaje, 400 AS Codigo;
            RETURN;
        END

        IF NOT EXISTS (SELECT 1 FROM antecedente_medico WHERE id = @id)
        BEGIN
            SELECT 'Error: El antecedente médico no existe.' AS Mensaje, 404 AS Codigo;
            RETURN;
        END

        BEGIN TRY
            UPDATE antecedente_medico
            SET estado = 0,
                usuario_modifico = @usuario,
                fecha_modifico = GETDATE()
            WHERE id = @id;

            SELECT 'Antecedente médico eliminado correctamente.' AS Mensaje, 204 AS Codigo;
        END TRY
        BEGIN CATCH
            SELECT 'Error al eliminar el antecedente médico: ' + ERROR_MESSAGE() AS Mensaje, 500 AS Codigo;
        END CATCH
    END

    -- ==================== GET BY PACIENTE ====================
    ELSE IF @opcion = 'G'
    BEGIN
        IF @paciente_id IS NULL
        BEGIN
            SELECT 'Error: El ID del paciente es obligatorio.' AS Mensaje, 400 AS Codigo;
            RETURN;
        END

        SELECT 
            id, paciente_id AS pacienteId,
            enf_sistemicas AS enfSistemicas, enf_sistemicas_desc AS enfSistemicasDesc,
            medicamentos_regular AS medicamentosRegular,
            trat_bifosfonatos AS tratamientoBifosfonatos, trat_bifosfonatos_desc AS tratamientoBifosfonatosDesc,
            alergias, alergias_desc AS alergiasDesc,
            embarazada, embarazada_meses AS embarazadaMeses,
            habitos_fuma AS habitosFuma, habitos_alcohol AS habitosAlcohol, habitos_unas AS habitosUnas,
            habitos_rechina AS habitosRechina, habitos_sustancias AS habitosSustancias, habitos_otro_desc AS habitosOtroDesc,
            dolor_cabeza AS dolorCabeza,
            dolor_cabeza_region_frontal AS dolorCabezaRegionFrontal,
            dolor_cabeza_region_temporal AS dolorCabezaRegionTemporal,
            dolor_cabeza_region_occipital AS dolorCabezaRegionOccipital,
            dolor_cabeza_frecuencia AS dolorCabezaFrecuencia,
            dolor_oido AS dolorOido, dolor_oido_desc AS dolorOidoDesc,
            dolor_cuello AS dolorCuello, dolor_cuello_desc AS dolorCuelloDesc,
            diabetes, diabetes_valor_preprandial AS diabetesValorPreprandial,
            diabetes_valor_postprandial AS diabetesValorPostprandial, diabetes_obs AS diabetesObs,
            presion_arterial AS presionArterial, presion_tipo AS presionTipo,
            presion_rango_actual AS presionRangoActual, presion_controlado AS presionControlado,
            presion_control_descripcion AS presionControlDescripcion,
            cardiopatias, problemas_hepaticos_renales AS problemasHepaticosRenales,
            alteraciones_sanguineas AS alteracionesSanguineas, alteraciones_hormonales AS alteracionesHormonales,
            osteoporosis, artitis_reumatismo AS artitisReumatismo,
            gastritis_reflujo_desc AS gastritisReflujoDesc, problemas_nerviosos_desc AS problemasNerviososDesc,
            asma_problemas_respiratorios_desc AS asmaProblemasRespiratoriosDesc,
            otros_padecimientos_desc AS otrosPadecimientosDesc,
            estado
        FROM antecedente_medico
        WHERE paciente_id = @paciente_id AND estado = 1;
    END

    -- ==================== GET BY ID ====================
    ELSE IF @opcion = 'I'
    BEGIN
        IF @id IS NULL
        BEGIN
            SELECT 'Error: El ID del antecedente médico es obligatorio.' AS Mensaje, 400 AS Codigo;
            RETURN;
        END

        SELECT 
            id, paciente_id AS pacienteId,
            enf_sistemicas AS enfSistemicas, enf_sistemicas_desc AS enfSistemicasDesc,
            medicamentos_regular AS medicamentosRegular,
            trat_bifosfonatos AS tratamientoBifosfonatos, trat_bifosfonatos_desc AS tratamientoBifosfonatosDesc,
            alergias, alergias_desc AS alergiasDesc,
            embarazada, embarazada_meses AS embarazadaMeses,
            habitos_fuma AS habitosFuma, habitos_alcohol AS habitosAlcohol, habitos_unas AS habitosUnas,
            habitos_rechina AS habitosRechina, habitos_sustancias AS habitosSustancias, habitos_otro_desc AS habitosOtroDesc,
            dolor_cabeza AS dolorCabeza,
            dolor_cabeza_region_frontal AS dolorCabezaRegionFrontal,
            dolor_cabeza_region_temporal AS dolorCabezaRegionTemporal,
            dolor_cabeza_region_occipital AS dolorCabezaRegionOccipital,
            dolor_cabeza_frecuencia AS dolorCabezaFrecuencia,
            dolor_oido AS dolorOido, dolor_oido_desc AS dolorOidoDesc,
            dolor_cuello AS dolorCuello, dolor_cuello_desc AS dolorCuelloDesc,
            diabetes, diabetes_valor_preprandial AS diabetesValorPreprandial,
            diabetes_valor_postprandial AS diabetesValorPostprandial, diabetes_obs AS diabetesObs,
            presion_arterial AS presionArterial, presion_tipo AS presionTipo,
            presion_rango_actual AS presionRangoActual, presion_controlado AS presionControlado,
            presion_control_descripcion AS presionControlDescripcion,
            cardiopatias, problemas_hepaticos_renales AS problemasHepaticosRenales,
            alteraciones_sanguineas AS alteracionesSanguineas, alteraciones_hormonales AS alteracionesHormonales,
            osteoporosis, artitis_reumatismo AS artitisReumatismo,
            gastritis_reflujo_desc AS gastritisReflujoDesc, problemas_nerviosos_desc AS problemasNerviososDesc,
            asma_problemas_respiratorios_desc AS asmaProblemasRespiratoriosDesc,
            otros_padecimientos_desc AS otrosPadecimientosDesc,
            estado
        FROM antecedente_medico
        WHERE id = @id;
    END

    ELSE
    BEGIN
        SELECT 'Error: Opción no válida. Use C, R, U, D, G o I.' AS Mensaje, 400 AS Codigo;
    END
END
