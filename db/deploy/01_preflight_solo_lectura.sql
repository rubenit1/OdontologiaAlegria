-- =====================================================================
-- DEPLOY Honorarios / Comisiones / Cierre de Caja: CHEQUEO PREVIO (SOLO LECTURA)
-- No modifica nada. Correr contra Azure ANTES de cualquier flyway:
--
--   sqlcmd -S tcp:srv-bd1.database.windows.net,1433 -d DBOdontologia -U administrador -C \
--          -i db/deploy/01_preflight_solo_lectura.sql -o preflight_resultado.txt -W -s"|"
--
-- Mandar preflight_resultado.txt para decidir el camino (ver DEPLOY en ~/dev/Odontologia).
-- =====================================================================
SET NOCOUNT ON;

PRINT '== 1. ¿Flyway ya está inicializado en Azure? (tabla de historial)';
SELECT CASE WHEN OBJECT_ID('dbo.flyway_schema_history') IS NULL THEN 'NO: hay que hacer baseline' ELSE 'SI' END AS flyway_inicializado;
IF OBJECT_ID('dbo.flyway_schema_history') IS NOT NULL
    EXEC('SELECT installed_rank, version, description, type, success, installed_on FROM dbo.flyway_schema_history ORDER BY installed_rank');

PRINT '== 2. ¿V2 / V3 ya se aplicaron a mano? (define la versión de baseline)';
SELECT
  CASE WHEN COL_LENGTH('dbo.exploracion_clinica','DolorCabeza') IS NULL THEN 'NO' ELSE 'SI' END AS v2_extraoral_aplicada,
  (SELECT DATA_TYPE FROM INFORMATION_SCHEMA.COLUMNS
    WHERE TABLE_NAME='exploracion_clinica' AND COLUMN_NAME='encias_hallazgo') AS v3_tipo_encias_hallazgo;   -- 'bit' = V3 aplicada

PRINT '== 3. Objetos de V4/V5/V6 (deben NO existir todavía)';
SELECT
  CASE WHEN OBJECT_ID('dbo.AjusteComision') IS NULL THEN 'NO' ELSE 'SI' END              AS v4_tabla_AjusteComision,
  CASE WHEN COL_LENGTH('dbo.plan_detalle','TipoComision') IS NULL THEN 'NO' ELSE 'SI' END AS v4_col_plan_detalle,
  CASE WHEN COL_LENGTH('dbo.cierre_caja','EfectivoRecibido') IS NULL THEN 'NO' ELSE 'SI' END AS v5_col_cierre_caja,
  CASE WHEN COL_LENGTH('dbo.metodo_pago','RequiereFactura') IS NULL THEN 'NO' ELSE 'SI' END AS v6_col_metodo_pago;

PRINT '== 4. SPs modificados en Azure DESPUÉS del baseline (28/07/2026): migrate los PISARÍA';
SELECT name, create_date, modify_date FROM sys.procedures
WHERE modify_date >= '2026-07-28' ORDER BY modify_date DESC;

PRINT '== 5. SPs que están en Azure y NO en el repo, y viceversa';
DECLARE @repo TABLE (name SYSNAME PRIMARY KEY);
INSERT INTO @repo (name) VALUES
    ('sp_actualizar_exploracion_clinica'),
    ('sp_auth_login'),
    ('sp_buscar_paciente_referido'),
    ('sp_cita_datos_correo'),
    ('sp_cita_whatsapp_dto'),
    ('sp_comision_tratamiento'),
    ('sp_crear_exploracion_clinica'),
    ('sp_crud_acompanante'),
    ('sp_crud_acompanante_material'),
    ('sp_crud_agenda_bloqueo'),
    ('sp_crud_ajuste_comision'),
    ('sp_crud_antecedente_medico'),
    ('sp_crud_aseguradora'),
    ('sp_crud_calidad'),
    ('sp_crud_canal_confirmacion'),
    ('sp_crud_categoria_tratamiento'),
    ('sp_crud_cita'),
    ('sp_crud_cita_confirmacion'),
    ('sp_crud_consultorio'),
    ('sp_crud_contacto_emergencia'),
    ('sp_crud_especialidad'),
    ('sp_crud_estado_cita'),
    ('sp_crud_estado_civil'),
    ('sp_crud_estado_pago'),
    ('sp_crud_genero'),
    ('sp_crud_historia_odontologica'),
    ('sp_crud_historial_clinico'),
    ('sp_crud_liquidacion'),
    ('sp_crud_lista_precio'),
    ('sp_crud_material'),
    ('sp_crud_material_espera'),
    ('sp_crud_medicamento_catalogo'),
    ('sp_crud_metodo_pago'),
    ('sp_crud_motivo_cita'),
    ('sp_crud_odontologo'),
    ('sp_crud_odontologo_especialidad'),
    ('sp_crud_odontologo_liquidacion'),
    ('sp_crud_odontologo_sede'),
    ('sp_crud_origen_paciente'),
    ('sp_crud_paciente'),
    ('sp_crud_paciente_alergia_medicamento'),
    ('sp_crud_paciente_completo'),
    ('sp_crud_paciente_medicamento_actual'),
    ('sp_crud_paciente_padecimiento'),
    ('sp_crud_paciente_preferencia'),
    ('sp_crud_paciente_seguro'),
    ('sp_crud_padecimiento_catalogo'),
    ('sp_crud_pieza_dental'),
    ('sp_crud_plan_detalle'),
    ('sp_crud_plan_detalle_ajuste'),
    ('sp_crud_plan_tratamiento'),
    ('sp_crud_preferencia_catalogo'),
    ('sp_crud_procedimiento'),
    ('sp_crud_radiografia'),
    ('sp_crud_resultado_confirmacion'),
    ('sp_crud_rol'),
    ('sp_crud_sede'),
    ('sp_crud_tipo_sangre'),
    ('sp_crud_tratamiento'),
    ('sp_crud_tratamiento_catalogo'),
    ('sp_crud_usuario'),
    ('sp_desactivar_exploracion_clinica'),
    ('sp_fusionar_paciente'),
    ('sp_generar_reporte_diagnostico'),
    ('sp_get_cita_details_for_email'),
    ('sp_guardar_pieza_odontograma'),
    ('sp_honorarios_reporte'),
    ('sp_inicializar_exploracion_desde_cita'),
    ('sp_liquidacion_aplicar_pago'),
    ('sp_liquidacion_detalle'),
    ('sp_liquidacion_pendientes_paciente'),
    ('sp_liquidacion_precarga'),
    ('sp_liquidacion_recalcular'),
    ('sp_listar_exploraciones_por_paciente'),
    ('sp_listar_permisos'),
    ('sp_marketing_audiencia'),
    ('sp_obtener_exploracion_completa'),
    ('sp_obtener_exploracion_por_cita'),
    ('sp_obtener_exploracion_por_id'),
    ('sp_recalcular_plan'),
    ('sp_reporte_cancelaciones_odontologo'),
    ('sp_reporte_citas_por_mes'),
    ('sp_reporte_motivos_frecuentes'),
    ('sp_reporte_pacientes_nuevos'),
    ('sp_roles_permisos_sync');
SELECT 'solo en Azure' AS donde, p.name FROM sys.procedures p WHERE p.name NOT IN (SELECT name FROM @repo)
UNION ALL
SELECT 'solo en repo (se creará)', r.name FROM @repo r WHERE r.name NOT IN (SELECT name FROM sys.procedures)
ORDER BY 1, 2;

PRINT '== 6. Métodos de pago: cómo quedarían las marcas de V6 (revisar a mano)';
SELECT id, nombre,
  CASE WHEN nombre LIKE '%efectivo%' THEN 1 ELSE 0 END AS EsEfectivo_v6,
  CASE WHEN nombre LIKE 'pos %' OR nombre = 'pos' OR nombre LIKE '% pos' OR nombre LIKE '% pos %'
         OR nombre LIKE '%tarjeta%' OR nombre LIKE '%visa%' THEN 1 ELSE 0 END AS RequiereFactura_v6
FROM dbo.metodo_pago ORDER BY id;

PRINT '== 7. Configuración de comisiones existente';
SELECT o.id, o.nombre + ' ' + o.apellido AS doctor, o.estado,
       c.Modelo, c.PorcentajeDoctor, c.ReferenteOdontologoId, c.PorcentajeReferente
FROM dbo.odontologo o
LEFT JOIN dbo.OdontologoLiquidacion c ON c.OdontologoId = o.id AND c.Estado = 1
WHERE o.estado = 1 ORDER BY o.nombre;
SELECT COUNT(*) AS tratamientos_activos,
       SUM(CASE WHEN BaseHonorario IS NULL AND ISNULL(TipoComision,'PORCENTAJE') <> 'MONTO_FIJO' THEN 1 ELSE 0 END) AS sin_base_ni_monto_fijo
FROM dbo.tratamiento_catalogo WHERE activo = 1;

PRINT '== 8. Datos que cambian de comportamiento';
SELECT COUNT(*) AS pagos_sin_sede_ultimos_30_dias FROM dbo.pago
WHERE SedeId IS NULL AND fecha_pago >= DATEADD(DAY,-30,GETDATE());
SELECT COUNT(*) AS lineas_con_pagos_previos_sin_aplicacion
FROM dbo.plan_detalle pd
WHERE pd.activo = 1
  AND EXISTS (SELECT 1 FROM dbo.pago pg WHERE pg.plan_id = pd.plan_tratamiento_id AND pg.estado_pago_id = 1)
  AND NOT EXISTS (SELECT 1 FROM dbo.pago_aplicacion pa WHERE pa.plan_detalle_id = pd.id);
SELECT COUNT(*) AS cierres_de_caja_existentes, MAX(fecha) AS ultimo_cierre FROM dbo.cierre_caja;

PRINT '== 9. Permisos de menú y roles (la API ahora exige Honorarios / Comisiones / Presupuesto)';
SELECT p.Id, p.PermisoNombre, p.Url,
       STUFF((SELECT ', ' + r.nombre FROM dbo.Roles_Permisos rp JOIN dbo.rol r ON r.id = rp.RolID
              WHERE rp.PermisosID = p.Id FOR XML PATH('')),1,2,'') AS roles
FROM dbo.Permisos p
WHERE p.Url IN ('/inicio/honorarios','/inicio/comisiones','/inicio/presupuesto','/inicio/cierre-caja');

PRINT '== 10. Tamaño (índice nuevo de V4 sobre pago_aplicacion)';
SELECT (SELECT COUNT(*) FROM dbo.pago_aplicacion) AS filas_pago_aplicacion,
       (SELECT COUNT(*) FROM dbo.plan_detalle)    AS filas_plan_detalle,
       (SELECT COUNT(*) FROM dbo.pago)            AS filas_pago;
