-- =====================================================================
-- CATÁLOGO DEL ODONTOGRAMA PARA LA BD LOCAL (nunca Azure)
-- Producción no estaba accesible (suscripción deshabilitada). Los IDs y nombres
-- salen del propio código, que los usa fijos:
--   * exploclinica.component.ts (DENTAL_ALIASES, getSurfaceLabel)
--   * Services/GeminiService.cs (prompt de voz)
-- Los marcados (inferido) NO aparecen en el código: se completaron según
-- DienteOdontogramaDto. Reemplazar con los de producción cuando se pueda.
-- Categorías: las que agrupa la UI (Caries, Estado, Vitalidad, Restauración,
-- Tratamiento, Movilidad, Sintomatología). Caries/Restauración/Tratamiento
-- salen en "hallazgos por cara"; el resto es de pieza completa.
-- =====================================================================
SET NOCOUNT ON;
SET XACT_ABORT ON;
BEGIN TRANSACTION;

-- Superficies con los IDs que usa el código: 1 Mesial, 2 Distal, 3 Bucal,
-- 4 Lingual/Palatina, 5 Oclusal/Incisal, 6 Cervical
IF NOT EXISTS (SELECT 1 FROM dbo.odontograma_superficie)
BEGIN
    DELETE FROM dbo.superficie_dental;
    DBCC CHECKIDENT ('dbo.superficie_dental', RESEED, 0) WITH NO_INFOMSGS;
    SET IDENTITY_INSERT dbo.superficie_dental ON;
    INSERT INTO dbo.superficie_dental (id, nombre) VALUES
      (1,'Mesial'),(2,'Distal'),(3,'Bucal'),(4,'Lingual/Palatina'),(5,'Oclusal/Incisal'),(6,'Cervical');
    SET IDENTITY_INSERT dbo.superficie_dental OFF;
END

IF NOT EXISTS (SELECT 1 FROM dbo.hallazgo_clinico_catalogo)
BEGIN
    SET IDENTITY_INSERT dbo.hallazgo_clinico_catalogo ON;
    INSERT INTO dbo.hallazgo_clinico_catalogo (id, nombre, categoria) VALUES
      (1,  'Diente Vital',                  'Vitalidad'),
      (2,  'Diente Necrótico',              'Vitalidad'),
      (3,  'Movilidad Grado 1',             'Movilidad'),
      (4,  'Movilidad Grado 2',             'Movilidad'),
      (5,  'Movilidad Grado 3',             'Movilidad'),
      (6,  'Caries Superficial',            'Caries'),
      (7,  'Caries Profunda',               'Caries'),
      (8,  'Dolor Espontáneo',              'Sintomatología'),
      (9,  'Gingivitis',                    'Sintomatología'),
      (10, 'Diente Ausente',                'Estado'),
      (11, 'Infección Dental',              'Sintomatología'),
      (12, 'Fractura Dental',               'Estado'),
      (13, 'Diente Impactado',              'Estado'),          -- (inferido)
      (14, 'Avulsión',                      'Estado'),          -- (inferido)
      (15, 'Cambio de Color',               'Estado'),          -- (inferido)
      (16, 'Restauración Deficiente',       'Restauración'),
      (17, 'Restauración Funcional',        'Restauración'),
      (18, 'Endodoncia Funcional',          'Tratamiento'),
      (19, 'Corona Funcional',              'Tratamiento'),
      (20, 'Endodoncia Infuncional',        'Tratamiento'),     -- (inferido)
      (21, 'Implante Dental',               'Tratamiento'),
      (22, 'Prótesis',                      'Tratamiento'),
      (23, 'Sensibilidad a la Temperatura', 'Sintomatología'),  -- (inferido)
      (24, 'Desmineralización',             'Caries'),
      (25, 'Resto Radicular',               'Estado'),
      (26, 'Quiste en el área',             'Sintomatología'),
      (27, 'Movilidad Grado 4',             'Movilidad'),
      (28, 'Desgaste Dental',               'Restauración'),    -- (inferido)
      (29, 'Diente Sano',                   'Estado');          -- (inferido) "Sano" limpia la pieza en la UI
    SET IDENTITY_INSERT dbo.hallazgo_clinico_catalogo OFF;
END

IF NOT EXISTS (SELECT 1 FROM dbo.vitalidad_dental)
    INSERT INTO dbo.vitalidad_dental (nombre) VALUES ('Vital'),('No vital / Necrótico'),('Tratado (endodoncia)');
IF NOT EXISTS (SELECT 1 FROM dbo.nivel_caries)
    INSERT INTO dbo.nivel_caries (nombre) VALUES ('Sin caries'),('Esmalte'),('Dentina'),('Pulpa');
IF NOT EXISTS (SELECT 1 FROM dbo.tipo_infeccion)
    INSERT INTO dbo.tipo_infeccion (nombre) VALUES ('Periapical'),('Periodontal'),('Absceso'),('Fístula');
IF NOT EXISTS (SELECT 1 FROM dbo.tipo_radiografia)
    INSERT INTO dbo.tipo_radiografia (nombre) VALUES ('Periapical'),('Panorámica'),('Aleta de mordida'),('Oclusal'),('Cefalométrica');

COMMIT TRANSACTION;

SELECT categoria, COUNT(*) n FROM dbo.hallazgo_clinico_catalogo GROUP BY categoria ORDER BY categoria;
SELECT id, nombre FROM dbo.superficie_dental ORDER BY id;
