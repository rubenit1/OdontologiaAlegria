-- =====================================================================
-- V3 — Los hallazgos de tejidos blandos pasan de VARCHAR(100) a BIT
--
-- Las cinco columnas *_hallazgo se declararon como VARCHAR(100) aunque
-- representan un sí/no. El frontend las convierte con !!(valor), y en
-- JavaScript !!'0' y !!'Ninguno' son AMBOS true: un hallazgo marcado como
-- "no" reaparecía como "sí" al recargar la ficha.
--
-- Valores encontrados en producción: '1', '0', 'Ninguno' y NULL.
-- Todo lo que no sea afirmativo se normaliza a 0.
-- =====================================================================

BEGIN TRANSACTION;

-- ---------------------------------------------------------------------
-- 1. Respaldo antes de tocar la tabla
-- ---------------------------------------------------------------------
IF OBJECT_ID('dbo.exploracion_clinica_backup_v3', 'U') IS NOT NULL
    DROP TABLE dbo.exploracion_clinica_backup_v3;

SELECT * INTO dbo.exploracion_clinica_backup_v3 FROM dbo.exploracion_clinica;

-- ---------------------------------------------------------------------
-- 2. Normalizar el contenido a '1' / '0' antes de cambiar el tipo
--    NULL cae en el ELSE y queda en '0' (sin hallazgo).
-- ---------------------------------------------------------------------
UPDATE dbo.exploracion_clinica
SET tejidos_blandos_hallazgo = CASE WHEN LOWER(LTRIM(RTRIM(tejidos_blandos_hallazgo))) IN ('1','true','si','sí','s','y') THEN '1' ELSE '0' END,
    encias_hallazgo          = CASE WHEN LOWER(LTRIM(RTRIM(encias_hallazgo)))          IN ('1','true','si','sí','s','y') THEN '1' ELSE '0' END,
    lengua_hallazgo          = CASE WHEN LOWER(LTRIM(RTRIM(lengua_hallazgo)))          IN ('1','true','si','sí','s','y') THEN '1' ELSE '0' END,
    paladar_hallazgo         = CASE WHEN LOWER(LTRIM(RTRIM(paladar_hallazgo)))         IN ('1','true','si','sí','s','y') THEN '1' ELSE '0' END,
    piso_boca_hallazgo       = CASE WHEN LOWER(LTRIM(RTRIM(piso_boca_hallazgo)))       IN ('1','true','si','sí','s','y') THEN '1' ELSE '0' END;

-- ---------------------------------------------------------------------
-- 3. Cambiar el tipo a BIT
-- ---------------------------------------------------------------------
ALTER TABLE dbo.exploracion_clinica ALTER COLUMN tejidos_blandos_hallazgo BIT NOT NULL;
ALTER TABLE dbo.exploracion_clinica ALTER COLUMN encias_hallazgo          BIT NOT NULL;
ALTER TABLE dbo.exploracion_clinica ALTER COLUMN lengua_hallazgo          BIT NOT NULL;
ALTER TABLE dbo.exploracion_clinica ALTER COLUMN paladar_hallazgo         BIT NOT NULL;
ALTER TABLE dbo.exploracion_clinica ALTER COLUMN piso_boca_hallazgo       BIT NOT NULL;

-- ---------------------------------------------------------------------
-- 4. Default 0, igual que las columnas de dolor que agregó V2
-- ---------------------------------------------------------------------
ALTER TABLE dbo.exploracion_clinica ADD
    CONSTRAINT DF_exploracion_clinica_TejidosBlandosHallazgo DEFAULT (0) FOR tejidos_blandos_hallazgo,
    CONSTRAINT DF_exploracion_clinica_EnciasHallazgo         DEFAULT (0) FOR encias_hallazgo,
    CONSTRAINT DF_exploracion_clinica_LenguaHallazgo         DEFAULT (0) FOR lengua_hallazgo,
    CONSTRAINT DF_exploracion_clinica_PaladarHallazgo        DEFAULT (0) FOR paladar_hallazgo,
    CONSTRAINT DF_exploracion_clinica_PisoBocaHallazgo       DEFAULT (0) FOR piso_boca_hallazgo;

COMMIT TRANSACTION;

-- Verificación (la copia queda en exploracion_clinica_backup_v3):
--   SELECT id, tejidos_blandos_hallazgo, encias_hallazgo, lengua_hallazgo,
--          paladar_hallazgo, piso_boca_hallazgo
--   FROM dbo.exploracion_clinica ORDER BY id;

-- ROLLBACK;
