CREATE OR ALTER PROCEDURE [dbo].[sp_crear_exploracion_clinica]
    -- Parámetros del formulario
    @cita_id INT,
    -- @paciente_id INT, --  YA NO SE RECIBE

    @palpacion_temporales_maseteros VARCHAR(MAX) = NULL,
    @dolor_cabeza                   BIT = 0,
    @dolor_cabeza_obs               VARCHAR(MAX) = NULL,
    @palpacion_atm                  VARCHAR(MAX) = NULL,
    @dolor_oidos                    BIT = 0,
    @dolor_oidos_obs                VARCHAR(MAX) = NULL,
    @palpacion_cervicales           VARCHAR(MAX) = NULL,
    @dolor_cuello                   BIT = 0,
    @dolor_cuello_obs               VARCHAR(MAX) = NULL,
    @notas_extraoral                VARCHAR(MAX) = NULL,
    @guia_canina_derecha            VARCHAR(MAX) = NULL,
    @guia_canina_izquierda          VARCHAR(MAX) = NULL,
    @guia_anterior                  VARCHAR(MAX) = NULL,
    @tipo_mordida_id                INT = NULL,
    @tejidos_blandos_hallazgo       BIT = 0,
    @tejidos_blandos_obs            VARCHAR(MAX) = NULL,
    @encias_hallazgo                BIT = 0,
    @encias_obs                     VARCHAR(MAX) = NULL,
    @lengua_hallazgo                BIT = 0,
    @lengua_obs                     VARCHAR(MAX) = NULL,
    @paladar_hallazgo               BIT = 0,
    @paladar_obs                    VARCHAR(MAX) = NULL,
    @piso_boca_hallazgo             BIT = 0,
    @piso_boca_obs                  VARCHAR(MAX) = NULL,
    @requiere_escaneo               BIT = 0,
    @requiere_rehabilitacion        BIT = 0,
    @requiere_ortodoncia            BIT = 0,
    @requiere_ateneo                BIT = 0,
    @requiere_radiografias_complementarias BIT = 0,
    @requiere_odontologia_general          BIT = 0,
    @estudios_complementarios       VARCHAR(MAX) = NULL,
    @notas_plan                     VARCHAR(MAX) = NULL,

    -- P19 (V10): mordida no excluyente, estudios y especialidades
    @mordida_notas                  VARCHAR(500) = NULL,
    @requiere_rmr                   BIT = 0,
    @requiere_cirugia_maxilofacial  BIT = 0,
    @requiere_armonizacion_orofacial BIT = 0,
    @especialidades_notas           VARCHAR(500) = NULL,
    @mordidas                       dbo.ExploracionMordidaTableType READONLY,
    @mordidas_enviadas              BIT = 0,
    @estudios                       dbo.ExploracionEstudioTableType READONLY,
    @estudios_enviados              BIT = 0,

    -- Auditoría
    @creado_por_usuario_id INT,

    -- Salida
    @exploracion_id INT OUTPUT
AS
BEGIN
    SET NOCOUNT ON;

    BEGIN TRANSACTION;
    BEGIN TRY

        -- Variable interna para el paciente
        DECLARE @paciente_id_interno INT;

-- 1. Buscar la cita y obtener el paciente
-- Se permiten: 1 = Agendada, 2 = Confirmada, 5 = Reagendado
-- No se permiten: 3 = Finalizada, 4 = Cancelada
SELECT 
    @paciente_id_interno = c.paciente_id
FROM cita c
WHERE c.id = @cita_id
  AND c.estado_id NOT IN (3, 4);

        IF @paciente_id_interno IS NULL
        BEGIN
            SELECT 'Error: La cita no existe, está cancelada o no está activa.' AS Mensaje, 404 AS Codigo;
            ROLLBACK TRANSACTION;
            RETURN;
        END

        -- 2. Validar que no exista ya una exploración activa para esta cita
        IF EXISTS (
            SELECT 1 
            FROM exploracion_clinica 
            WHERE cita_id = @cita_id 
              AND estado = 1
        )
        BEGIN
            SELECT 'Error: Ya existe una exploración clínica activa para esta cita.' AS Mensaje, 409 AS Codigo;
            ROLLBACK TRANSACTION;
            RETURN;
        END

        -- 3. Insertar exploración clínica con auditoría
        INSERT INTO exploracion_clinica (
            cita_id,
            paciente_id,
            palpacion_temporales_maseteros,
            DolorCabeza,
            DolorCabezaObs,
            palpacion_atm,
            DolorOidos,
            DolorOidosObs,
            palpacion_cervicales,
            DolorCuello,
            DolorCuelloObs,
            NotasExtraoral,
            guia_canina_derecha,
            guia_canina_izquierda,
            guia_anterior,
            tipo_mordida_id,
            tejidos_blandos_hallazgo,
            tejidos_blandos_obs,
            encias_hallazgo,
            encias_obs,
            lengua_hallazgo,
            lengua_obs,
            paladar_hallazgo,
            paladar_obs,
            piso_boca_hallazgo,
            piso_boca_obs,
            requiere_escaneo,
            requiere_rehabilitacion,
            requiere_ortodoncia,
            requiere_ateneo,
            RequiereRadiografiasComplementarias,
            RequiereOdontologiaGeneral,
            estudios_complementarios,
            NotasPlan,
            MordidaNotas,
            RequiereRmr,
            RequiereCirugiaMaxilofacial,
            RequiereArmonizacionOrofacial,
            EspecialidadesNotas,
            creado_por_usuario_id,
            fecha_creacion,
            estado
        )
        VALUES (
            @cita_id,
            @paciente_id_interno,               -- viene de la tabla cita
            @palpacion_temporales_maseteros,
            @dolor_cabeza,
            @dolor_cabeza_obs,
            @palpacion_atm,
            @dolor_oidos,
            @dolor_oidos_obs,
            @palpacion_cervicales,
            @dolor_cuello,
            @dolor_cuello_obs,
            @notas_extraoral,
            @guia_canina_derecha,
            @guia_canina_izquierda,
            @guia_anterior,
            @tipo_mordida_id,
            @tejidos_blandos_hallazgo,
            @tejidos_blandos_obs,
            @encias_hallazgo,
            @encias_obs,
            @lengua_hallazgo,
            @lengua_obs,
            @paladar_hallazgo,
            @paladar_obs,
            @piso_boca_hallazgo,
            @piso_boca_obs,
            @requiere_escaneo,
            @requiere_rehabilitacion,
            @requiere_ortodoncia,
            @requiere_ateneo,
            @requiere_radiografias_complementarias,
            @requiere_odontologia_general,
            @estudios_complementarios,
            @notas_plan,
            @mordida_notas,
            ISNULL(@requiere_rmr, 0),
            ISNULL(@requiere_cirugia_maxilofacial, 0),
            ISNULL(@requiere_armonizacion_orofacial, 0),
            @especialidades_notas,
            @creado_por_usuario_id,
            GETDATE(),
            1       -- activo
        );

        SET @exploracion_id = SCOPE_IDENTITY();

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
            SET @exploracion_id = NULL;
            SELECT @mensaje_marcas AS Mensaje, @codigo_marcas AS Codigo;
            RETURN;
        END

        COMMIT TRANSACTION;

        SELECT 
            'Exploración clínica creada correctamente.' AS Mensaje, 
            201 AS Codigo, 
            @exploracion_id AS ExploracionId;

    END TRY
    BEGIN CATCH
        ROLLBACK TRANSACTION;
        SELECT 'Error: ' + ERROR_MESSAGE() AS Mensaje, 500 AS Codigo;
    END CATCH
END;
