-- =====================================================================
-- DEPLOY P19 (exploración: mordida, estudios, especialidades):
-- BACKUP antes de flyway migrate (V10).
-- Regla: backup antes de ALTER. V10 agrega columnas a exploracion_clinica y
-- a tipo_mordida. Crea exploracion_clinica_bak_<fecha> y
-- tipo_mordida_bak_<fecha>. No modifica las tablas originales.
-- Si ya existen (se corrió dos veces el mismo día), falla sin tocar nada.
--
--   sqlcmd -S tcp:srv-bd1.database.windows.net,1433 -d DBOdontologia -U administrador -C \
--          -i db/deploy/09_backup_exploracion_mordida.sql -b
-- =====================================================================
SET NOCOUNT ON;
SET XACT_ABORT ON;

DECLARE @sufijo CHAR(8) = CONVERT(CHAR(8), GETUTCDATE(), 112);
DECLARE @tablaExp SYSNAME = N'exploracion_clinica_bak_' + @sufijo;
DECLARE @tablaMor SYSNAME = N'tipo_mordida_bak_' + @sufijo;

DECLARE @sql NVARCHAR(MAX) = N'
SELECT id, cita_id, paciente_id, fecha,
       palpacion_temporales_maseteros, palpacion_atm, palpacion_cervicales,
       DolorCabeza, DolorCabezaObs, DolorOidos, DolorOidosObs, DolorCuello, DolorCuelloObs, NotasExtraoral,
       guia_canina_derecha, guia_canina_izquierda, guia_anterior, tipo_mordida_id,
       tejidos_blandos_hallazgo, tejidos_blandos_obs, encias_hallazgo, encias_obs,
       lengua_hallazgo, lengua_obs, paladar_hallazgo, paladar_obs, piso_boca_hallazgo, piso_boca_obs,
       requiere_escaneo, requiere_rehabilitacion, requiere_ortodoncia, requiere_ateneo,
       RequiereRadiografiasComplementarias, RequiereOdontologiaGeneral,
       estudios_complementarios, NotasPlan,
       estado, creado_por_usuario_id, fecha_creacion, modificado_por_usuario_id, fecha_modificacion
INTO dbo.' + QUOTENAME(@tablaExp) + N'
FROM dbo.exploracion_clinica;

SELECT id, nombre, estado
INTO dbo.' + QUOTENAME(@tablaMor) + N'
FROM dbo.tipo_mordida;';

BEGIN TRANSACTION;
EXEC sp_executesql @sql;
COMMIT TRANSACTION;

SET @sql = N'SELECT ''' + @tablaExp + N''' AS tabla, COUNT(*) AS filas FROM dbo.' + QUOTENAME(@tablaExp) + N'
UNION ALL SELECT ''' + @tablaMor + N''', COUNT(*) FROM dbo.' + QUOTENAME(@tablaMor) + N';';
EXEC sp_executesql @sql;

-- ROLLBACK;
