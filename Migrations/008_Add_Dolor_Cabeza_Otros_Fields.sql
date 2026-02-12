-- =============================================
-- Migración: Agregar Campos Adicionales para Dolor de Cabeza y Otros Padecimientos
-- Descripción: Agrega campos para regiones de dolor de cabeza, frecuencia, y campo "Otro"
-- =============================================

USE [BD_Odontologia]
GO

PRINT '=== INICIANDO MIGRACIÓN: Campos Adicionales de Antecedentes Médicos ===';
GO

-- ==================== DOLOR DE CABEZA - REGIONES ====================
IF NOT EXISTS (SELECT 1 FROM sys.columns WHERE object_id = OBJECT_ID('dbo.antecedente_medico') AND name = 'dolor_cabeza_region_frontal')
BEGIN
    ALTER TABLE dbo.antecedente_medico
    ADD dolor_cabeza_region_frontal BIT NULL;
    PRINT '✓ Columna dolor_cabeza_region_frontal agregada';
END

IF NOT EXISTS (SELECT 1 FROM sys.columns WHERE object_id = OBJECT_ID('dbo.antecedente_medico') AND name = 'dolor_cabeza_region_temporal')
BEGIN
    ALTER TABLE dbo.antecedente_medico
    ADD dolor_cabeza_region_temporal BIT NULL;
    PRINT '✓ Columna dolor_cabeza_region_temporal agregada';
END

IF NOT EXISTS (SELECT 1 FROM sys.columns WHERE object_id = OBJECT_ID('dbo.antecedente_medico') AND name = 'dolor_cabeza_region_occipital')
BEGIN
    ALTER TABLE dbo.antecedente_medico
    ADD dolor_cabeza_region_occipital BIT NULL;
    PRINT '✓ Columna dolor_cabeza_region_occipital agregada';
END

IF NOT EXISTS (SELECT 1 FROM sys.columns WHERE object_id = OBJECT_ID('dbo.antecedente_medico') AND name = 'dolor_cabeza_frecuencia')
BEGIN
    ALTER TABLE dbo.antecedente_medico
    ADD dolor_cabeza_frecuencia VARCHAR(100) NULL;
    PRINT '✓ Columna dolor_cabeza_frecuencia agregada';
END

-- ==================== OTROS PADECIMIENTOS ====================
IF NOT EXISTS (SELECT 1 FROM sys.columns WHERE object_id = OBJECT_ID('dbo.antecedente_medico') AND name = 'otros_padecimientos_desc')
BEGIN
    ALTER TABLE dbo.antecedente_medico
    ADD otros_padecimientos_desc VARCHAR(500) NULL;
    PRINT '✓ Columna otros_padecimientos_desc agregada';
END

GO

-- ==================== MIGRAR DATOS DE DOLOR_CABEZA_REGION ====================
-- Migrar datos de la columna antigua dolor_cabeza_region a las nuevas columnas
IF EXISTS (SELECT 1 FROM sys.columns WHERE object_id = OBJECT_ID('dbo.antecedente_medico') AND name = 'dolor_cabeza_region')
BEGIN
    PRINT 'Migrando datos de dolor_cabeza_region a las nuevas columnas...';
    
    UPDATE dbo.antecedente_medico
    SET dolor_cabeza_region_frontal = CASE WHEN dolor_cabeza_region LIKE '%frontal%' THEN 1 ELSE 0 END,
        dolor_cabeza_region_temporal = CASE WHEN dolor_cabeza_region LIKE '%temporal%' OR dolor_cabeza_region LIKE '%lateral%' THEN 1 ELSE 0 END,
        dolor_cabeza_region_occipital = CASE WHEN dolor_cabeza_region LIKE '%occipital%' OR dolor_cabeza_region LIKE '%posterior%' THEN 1 ELSE 0 END
    WHERE dolor_cabeza_region IS NOT NULL AND dolor_cabeza_region != '';
    
    PRINT '✓ Datos migrados';
    
    -- Ahora eliminar la columna antigua
    ALTER TABLE dbo.antecedente_medico
    DROP COLUMN dolor_cabeza_region;
    PRINT '✓ Columna dolor_cabeza_region eliminada';
END
ELSE
BEGIN
    PRINT 'ℹ Columna dolor_cabeza_region no existe, no se requiere migración';
END

GO

PRINT '=== MIGRACIÓN COMPLETADA ===';
PRINT '';
PRINT 'Resumen de columnas agregadas:';
PRINT '  - dolor_cabeza_region_frontal (BIT)';
PRINT '  - dolor_cabeza_region_temporal (BIT)';
PRINT '  - dolor_cabeza_region_occipital (BIT)';
PRINT '  - dolor_cabeza_frecuencia (VARCHAR 100)';
PRINT '  - otros_padecimientos_desc (VARCHAR 500)';
PRINT '';
PRINT 'Columnas eliminadas:';
PRINT '  - dolor_cabeza_region (migrada a campos separados)';
GO
