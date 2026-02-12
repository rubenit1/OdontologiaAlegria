-- =============================================
-- Actualización del Stored Procedure: sp_crud_antecedente_medico
-- Descripción: Actualiza los campos de diabetes y presión arterial
-- =============================================

USE [BD_Odontologia]
GO

PRINT '=== ACTUALIZANDO sp_crud_antecedente_medico ===';
GO

-- Primero, verificar que las columnas existan en la tabla antecedente_medico_paciente
-- Si no existen, agregarlas

IF NOT EXISTS (SELECT 1 FROM sys.columns WHERE object_id = OBJECT_ID('dbo.antecedente_medico') AND name = 'diabetes_valor_preprandial')
BEGIN
    ALTER TABLE dbo.antecedente_medico
    ADD diabetes_valor_preprandial DECIMAL(5,2) NULL;
    PRINT '✓ Columna diabetes_valor_preprandial agregada a antecedente_medico';
END

IF NOT EXISTS (SELECT 1 FROM sys.columns WHERE object_id = OBJECT_ID('dbo.antecedente_medico') AND name = 'diabetes_valor_postprandial')
BEGIN
    ALTER TABLE dbo.antecedente_medico
    ADD diabetes_valor_postprandial DECIMAL(5,2) NULL;
    PRINT '✓ Columna diabetes_valor_postprandial agregada a antecedente_medico';
END

IF NOT EXISTS (SELECT 1 FROM sys.columns WHERE object_id = OBJECT_ID('dbo.antecedente_medico') AND name = 'presion_tipo')
BEGIN
    ALTER TABLE dbo.antecedente_medico
    ADD presion_tipo VARCHAR(20) NULL;
    PRINT '✓ Columna presion_tipo agregada a antecedente_medico';
END

IF NOT EXISTS (SELECT 1 FROM sys.columns WHERE object_id = OBJECT_ID('dbo.antecedente_medico') AND name = 'presion_rango_actual')
BEGIN
    ALTER TABLE dbo.antecedente_medico
    ADD presion_rango_actual VARCHAR(20) NULL;
    PRINT '✓ Columna presion_rango_actual agregada a antecedente_medico';
END

IF NOT EXISTS (SELECT 1 FROM sys.columns WHERE object_id = OBJECT_ID('dbo.antecedente_medico') AND name = 'presion_controlado')
BEGIN
    ALTER TABLE dbo.antecedente_medico
    ADD presion_controlado BIT NULL;
    PRINT '✓ Columna presion_controlado agregada a antecedente_medico';
END

IF NOT EXISTS (SELECT 1 FROM sys.columns WHERE object_id = OBJECT_ID('dbo.antecedente_medico') AND name = 'presion_control_descripcion')
BEGIN
    ALTER TABLE dbo.antecedente_medico
    ADD presion_control_descripcion VARCHAR(500) NULL;
    PRINT '✓ Columna presion_control_descripcion agregada a antecedente_medico';
END

-- Eliminar columnas antiguas de diabetes y presión arterial si existen
IF EXISTS (SELECT 1 FROM sys.columns WHERE object_id = OBJECT_ID('dbo.antecedente_medico') AND name = 'diabetesPre')
BEGIN
    ALTER TABLE dbo.antecedente_medico
    DROP COLUMN diabetesPre;
    PRINT '✓ Columna diabetesPre eliminada';
END

IF EXISTS (SELECT 1 FROM sys.columns WHERE object_id = OBJECT_ID('dbo.antecedente_medico') AND name = 'diabetesPreMedicion')
BEGIN
    ALTER TABLE dbo.antecedente_medico
    DROP COLUMN diabetesPreMedicion;
    PRINT '✓ Columna diabetesPreMedicion eliminada';
END

IF EXISTS (SELECT 1 FROM sys.columns WHERE object_id = OBJECT_ID('dbo.antecedente_medico') AND name = 'diabetesPost')
BEGIN
    ALTER TABLE dbo.antecedente_medico
    DROP COLUMN diabetesPost;
    PRINT '✓ Columna diabetesPost eliminada';
END

IF EXISTS (SELECT 1 FROM sys.columns WHERE object_id = OBJECT_ID('dbo.antecedente_medico') AND name = 'diabetesPostMedicion')
BEGIN
    ALTER TABLE dbo.antecedente_medico
    DROP COLUMN diabetesPostMedicion;
    PRINT '✓ Columna diabetesPostMedicion eliminada';
END

IF EXISTS (SELECT 1 FROM sys.columns WHERE object_id = OBJECT_ID('dbo.antecedente_medico') AND name = 'presion_arterial_medicion')
BEGIN
    ALTER TABLE dbo.antecedente_medico
    DROP COLUMN presion_arterial_medicion;
    PRINT '✓ Columna presion_arterial_medicion eliminada';
END

IF EXISTS (SELECT 1 FROM sys.columns WHERE object_id = OBJECT_ID('dbo.antecedente_medico') AND name = 'presion_arterial_obs')
BEGIN
    ALTER TABLE dbo.antecedente_medico
    DROP COLUMN presion_arterial_obs;
    PRINT '✓ Columna presion_arterial_obs eliminada';
END

GO

PRINT '=== MIGRACIÓN DE TABLA COMPLETADA ===';
PRINT '';
PRINT 'NOTA: Ahora debes actualizar el stored procedure sp_crud_antecedente_medico';
PRINT 'para que use los nuevos campos. Esto requiere modificar el SP manualmente';
PRINT 'o ejecutar un script de actualización del SP.';
GO
