-- =====================================================================
-- V10 — Exploración: mordida no excluyente, estudios complementarios como
--        lista y especialidades recomendadas (paquete P19: S-020, S-021 sin
--        cobro, S-022)
--
-- Fuente clínica: bitacora/2026-11-15_presentacion_doctor.md (láminas 2,
-- 9–11 y 12).
--   · Mordida: varias marcas por exploración (ExploracionMordida) sobre el
--     catálogo tipo_mordida, que gana la columna Orden. "Otros" se queda y
--     hay un solo campo de notas (decisión por defecto, pregunta 31).
--     tipo_mordida_id se queda para los datos viejos y el SP lo llena con la
--     primera marca.
--   · Estudios: catálogo propio EstudioComplementario (13 estudios de la
--     lámina, sin precio) y ExploracionEstudio con EnClinica (1 en la
--     clínica, 0 orden de referencia, NULL sin indicar). El texto libre
--     estudios_complementarios se queda como notas.
--   · Especialidades: campos. Se reúsan RequiereOdontologiaGeneral,
--     requiere_rehabilitacion y requiere_ortodoncia; se agregan RMR, cirugía
--     maxilofacial y armonización orofacial, más notas. La tabla especialidad
--     NO se usa: es el catálogo de los odontólogos.
--
-- Aditivo. No cambia nombres, estados ni columnas existentes. Los seeds van
-- por nombre (producción y Docker tienen IDs distintos en tipo_mordida).
-- El lote 3 solo inserta en tablas nuevas: lleva tipo_mordida_id, escaneo y
-- ateneo de cada exploración a sus marcas.
-- Respaldo previo en producción: db/deploy/09_backup_exploracion_mordida.sql
-- Diseño: .claude/skills/alegria-construir/references/paquetes/P19-exploracion-especialidades-mordida-estudios.md
-- =====================================================================

-- Lote 1 · esquema
BEGIN TRANSACTION;

ALTER TABLE dbo.tipo_mordida ADD Orden INT NULL;

ALTER TABLE dbo.exploracion_clinica ADD
    MordidaNotas                  VARCHAR(500) NULL,
    RequiereRmr                   BIT NOT NULL CONSTRAINT DF_exploracion_clinica_RequiereRmr DEFAULT (0),
    RequiereCirugiaMaxilofacial   BIT NOT NULL CONSTRAINT DF_exploracion_clinica_RequiereCirugiaMaxilofacial DEFAULT (0),
    RequiereArmonizacionOrofacial BIT NOT NULL CONSTRAINT DF_exploracion_clinica_RequiereArmonizacionOrofacial DEFAULT (0),
    EspecialidadesNotas           VARCHAR(500) NULL;

CREATE TABLE dbo.EstudioComplementario (
    Id              INT IDENTITY(1,1) NOT NULL CONSTRAINT PK_EstudioComplementario PRIMARY KEY,
    Nombre          VARCHAR(100) NOT NULL CONSTRAINT UQ_EstudioComplementario_Nombre UNIQUE,
    Orden           INT NOT NULL,
    PermiteCantidad BIT NOT NULL CONSTRAINT DF_EstudioComplementario_PermiteCantidad DEFAULT (0),
    Estado          BIT NOT NULL CONSTRAINT DF_EstudioComplementario_Estado DEFAULT (1)
);

CREATE TABLE dbo.ExploracionMordida (
    Id            INT IDENTITY(1,1) NOT NULL CONSTRAINT PK_ExploracionMordida PRIMARY KEY,
    ExploracionId INT NOT NULL CONSTRAINT FK_ExploracionMordida_ExploracionClinica REFERENCES dbo.exploracion_clinica(id),
    TipoMordidaId INT NOT NULL CONSTRAINT FK_ExploracionMordida_TipoMordida REFERENCES dbo.tipo_mordida(id),
    Estado        BIT NOT NULL CONSTRAINT DF_ExploracionMordida_Estado DEFAULT (1),
    CONSTRAINT UQ_ExploracionMordida UNIQUE (ExploracionId, TipoMordidaId)
);
CREATE INDEX IX_ExploracionMordida_TipoMordidaId ON dbo.ExploracionMordida(TipoMordidaId) WHERE Estado = 1;

CREATE TABLE dbo.ExploracionEstudio (
    Id                      INT IDENTITY(1,1) NOT NULL CONSTRAINT PK_ExploracionEstudio PRIMARY KEY,
    ExploracionId           INT NOT NULL CONSTRAINT FK_ExploracionEstudio_ExploracionClinica REFERENCES dbo.exploracion_clinica(id),
    EstudioComplementarioId INT NOT NULL CONSTRAINT FK_ExploracionEstudio_EstudioComplementario REFERENCES dbo.EstudioComplementario(Id),
    EnClinica               BIT NULL,   -- 1 en la clínica · 0 orden de referencia · NULL sin indicar
    Cantidad                INT NOT NULL CONSTRAINT DF_ExploracionEstudio_Cantidad DEFAULT (1)
                            CONSTRAINT CK_ExploracionEstudio_Cantidad CHECK (Cantidad BETWEEN 1 AND 32),
    Estado                  BIT NOT NULL CONSTRAINT DF_ExploracionEstudio_Estado DEFAULT (1),
    CONSTRAINT UQ_ExploracionEstudio UNIQUE (ExploracionId, EstudioComplementarioId)
);
CREATE INDEX IX_ExploracionEstudio_EstudioComplementarioId ON dbo.ExploracionEstudio(EstudioComplementarioId) WHERE Estado = 1;

-- Table types nuevos (nunca se alteran; si cambian, se crea otro).
CREATE TYPE dbo.ExploracionMordidaTableType AS TABLE (
    TipoMordidaId INT NOT NULL PRIMARY KEY
);
CREATE TYPE dbo.ExploracionEstudioTableType AS TABLE (
    EstudioComplementarioId INT NOT NULL PRIMARY KEY,
    EnClinica               BIT NULL,
    Cantidad                INT NOT NULL
);

COMMIT TRANSACTION;
GO

-- Lote 2 · seeds de catálogo (idempotentes, por nombre)
BEGIN TRANSACTION;

DECLARE @mordida TABLE (Orden INT, Nombre VARCHAR(50), Alterno1 VARCHAR(50), Alterno2 VARCHAR(50));
INSERT INTO @mordida (Orden, Nombre, Alterno1, Alterno2) VALUES
    (1, 'Clase I',               'Clase 1',         'Clase I'),
    (2, 'Clase II',              'Clase 2',         'Clase II'),
    (3, 'Clase III',             'Clase 3',         'Clase III'),
    (4, 'Mordida abierta',       'Abierta',         'Mordida abierta'),
    (5, 'Mordida profunda',      'Profunda',        'Mordida profunda'),
    (6, 'Mordida cruzada',       'Cruzada',         'Mordida cruzada'),
    (7, 'Mordida borde a borde', 'Borde a borde',   'Mordida borde a borde'),
    (8, 'Mordida mixta',         'Mixta',           'Mordida mixta'),
    (9, 'Otros',                 'Otros',           'Otros');

INSERT INTO dbo.tipo_mordida (nombre, estado)
SELECT m.Nombre, 1
FROM @mordida m
WHERE NOT EXISTS (SELECT 1 FROM dbo.tipo_mordida t
                  WHERE t.nombre IN (m.Nombre, m.Alterno1, m.Alterno2));

UPDATE t SET t.Orden = m.Orden
FROM dbo.tipo_mordida t
JOIN @mordida m ON t.nombre IN (m.Nombre, m.Alterno1, m.Alterno2);

DECLARE @estudio TABLE (Orden INT, Nombre VARCHAR(100), PermiteCantidad BIT);
INSERT INTO @estudio (Orden, Nombre, PermiteCantidad) VALUES
    (1,  'Escaneo', 0),
    (2,  'Radiografía periapical', 1),
    (3,  'Set completo de radiografías periapicales', 0),
    (4,  'Tomografía cuadro pequeño o semiarcada', 0),
    (5,  'Tomografía arcada completa', 0),
    (6,  'Tomografía bimaxilar', 0),
    (7,  'Tomografía de cráneo completo', 0),
    (8,  'Radiografía cefalométrica', 0),
    (9,  'Radiografía panorámica', 0),
    (10, 'Set para ortodoncia', 0),
    (11, 'Ateneo', 0),
    (12, 'Estudios de laboratorio', 0),
    (13, 'Otros', 0);

INSERT INTO dbo.EstudioComplementario (Nombre, Orden, PermiteCantidad)
SELECT e.Nombre, e.Orden, e.PermiteCantidad
FROM @estudio e
WHERE NOT EXISTS (SELECT 1 FROM dbo.EstudioComplementario x WHERE x.Nombre = e.Nombre);

COMMIT TRANSACTION;
GO

-- Lote 3 · llevar lo viejo a las marcas (solo inserta en tablas nuevas)
BEGIN TRANSACTION;

INSERT INTO dbo.ExploracionMordida (ExploracionId, TipoMordidaId)
SELECT ec.id, ec.tipo_mordida_id
FROM dbo.exploracion_clinica ec
WHERE ec.tipo_mordida_id IS NOT NULL
  AND NOT EXISTS (SELECT 1 FROM dbo.ExploracionMordida m
                  WHERE m.ExploracionId = ec.id AND m.TipoMordidaId = ec.tipo_mordida_id);

-- Escaneo y ateneo: no se sabe si fue en la clínica o con orden de referencia.
INSERT INTO dbo.ExploracionEstudio (ExploracionId, EstudioComplementarioId, EnClinica)
SELECT ec.id, e.Id, NULL
FROM dbo.exploracion_clinica ec
JOIN dbo.EstudioComplementario e ON e.Nombre = 'Escaneo'
WHERE ec.requiere_escaneo = 1
  AND NOT EXISTS (SELECT 1 FROM dbo.ExploracionEstudio x
                  WHERE x.ExploracionId = ec.id AND x.EstudioComplementarioId = e.Id);

INSERT INTO dbo.ExploracionEstudio (ExploracionId, EstudioComplementarioId, EnClinica)
SELECT ec.id, e.Id, NULL
FROM dbo.exploracion_clinica ec
JOIN dbo.EstudioComplementario e ON e.Nombre = 'Ateneo'
WHERE ec.requiere_ateneo = 1
  AND NOT EXISTS (SELECT 1 FROM dbo.ExploracionEstudio x
                  WHERE x.ExploracionId = ec.id AND x.EstudioComplementarioId = e.Id);

-- RequiereRadiografiasComplementarias no dice cuál: se queda en su columna.

COMMIT TRANSACTION;

-- ROLLBACK;
