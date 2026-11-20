-- =====================================================================
-- DEPLOY P11a (recetas: quién emitió y anuló): BACKUP antes de flyway migrate
-- Regla: backup antes de ALTER. Crea receta_bak_<fecha>. No modifica receta.
-- Si ya existe (se corrió dos veces el mismo día), falla sin tocar nada.
--
--   sqlcmd -S tcp:srv-bd1.database.windows.net,1433 -d DBOdontologia -U administrador -C \
--          -i db/deploy/07_backup_receta.sql -b
-- =====================================================================
SET NOCOUNT ON;
SET XACT_ABORT ON;

DECLARE @tabla SYSNAME = N'receta_bak_' + CONVERT(CHAR(8), GETUTCDATE(), 112);
DECLARE @sql NVARCHAR(MAX) = N'
SELECT id, paciente_id, odontologo_id, cita_id, fecha, diagnostico, indicaciones_generales,
       estado, created_at, codigo_verificacion, hash_contenido
INTO dbo.' + QUOTENAME(@tabla) + N'
FROM dbo.receta;';

BEGIN TRANSACTION;
EXEC sp_executesql @sql;
COMMIT TRANSACTION;

SET @sql = N'SELECT ''' + @tabla + N''' AS tabla, COUNT(*) AS filas FROM dbo.' + QUOTENAME(@tabla) + N';';
EXEC sp_executesql @sql;

-- ROLLBACK;
