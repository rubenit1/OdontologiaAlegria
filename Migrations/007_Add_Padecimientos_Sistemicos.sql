-- =============================================
-- Migración: Agregar Columnas de Padecimientos Sistémicos
-- Descripción: Agrega todas las columnas faltantes para padecimientos
-- =============================================

USE [BD_Odontologia]
GO

PRINT '=== AGREGANDO COLUMNAS DE PADECIMIENTOS SISTÉMICOS ===';
GO

-- diabetes_obs (si no existe diabetesObs)
IF NOT EXISTS (SELECT 1 FROM sys.columns WHERE object_id = OBJECT_ID('dbo.antecedente_medico') AND name = 'diabetes_obs')
AND NOT EXISTS (SELECT 1 FROM sys.columns WHERE object_id = OBJECT_ID('dbo.antecedente_medico') AND name = 'diabetesObs')
BEGIN
    ALTER TABLE dbo.antecedente_medico
    ADD diabetes_obs VARCHAR(500) NULL;
    PRINT '✓ Columna diabetes_obs agregada';
END
ELSE IF EXISTS (SELECT 1 FROM sys.columns WHERE object_id = OBJECT_ID('dbo.antecedente_medico') AND name = 'diabetesObs')
BEGIN
    EXEC sp_rename 'dbo.antecedente_medico.diabetesObs', 'diabetes_obs', 'COLUMN';
    PRINT '✓ Renombrado diabetesObs → diabetes_obs';
END
ELSE
BEGIN
    PRINT 'ℹ Columna diabetes_obs ya existe';
END

-- cardiopatias
IF NOT EXISTS (SELECT 1 FROM sys.columns WHERE object_id = OBJECT_ID('dbo.antecedente_medico') AND name = 'cardiopatias')
AND NOT EXISTS (SELECT 1 FROM sys.columns WHERE object_id = OBJECT_ID('dbo.antecedente_medico') AND name = 'cardiopatías')
BEGIN
    ALTER TABLE dbo.antecedente_medico
    ADD cardiopatias VARCHAR(300) NULL;
    PRINT '✓ Columna cardiopatias agregada';
END
ELSE IF EXISTS (SELECT 1 FROM sys.columns WHERE object_id = OBJECT_ID('dbo.antecedente_medico') AND name = 'cardiopatías')
BEGIN
    EXEC sp_rename 'dbo.antecedente_medico.cardiopatías', 'cardiopatias', 'COLUMN';
    PRINT '✓ Renombrado cardiopatías → cardiopatias';
END
ELSE
BEGIN
    PRINT 'ℹ Columna cardiopatias ya existe';
END

-- problemas_hepaticos_renales
IF NOT EXISTS (SELECT 1 FROM sys.columns WHERE object_id = OBJECT_ID('dbo.antecedente_medico') AND name = 'problemas_hepaticos_renales')
AND NOT EXISTS (SELECT 1 FROM sys.columns WHERE object_id = OBJECT_ID('dbo.antecedente_medico') AND name = 'Problemas_hepaticos_renales')
BEGIN
    ALTER TABLE dbo.antecedente_medico
    ADD problemas_hepaticos_renales VARCHAR(300) NULL;
    PRINT '✓ Columna problemas_hepaticos_renales agregada';
END
ELSE IF EXISTS (SELECT 1 FROM sys.columns WHERE object_id = OBJECT_ID('dbo.antecedente_medico') AND name = 'Problemas_hepaticos_renales')
BEGIN
    EXEC sp_rename 'dbo.antecedente_medico.Problemas_hepaticos_renales', 'problemas_hepaticos_renales', 'COLUMN';
    PRINT '✓ Renombrado Problemas_hepaticos_renales → problemas_hepaticos_renales';
END
ELSE
BEGIN
    PRINT 'ℹ Columna problemas_hepaticos_renales ya existe';
END

-- alteraciones_sanguineas
IF NOT EXISTS (SELECT 1 FROM sys.columns WHERE object_id = OBJECT_ID('dbo.antecedente_medico') AND name = 'alteraciones_sanguineas')
AND NOT EXISTS (SELECT 1 FROM sys.columns WHERE object_id = OBJECT_ID('dbo.antecedente_medico') AND name = 'Alteraciones_Sanguineas')
BEGIN
    ALTER TABLE dbo.antecedente_medico
    ADD alteraciones_sanguineas VARCHAR(300) NULL;
    PRINT '✓ Columna alteraciones_sanguineas agregada';
END
ELSE IF EXISTS (SELECT 1 FROM sys.columns WHERE object_id = OBJECT_ID('dbo.antecedente_medico') AND name = 'Alteraciones_Sanguineas')
BEGIN
    EXEC sp_rename 'dbo.antecedente_medico.Alteraciones_Sanguineas', 'alteraciones_sanguineas', 'COLUMN';
    PRINT '✓ Renombrado Alteraciones_Sanguineas → alteraciones_sanguineas';
END
ELSE
BEGIN
    PRINT 'ℹ Columna alteraciones_sanguineas ya existe';
END

-- alteraciones_hormonales
IF NOT EXISTS (SELECT 1 FROM sys.columns WHERE object_id = OBJECT_ID('dbo.antecedente_medico') AND name = 'alteraciones_hormonales')
AND NOT EXISTS (SELECT 1 FROM sys.columns WHERE object_id = OBJECT_ID('dbo.antecedente_medico') AND name = 'Alteraciones_Hormonales')
BEGIN
    ALTER TABLE dbo.antecedente_medico
    ADD alteraciones_hormonales VARCHAR(300) NULL;
    PRINT '✓ Columna alteraciones_hormonales agregada';
END
ELSE IF EXISTS (SELECT 1 FROM sys.columns WHERE object_id = OBJECT_ID('dbo.antecedente_medico') AND name = 'Alteraciones_Hormonales')
BEGIN
    EXEC sp_rename 'dbo.antecedente_medico.Alteraciones_Hormonales', 'alteraciones_hormonales', 'COLUMN';
    PRINT '✓ Renombrado Alteraciones_Hormonales → alteraciones_hormonales';
END
ELSE
BEGIN
    PRINT 'ℹ Columna alteraciones_hormonales ya existe';
END

-- osteoporosis
IF NOT EXISTS (SELECT 1 FROM sys.columns WHERE object_id = OBJECT_ID('dbo.antecedente_medico') AND name = 'osteoporosis')
AND NOT EXISTS (SELECT 1 FROM sys.columns WHERE object_id = OBJECT_ID('dbo.antecedente_medico') AND name = 'Osteoporosis')
BEGIN
    ALTER TABLE dbo.antecedente_medico
    ADD osteoporosis VARCHAR(300) NULL;
    PRINT '✓ Columna osteoporosis agregada';
END
ELSE IF EXISTS (SELECT 1 FROM sys.columns WHERE object_id = OBJECT_ID('dbo.antecedente_medico') AND name = 'Osteoporosis')
BEGIN
    EXEC sp_rename 'dbo.antecedente_medico.Osteoporosis', 'osteoporosis', 'COLUMN';
    PRINT '✓ Renombrado Osteoporosis → osteoporosis';
END
ELSE
BEGIN
    PRINT 'ℹ Columna osteoporosis ya existe';
END

-- artitis_reumatismo
IF NOT EXISTS (SELECT 1 FROM sys.columns WHERE object_id = OBJECT_ID('dbo.antecedente_medico') AND name = 'artitis_reumatismo')
AND NOT EXISTS (SELECT 1 FROM sys.columns WHERE object_id = OBJECT_ID('dbo.antecedente_medico') AND name = 'Artitis_Reumatismo')
BEGIN
    ALTER TABLE dbo.antecedente_medico
    ADD artitis_reumatismo VARCHAR(300) NULL;
    PRINT '✓ Columna artitis_reumatismo agregada';
END
ELSE IF EXISTS (SELECT 1 FROM sys.columns WHERE object_id = OBJECT_ID('dbo.antecedente_medico') AND name = 'Artitis_Reumatismo')
BEGIN
    EXEC sp_rename 'dbo.antecedente_medico.Artitis_Reumatismo', 'artitis_reumatismo', 'COLUMN';
    PRINT '✓ Renombrado Artitis_Reumatismo → artitis_reumatismo';
END
ELSE
BEGIN
    PRINT 'ℹ Columna artitis_reumatismo ya existe';
END

-- gastritis_reflujo_desc
IF NOT EXISTS (SELECT 1 FROM sys.columns WHERE object_id = OBJECT_ID('dbo.antecedente_medico') AND name = 'gastritis_reflujo_desc')
AND NOT EXISTS (SELECT 1 FROM sys.columns WHERE object_id = OBJECT_ID('dbo.antecedente_medico') AND name = 'Gastritis_reflujo_desc')
BEGIN
    ALTER TABLE dbo.antecedente_medico
    ADD gastritis_reflujo_desc VARCHAR(300) NULL;
    PRINT '✓ Columna gastritis_reflujo_desc agregada';
END
ELSE IF EXISTS (SELECT 1 FROM sys.columns WHERE object_id = OBJECT_ID('dbo.antecedente_medico') AND name = 'Gastritis_reflujo_desc')
BEGIN
    EXEC sp_rename 'dbo.antecedente_medico.Gastritis_reflujo_desc', 'gastritis_reflujo_desc', 'COLUMN';
    PRINT '✓ Renombrado Gastritis_reflujo_desc → gastritis_reflujo_desc';
END
ELSE
BEGIN
    PRINT 'ℹ Columna gastritis_reflujo_desc ya existe';
END

-- problemas_nerviosos_desc
IF NOT EXISTS (SELECT 1 FROM sys.columns WHERE object_id = OBJECT_ID('dbo.antecedente_medico') AND name = 'problemas_nerviosos_desc')
AND NOT EXISTS (SELECT 1 FROM sys.columns WHERE object_id = OBJECT_ID('dbo.antecedente_medico') AND name = 'Problemas_Nerviosos_desc')
BEGIN
    ALTER TABLE dbo.antecedente_medico
    ADD problemas_nerviosos_desc VARCHAR(300) NULL;
    PRINT '✓ Columna problemas_nerviosos_desc agregada';
END
ELSE IF EXISTS (SELECT 1 FROM sys.columns WHERE object_id = OBJECT_ID('dbo.antecedente_medico') AND name = 'Problemas_Nerviosos_desc')
BEGIN
    EXEC sp_rename 'dbo.antecedente_medico.Problemas_Nerviosos_desc', 'problemas_nerviosos_desc', 'COLUMN';
    PRINT '✓ Renombrado Problemas_Nerviosos_desc → problemas_nerviosos_desc';
END
ELSE
BEGIN
    PRINT 'ℹ Columna problemas_nerviosos_desc ya existe';
END

-- asma_problemas_respiratorios_desc
IF NOT EXISTS (SELECT 1 FROM sys.columns WHERE object_id = OBJECT_ID('dbo.antecedente_medico') AND name = 'asma_problemas_respiratorios_desc')
AND NOT EXISTS (SELECT 1 FROM sys.columns WHERE object_id = OBJECT_ID('dbo.antecedente_medico') AND name = 'Asma_ProblemasRespiratorios_desc')
BEGIN
    ALTER TABLE dbo.antecedente_medico
    ADD asma_problemas_respiratorios_desc VARCHAR(300) NULL;
    PRINT '✓ Columna asma_problemas_respiratorios_desc agregada';
END
ELSE IF EXISTS (SELECT 1 FROM sys.columns WHERE object_id = OBJECT_ID('dbo.antecedente_medico') AND name = 'Asma_ProblemasRespiratorios_desc')
BEGIN
    EXEC sp_rename 'dbo.antecedente_medico.Asma_ProblemasRespiratorios_desc', 'asma_problemas_respiratorios_desc', 'COLUMN';
    PRINT '✓ Renombrado Asma_ProblemasRespiratorios_desc → asma_problemas_respiratorios_desc';
END
ELSE
BEGIN
    PRINT 'ℹ Columna asma_problemas_respiratorios_desc ya existe';
END

GO

PRINT '=== MIGRACIÓN COMPLETADA ===';
PRINT 'Todas las columnas de padecimientos sistémicos están listas';
GO
