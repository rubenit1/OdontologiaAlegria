CREATE OR ALTER PROCEDURE sp_actualizar_exploracion_clinica
    @exploracion_id INT,
    @usuario_modificacion_id INT, -- Para auditoría
    
    -- Campos editables
    @palpacion_temporales_maseteros VARCHAR(MAX) = NULL,
    @dolor_cabeza BIT = NULL,
    @dolor_cabeza_obs VARCHAR(MAX) = NULL,
    @palpacion_atm VARCHAR(MAX) = NULL,
    @dolor_oidos BIT = NULL,
    @dolor_oidos_obs VARCHAR(MAX) = NULL,
    @palpacion_cervicales VARCHAR(MAX) = NULL,
    @dolor_cuello BIT = NULL,
    @dolor_cuello_obs VARCHAR(MAX) = NULL,
    @notas_extraoral VARCHAR(MAX) = NULL,
    @guia_canina_derecha VARCHAR(MAX) = NULL,
    @guia_canina_izquierda VARCHAR(MAX) = NULL,
    @guia_anterior VARCHAR(MAX) = NULL,
    @tipo_mordida_id INT = NULL,
    @tejidos_blandos_hallazgo BIT = NULL,
    @tejidos_blandos_obs VARCHAR(MAX) = NULL,
    @encias_hallazgo BIT = NULL,
    @encias_obs VARCHAR(MAX) = NULL,
    @lengua_hallazgo BIT = NULL,
    @lengua_obs VARCHAR(MAX) = NULL,
    @paladar_hallazgo BIT = NULL,
    @paladar_obs VARCHAR(MAX) = NULL,
    @piso_boca_hallazgo BIT = NULL,
    @piso_boca_obs VARCHAR(MAX) = NULL,
    @requiere_escaneo BIT = NULL,
    @requiere_rehabilitacion BIT = NULL,
    @requiere_ortodoncia BIT = NULL,
    @requiere_ateneo BIT = NULL,
    @requiere_radiografias_complementarias BIT = NULL,
    @requiere_odontologia_general BIT = NULL,
    @estudios_complementarios VARCHAR(MAX) = NULL,
    @notas_plan VARCHAR(MAX) = NULL,

    -- P19 (V10): mordida no excluyente, estudios y especialidades
    @mordida_notas VARCHAR(500) = NULL,
    @requiere_rmr BIT = NULL,
    @requiere_cirugia_maxilofacial BIT = NULL,
    @requiere_armonizacion_orofacial BIT = NULL,
    @especialidades_notas VARCHAR(500) = NULL,
    @mordidas dbo.ExploracionMordidaTableType READONLY,
    @mordidas_enviadas BIT = 0,
    @estudios dbo.ExploracionEstudioTableType READONLY,
    @estudios_enviados BIT = 0
AS
BEGIN
    SET NOCOUNT ON;
    BEGIN TRANSACTION;
    BEGIN TRY

        UPDATE exploracion_clinica
        SET 
            palpacion_temporales_maseteros = ISNULL(@palpacion_temporales_maseteros, palpacion_temporales_maseteros),
            DolorCabeza = ISNULL(@dolor_cabeza, DolorCabeza),
            DolorCabezaObs = ISNULL(@dolor_cabeza_obs, DolorCabezaObs),
            palpacion_atm = ISNULL(@palpacion_atm, palpacion_atm),
            DolorOidos = ISNULL(@dolor_oidos, DolorOidos),
            DolorOidosObs = ISNULL(@dolor_oidos_obs, DolorOidosObs),
            palpacion_cervicales = ISNULL(@palpacion_cervicales, palpacion_cervicales),
            DolorCuello = ISNULL(@dolor_cuello, DolorCuello),
            DolorCuelloObs = ISNULL(@dolor_cuello_obs, DolorCuelloObs),
            NotasExtraoral = ISNULL(@notas_extraoral, NotasExtraoral),
            guia_canina_derecha = ISNULL(@guia_canina_derecha, guia_canina_derecha),
            guia_canina_izquierda = ISNULL(@guia_canina_izquierda, guia_canina_izquierda),
            guia_anterior = ISNULL(@guia_anterior, guia_anterior),
            tipo_mordida_id = ISNULL(@tipo_mordida_id, tipo_mordida_id),
            tejidos_blandos_hallazgo = ISNULL(@tejidos_blandos_hallazgo, tejidos_blandos_hallazgo),
            tejidos_blandos_obs = ISNULL(@tejidos_blandos_obs, tejidos_blandos_obs),
            encias_hallazgo = ISNULL(@encias_hallazgo, encias_hallazgo),
            encias_obs = ISNULL(@encias_obs, encias_obs),
            lengua_hallazgo = ISNULL(@lengua_hallazgo, lengua_hallazgo),
            lengua_obs = ISNULL(@lengua_obs, lengua_obs),
            paladar_hallazgo = ISNULL(@paladar_hallazgo, paladar_hallazgo),
            paladar_obs = ISNULL(@paladar_obs, paladar_obs),
            piso_boca_hallazgo = ISNULL(@piso_boca_hallazgo, piso_boca_hallazgo),
            piso_boca_obs = ISNULL(@piso_boca_obs, piso_boca_obs),
            requiere_escaneo = ISNULL(@requiere_escaneo, requiere_escaneo),
            requiere_rehabilitacion = ISNULL(@requiere_rehabilitacion, requiere_rehabilitacion),
            requiere_ortodoncia = ISNULL(@requiere_ortodoncia, requiere_ortodoncia),
            requiere_ateneo = ISNULL(@requiere_ateneo, requiere_ateneo),
            RequiereRadiografiasComplementarias = ISNULL(@requiere_radiografias_complementarias, RequiereRadiografiasComplementarias),
            RequiereOdontologiaGeneral = ISNULL(@requiere_odontologia_general, RequiereOdontologiaGeneral),
            estudios_complementarios = ISNULL(@estudios_complementarios, estudios_complementarios),
            NotasPlan = ISNULL(@notas_plan, NotasPlan),
            MordidaNotas = ISNULL(@mordida_notas, MordidaNotas),
            RequiereRmr = ISNULL(@requiere_rmr, RequiereRmr),
            RequiereCirugiaMaxilofacial = ISNULL(@requiere_cirugia_maxilofacial, RequiereCirugiaMaxilofacial),
            RequiereArmonizacionOrofacial = ISNULL(@requiere_armonizacion_orofacial, RequiereArmonizacionOrofacial),
            EspecialidadesNotas = ISNULL(@especialidades_notas, EspecialidadesNotas),
            
            -- Auditoría
            modificado_por_usuario_id = @usuario_modificacion_id,
            fecha_modificacion = GETDATE()
        WHERE 
            id = @exploracion_id;

        -- P19: marcas de mordida y estudios (misma transacción)
        DECLARE @codigo_marcas INT, @mensaje_marcas VARCHAR(200);
        EXEC dbo.sp_guardar_marcas_exploracion
            @exploracion_id      = @exploracion_id,
            @mordidas            = @mordidas,
            @mordidas_enviadas   = @mordidas_enviadas,
            @tipo_mordida_legado = @tipo_mordida_id,
            @estudios            = @estudios,
            @estudios_enviados   = @estudios_enviados,
            @codigo              = @codigo_marcas OUTPUT,
            @mensaje             = @mensaje_marcas OUTPUT;

        IF @codigo_marcas >= 400
        BEGIN
            ROLLBACK TRANSACTION;
            SELECT @mensaje_marcas AS Mensaje, @codigo_marcas AS Codigo;
            RETURN;
        END

        COMMIT TRANSACTION;
        SELECT 'Exploración actualizada correctamente.' AS Mensaje, 200 AS Codigo;

    END TRY
    BEGIN CATCH
        ROLLBACK TRANSACTION;
        SELECT 'Error: ' + ERROR_MESSAGE() AS Mensaje, 500 AS Codigo;
    END CATCH
END;
