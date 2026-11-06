-- =====================================================================
-- ROLLBACK: restaurar stored procedures desde el backup del deploy
-- Usar solo si después del migrate un SP de Azure quedó con una versión vieja
-- (los que aparezcan en la sección 4 del chequeo previo).
-- @solo = nombre de un SP, o NULL para restaurar TODOS los que cambiaron.
-- Las tablas/columnas nuevas (V4-V6) NO se tocan: son aditivas y el código viejo
-- funciona con ellas; para volver atrás la app basta revertir el push.
-- =====================================================================
SET NOCOUNT ON;
DECLARE @solo SYSNAME = NULL;   -- ej. 'sp_crud_cita'

DECLARE @nombre SYSNAME, @def NVARCHAR(MAX);
DECLARE c CURSOR LOCAL FAST_FORWARD FOR
    SELECT b.Nombre, b.Definicion
    FROM dbo.sp_definiciones_bak_20261105 b
    WHERE (@solo IS NULL OR b.Nombre = @solo)
      AND ISNULL(OBJECT_DEFINITION(OBJECT_ID('dbo.' + b.Nombre)), N'') <> b.Definicion;
OPEN c;
FETCH NEXT FROM c INTO @nombre, @def;
WHILE @@FETCH_STATUS = 0
BEGIN
    -- CREATE PROCEDURE → CREATE OR ALTER PROCEDURE (solo la primera aparición)
    DECLARE @i INT = PATINDEX('%CREATE%PROC%', @def);
    DECLARE @j INT = CHARINDEX('PROC', @def, @i);
    SET @def = STUFF(@def, @i, @j - @i, 'CREATE OR ALTER ');
    EXEC sp_executesql @def;
    PRINT 'Restaurado: ' + @nombre;
    FETCH NEXT FROM c INTO @nombre, @def;
END
CLOSE c; DEALLOCATE c;
