-- =============================================
-- Migración: Estandarizar Nombres de Columnas en antecedente_medico
-- Descripción: Renombra columnas para usar snake_case consistente
-- =============================================

USE [BD_Odontologia]
GO

PRINT '=== ESTANDARIZANDO NOMBRES DE COLUMNAS ===';
GO

-- Renombrar diabetesObs a diabetes_obs
IF EXISTS (SELECT 1 FROM sys.columns WHERE object_id = OBJECT_ID('dbo.antecedente_medico') AND name = 'diabetesObs')
BEGIN
    EXEC sp_rename 'dbo.antecedente_medico.diabetesObs', 'diabetes_obs', 'COLUMN';
    PRINT '✓ Renombrado diabetesObs → diabetes_obs';
END

-- Renombrar cardiopatías a cardiopatias (sin tilde)
IF EXISTS (SELECT 1 FROM sys.columns WHERE object_id = OBJECT_ID('dbo.antecedente_medico') AND name = 'cardiopatías')
BEGIN
    EXEC sp_rename 'dbo.antecedente_medico.cardiopatías', 'cardiopatias', 'COLUMN';
    PRINT '✓ Renombrado cardiopatías → cardiopatias';
END

-- Renombrar Problemas_hepaticos_renales a problemas_hepaticos_renales
IF EXISTS (SELECT 1 FROM sys.columns WHERE object_id = OBJECT_ID('dbo.antecedente_medico') AND name = 'Problemas_hepaticos_renales')
BEGIN
    EXEC sp_rename 'dbo.antecedente_medico.Problemas_hepaticos_renales', 'problemas_hepaticos_renales', 'COLUMN';
    PRINT '✓ Renombrado Problemas_hepaticos_renales → problemas_hepaticos_renales';
END

-- Renombrar Alteraciones_Sanguineas a alteraciones_sanguineas
IF EXISTS (SELECT 1 FROM sys.columns WHERE object_id = OBJECT_ID('dbo.antecedente_medico') AND name = 'Alteraciones_Sanguineas')
BEGIN
    EXEC sp_rename 'dbo.antecedente_medico.Alteraciones_Sanguineas', 'alteraciones_sanguineas', 'COLUMN';
    PRINT '✓ Renombrado Alteraciones_Sanguineas → alteraciones_sanguineas';
END

-- Renombrar Alteraciones_Hormonales a alteraciones_hormonales
IF EXISTS (SELECT 1 FROM sys.columns WHERE object_id = OBJECT_ID('dbo.antecedente_medico') AND name = 'Alteraciones_Hormonales')
BEGIN
    EXEC sp_rename 'dbo.antecedente_medico.Alteraciones_Hormonales', 'alteraciones_hormonales', 'COLUMN';
    PRINT '✓ Renombrado Alteraciones_Hormonales → alteraciones_hormonales';
END

-- Renombrar Osteoporosis a osteoporosis
IF EXISTS (SELECT 1 FROM sys.columns WHERE object_id = OBJECT_ID('dbo.antecedente_medico') AND name = 'Osteoporosis')
BEGIN
    EXEC sp_rename 'dbo.antecedente_medico.Osteoporosis', 'osteoporosis', 'COLUMN';
    PRINT '✓ Renombrado Osteoporosis → osteoporosis';
END

-- Renombrar Artitis_Reumatismo a artitis_reumatismo
IF EXISTS (SELECT 1 FROM sys.columns WHERE object_id = OBJECT_ID('dbo.antecedente_medico') AND name = 'Artitis_Reumatismo')
BEGIN
    EXEC sp_rename 'dbo.antecedente_medico.Artitis_Reumatismo', 'artitis_reumatismo', 'COLUMN';
    PRINT '✓ Renombrado Artitis_Reumatismo → artitis_reumatismo';
END

-- Renombrar Gastritis_reflujo_desc a gastritis_reflujo_desc
IF EXISTS (SELECT 1 FROM sys.columns WHERE object_id = OBJECT_ID('dbo.antecedente_medico') AND name = 'Gastritis_reflujo_desc')
BEGIN
    EXEC sp_rename 'dbo.antecedente_medico.Gastritis_reflujo_desc', 'gastritis_reflujo_desc', 'COLUMN';
    PRINT '✓ Renombrado Gastritis_reflujo_desc → gastritis_reflujo_desc';
END

-- Renombrar Problemas_Nerviosos_desc a problemas_nerviosos_desc
IF EXISTS (SELECT 1 FROM sys.columns WHERE object_id = OBJECT_ID('dbo.antecedente_medico') AND name = 'Problemas_Nerviosos_desc')
BEGIN
    EXEC sp_rename 'dbo.antecedente_medico.Problemas_Nerviosos_desc', 'problemas_nerviosos_desc', 'COLUMN';
    PRINT '✓ Renombrado Problemas_Nerviosos_desc → problemas_nerviosos_desc';
END

-- Renombrar Asma_ProblemasRespiratorios_desc a asma_problemas_respiratorios_desc
IF EXISTS (SELECT 1 FROM sys.columns WHERE object_id = OBJECT_ID('dbo.antecedente_medico') AND name = 'Asma_ProblemasRespiratorios_desc')
BEGIN
    EXEC sp_rename 'dbo.antecedente_medico.Asma_ProblemasRespiratorios_desc', 'asma_problemas_respiratorios_desc', 'COLUMN';
    PRINT '✓ Renombrado Asma_ProblemasRespiratorios_desc → asma_problemas_respiratorios_desc';
END

-- Renombrar Presion_Arterial a presion_arterial
IF EXISTS (SELECT 1 FROM sys.columns WHERE object_id = OBJECT_ID('dbo.antecedente_medico') AND name = 'Presion_Arterial')
BEGIN
    EXEC sp_rename 'dbo.antecedente_medico.Presion_Arterial', 'presion_arterial', 'COLUMN';
    PRINT '✓ Renombrado Presion_Arterial → presion_arterial';
END

-- Renombrar Presion_Arterial_Medicion a presion_arterial_medicion
IF EXISTS (SELECT 1 FROM sys.columns WHERE object_id = OBJECT_ID('dbo.antecedente_medico') AND name = 'Presion_Arterial_Medicion')
BEGIN
    EXEC sp_rename 'dbo.antecedente_medico.Presion_Arterial_Medicion', 'presion_arterial_medicion', 'COLUMN';
    PRINT '✓ Renombrado Presion_Arterial_Medicion → presion_arterial_medicion';
END

-- Renombrar Presion_Arterial_Observaciones a presion_arterial_observaciones
IF EXISTS (SELECT 1 FROM sys.columns WHERE object_id = OBJECT_ID('dbo.antecedente_medico') AND name = 'Presion_Arterial_Observaciones')
BEGIN
    EXEC sp_rename 'dbo.antecedente_medico.Presion_Arterial_Observaciones', 'presion_arterial_observaciones', 'COLUMN';
    PRINT '✓ Renombrado Presion_Arterial_Observaciones → presion_arterial_observaciones';
END

GO

PRINT '=== ESTANDARIZACIÓN COMPLETADA ===';
PRINT 'Todas las columnas ahora usan snake_case minúsculas';
GO
