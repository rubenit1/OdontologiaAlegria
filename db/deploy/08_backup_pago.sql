-- =====================================================================
-- DEPLOY P20 (quién anuló cada pago): BACKUP antes de flyway migrate (V11)
-- Regla: backup antes de ALTER. Crea pago_bak_<fecha>. No modifica pago.
-- Si ya existe (se corrió dos veces el mismo día), falla sin tocar nada.
--
--   sqlcmd -S tcp:srv-bd1.database.windows.net,1433 -d DBOdontologia -U administrador -C \
--          -i db/deploy/08_backup_pago.sql -b
-- =====================================================================
SET NOCOUNT ON;
SET XACT_ABORT ON;

DECLARE @tabla SYSNAME = N'pago_bak_' + CONVERT(CHAR(8), GETUTCDATE(), 112);
DECLARE @sql NVARCHAR(MAX) = N'
SELECT id, paciente_id, plan_id, metodo_pago_id, estado_pago_id, monto, fecha_pago,
       referencia_externa, registrado_por_usuario_id, SedeId
INTO dbo.' + QUOTENAME(@tabla) + N'
FROM dbo.pago;';

BEGIN TRANSACTION;
EXEC sp_executesql @sql;
COMMIT TRANSACTION;

SET @sql = N'SELECT ''' + @tabla + N''' AS tabla, COUNT(*) AS filas, SUM(monto) AS suma_montos FROM dbo.' + QUOTENAME(@tabla) + N';';
EXEC sp_executesql @sql;

-- ROLLBACK;
