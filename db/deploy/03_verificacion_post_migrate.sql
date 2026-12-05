-- =====================================================================
-- DEPLOY Honorarios: VERIFICACIÓN después de flyway migrate (SOLO LECTURA)
-- Todo debe salir 'OK'. Ejecuta el reporte de honorarios de hoy (no escribe).
-- =====================================================================
SET NOCOUNT ON;

SELECT 'flyway en v6' AS chequeo,
       CASE WHEN EXISTS (SELECT 1 FROM dbo.flyway_schema_history WHERE version = '6' AND success = 1) THEN 'OK' ELSE 'FALLA' END AS resultado
UNION ALL SELECT 'ninguna migración fallida',
       CASE WHEN NOT EXISTS (SELECT 1 FROM dbo.flyway_schema_history WHERE success = 0) THEN 'OK' ELSE 'FALLA' END
UNION ALL SELECT 'tabla AjusteComision con Laboratorio y Envío',
       CASE WHEN (SELECT COUNT(*) FROM dbo.AjusteComision WHERE Estado = 1) >= 2 THEN 'OK' ELSE 'FALLA' END
UNION ALL SELECT 'columnas de comisión en plan_detalle',
       CASE WHEN COL_LENGTH('dbo.plan_detalle','ModeloComision') IS NOT NULL THEN 'OK' ELSE 'FALLA' END
UNION ALL SELECT 'columnas de salidas en cierre_caja',
       CASE WHEN COL_LENGTH('dbo.cierre_caja','PagadoDoctores') IS NOT NULL THEN 'OK' ELSE 'FALLA' END
UNION ALL SELECT 'un método de pago es efectivo',
       CASE WHEN EXISTS (SELECT 1 FROM dbo.metodo_pago WHERE EsEfectivo = 1) THEN 'OK' ELSE 'FALLA' END
UNION ALL SELECT 'algún método de pago lleva factura (POS)',
       CASE WHEN EXISTS (SELECT 1 FROM dbo.metodo_pago WHERE RequiereFactura = 1) THEN 'OK' ELSE 'REVISAR' END
UNION ALL SELECT 'permiso de menú Comisiones',
       CASE WHEN EXISTS (SELECT 1 FROM dbo.Permisos WHERE Url = '/inicio/comisiones') THEN 'OK' ELSE 'FALLA' END
UNION ALL SELECT 'sp_crud_odontologo devuelve usuario_id',
       CASE WHEN OBJECT_DEFINITION(OBJECT_ID('dbo.sp_crud_odontologo')) LIKE '%o.usuario_id,%' THEN 'OK' ELSE 'FALLA' END
UNION ALL SELECT 'tabla CierreCajaHistorial (V9)',
       CASE WHEN COL_LENGTH('dbo.CierreCajaHistorial','ReemplazadoPorId') IS NOT NULL THEN 'OK' ELSE 'FALLA' END
-- P20 (V11): notas personales y quién anuló cada pago
UNION ALL SELECT 'tabla PacienteNotaPersonal (V11)',
       CASE WHEN OBJECT_ID('dbo.PacienteNotaPersonal','U') IS NOT NULL THEN 'OK' ELSE 'FALLA' END
UNION ALL SELECT 'columnas de anulación en pago (V11)',
       CASE WHEN COL_LENGTH('dbo.pago','AnuladoPorUsuarioId') IS NOT NULL AND COL_LENGTH('dbo.pago','FechaAnulacion') IS NOT NULL THEN 'OK' ELSE 'FALLA' END
UNION ALL SELECT 'sp_crud_paciente_nota_personal existe',
       CASE WHEN OBJECT_ID('dbo.sp_crud_paciente_nota_personal','P') IS NOT NULL THEN 'OK' ELSE 'FALLA' END
UNION ALL SELECT 'sp_fusionar_paciente mueve las notas personales',
       CASE WHEN OBJECT_DEFINITION(OBJECT_ID('dbo.sp_fusionar_paciente')) LIKE '%PacienteNotaPersonal%' THEN 'OK' ELSE 'FALLA' END;

-- Marcas de métodos de pago: revisar a mano que sean correctas
SELECT id, nombre, RequiereFactura, EsEfectivo FROM dbo.metodo_pago ORDER BY id;

-- El reporte de hoy corre (3 result sets) — Guatemala = UTC-6
DECLARE @hoy DATE = CAST(DATEADD(HOUR, -6, SYSUTCDATETIME()) AS DATE);
DECLARE @sede INT = (SELECT TOP 1 id FROM dbo.sede WHERE estado = 1 ORDER BY id);
EXEC dbo.sp_honorarios_reporte @sede_id = @sede, @fecha = @hoy;

-- =====================================================================
-- V10 (P19): exploración — mordida no excluyente, estudios y especialidades
-- SOLO LECTURA. Todo debe salir 'OK'.
-- =====================================================================
SELECT 'flyway en v10' AS chequeo,
       CASE WHEN EXISTS (SELECT 1 FROM dbo.flyway_schema_history WHERE version = '10' AND success = 1) THEN 'OK' ELSE 'FALLA' END AS resultado
UNION ALL SELECT 'tablas ExploracionMordida, ExploracionEstudio y EstudioComplementario',
       CASE WHEN OBJECT_ID('dbo.ExploracionMordida') IS NOT NULL AND OBJECT_ID('dbo.ExploracionEstudio') IS NOT NULL
             AND OBJECT_ID('dbo.EstudioComplementario') IS NOT NULL THEN 'OK' ELSE 'FALLA' END
UNION ALL SELECT 'columnas nuevas en exploracion_clinica',
       CASE WHEN COL_LENGTH('dbo.exploracion_clinica','MordidaNotas') IS NOT NULL
             AND COL_LENGTH('dbo.exploracion_clinica','RequiereRmr') IS NOT NULL
             AND COL_LENGTH('dbo.exploracion_clinica','RequiereCirugiaMaxilofacial') IS NOT NULL
             AND COL_LENGTH('dbo.exploracion_clinica','RequiereArmonizacionOrofacial') IS NOT NULL
             AND COL_LENGTH('dbo.exploracion_clinica','EspecialidadesNotas') IS NOT NULL THEN 'OK' ELSE 'FALLA' END
UNION ALL SELECT '13 estudios complementarios activos',
       CASE WHEN (SELECT COUNT(*) FROM dbo.EstudioComplementario WHERE Estado = 1) = 13 THEN 'OK' ELSE 'FALLA' END
UNION ALL SELECT 'tipo de mordida "Mordida mixta"',
       CASE WHEN EXISTS (SELECT 1 FROM dbo.tipo_mordida WHERE nombre IN ('Mordida mixta','Mixta')) THEN 'OK' ELSE 'FALLA' END
UNION ALL SELECT 'tipos de mordida con Orden 1 a 9',
       CASE WHEN (SELECT COUNT(DISTINCT Orden) FROM dbo.tipo_mordida WHERE Orden BETWEEN 1 AND 9) = 9 THEN 'OK' ELSE 'FALLA' END
UNION ALL SELECT 'cada tipo_mordida_id tiene su marca activa',
       CASE WHEN NOT EXISTS (SELECT 1 FROM dbo.exploracion_clinica ec
                             WHERE ec.tipo_mordida_id IS NOT NULL
                               AND NOT EXISTS (SELECT 1 FROM dbo.ExploracionMordida m
                                               WHERE m.ExploracionId = ec.id AND m.TipoMordidaId = ec.tipo_mordida_id AND m.Estado = 1))
            THEN 'OK' ELSE 'FALLA' END
UNION ALL SELECT 'escaneo y ateneo viejos tienen su marca',
       CASE WHEN NOT EXISTS (SELECT 1 FROM dbo.exploracion_clinica ec
                             WHERE (ec.requiere_escaneo = 1 AND NOT EXISTS (SELECT 1 FROM dbo.ExploracionEstudio x JOIN dbo.EstudioComplementario c ON c.Id = x.EstudioComplementarioId WHERE x.ExploracionId = ec.id AND c.Nombre = 'Escaneo'))
                                OR (ec.requiere_ateneo = 1 AND NOT EXISTS (SELECT 1 FROM dbo.ExploracionEstudio x JOIN dbo.EstudioComplementario c ON c.Id = x.EstudioComplementarioId WHERE x.ExploracionId = ec.id AND c.Nombre = 'Ateneo')))
            THEN 'OK' ELSE 'FALLA' END
UNION ALL SELECT 'sp_guardar_marcas_exploracion existe',
       CASE WHEN OBJECT_ID('dbo.sp_guardar_marcas_exploracion') IS NOT NULL THEN 'OK' ELSE 'FALLA' END;

-- Revisar a mano: catálogo de mordida en orden
SELECT id, nombre, estado, Orden FROM dbo.tipo_mordida ORDER BY ISNULL(Orden, 999), id;
