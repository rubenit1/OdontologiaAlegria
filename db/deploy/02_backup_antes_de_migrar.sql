-- =====================================================================
-- DEPLOY Honorarios: BACKUP antes de flyway migrate (regla: backup antes de ALTER)
-- Crea copias con sufijo _bak_20261105. No modifica las tablas originales.
-- Si ya existen (se corrió dos veces), falla sin tocar nada.
--
--   sqlcmd -S tcp:srv-bd1.database.windows.net,1433 -d DBOdontologia -U administrador -C \
--          -i db/deploy/02_backup_antes_de_migrar.sql -b
-- =====================================================================
SET NOCOUNT ON;
SET XACT_ABORT ON;
BEGIN TRANSACTION;

-- Tablas que V4 / V5 / V6 alteran o en las que insertan
SELECT * INTO dbo.plan_detalle_bak_20261105    FROM dbo.plan_detalle;      -- V4: columnas de comisión
SELECT * INTO dbo.cierre_caja_bak_20261105     FROM dbo.cierre_caja;       -- V5: salidas
SELECT * INTO dbo.metodo_pago_bak_20261105     FROM dbo.metodo_pago;       -- V6: marcas
SELECT * INTO dbo.Permisos_bak_20261105        FROM dbo.Permisos;          -- V4: permiso Comisiones
SELECT * INTO dbo.Roles_Permisos_bak_20261105  FROM dbo.Roles_Permisos;    -- se asignan permisos después
SELECT * INTO dbo.exploracion_clinica_bak_20261105 FROM dbo.exploracion_clinica;  -- V2/V3 si no estaban aplicadas

-- Código de TODOS los stored procedures: el primer migrate reaplica los R__ del repo
SELECT p.name AS Nombre, m.definition AS Definicion, p.modify_date AS ModificadoEl
INTO dbo.sp_definiciones_bak_20261105
FROM sys.procedures p
INNER JOIN sys.sql_modules m ON m.object_id = p.object_id;

COMMIT TRANSACTION;

SELECT 'plan_detalle' AS tabla, COUNT(*) AS filas FROM dbo.plan_detalle_bak_20261105
UNION ALL SELECT 'cierre_caja', COUNT(*) FROM dbo.cierre_caja_bak_20261105
UNION ALL SELECT 'metodo_pago', COUNT(*) FROM dbo.metodo_pago_bak_20261105
UNION ALL SELECT 'Permisos', COUNT(*) FROM dbo.Permisos_bak_20261105
UNION ALL SELECT 'Roles_Permisos', COUNT(*) FROM dbo.Roles_Permisos_bak_20261105
UNION ALL SELECT 'exploracion_clinica', COUNT(*) FROM dbo.exploracion_clinica_bak_20261105
UNION ALL SELECT 'stored procedures', COUNT(*) FROM dbo.sp_definiciones_bak_20261105;

-- ROLLBACK;
