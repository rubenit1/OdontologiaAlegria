-- =====================================================================
-- V2 — Evaluación extraoral y plan de tratamiento
--
-- Pedido de la clínica sobre la ficha de exploración:
--   · Dolor de cabeza / oídos / cuello (sí-no + descripción) junto a cada palpación
--   · Notas libres al final de la evaluación extraoral
--   · Requiere radiografías complementarias y Odontología general en el plan
--   · Notas libres al final del plan de tratamiento
--   · Más tipos de mordida
--
-- Columnas nuevas en PascalCase (convención vigente para lo nuevo, igual que
-- pago.SedeId), aunque exploracion_clinica sea una tabla legacy en snake_case.
--
-- Los flags van como BIT, no como VARCHAR: las columnas *_hallazgo viejas son
-- VARCHAR(100) y eso provoca que un "no" se lea como verdadero en el frontend.
-- =====================================================================

BEGIN TRANSACTION;

-- ---------------------------------------------------------------------
-- 1. Evaluación extraoral: dolores asociados a cada palpación
-- ---------------------------------------------------------------------
ALTER TABLE dbo.exploracion_clinica ADD
    DolorCabeza     BIT          NOT NULL CONSTRAINT DF_exploracion_clinica_DolorCabeza DEFAULT (0),
    DolorCabezaObs  VARCHAR(MAX) NULL,
    DolorOidos      BIT          NOT NULL CONSTRAINT DF_exploracion_clinica_DolorOidos  DEFAULT (0),
    DolorOidosObs   VARCHAR(MAX) NULL,
    DolorCuello     BIT          NOT NULL CONSTRAINT DF_exploracion_clinica_DolorCuello DEFAULT (0),
    DolorCuelloObs  VARCHAR(MAX) NULL,
    NotasExtraoral  VARCHAR(MAX) NULL;

-- ---------------------------------------------------------------------
-- 2. Plan de tratamiento sugerido: dos clasificaciones nuevas + notas
-- ---------------------------------------------------------------------
ALTER TABLE dbo.exploracion_clinica ADD
    RequiereRadiografiasComplementarias BIT NOT NULL
        CONSTRAINT DF_exploracion_clinica_RequiereRadiografias DEFAULT (0),
    RequiereOdontologiaGeneral BIT NOT NULL
        CONSTRAINT DF_exploracion_clinica_RequiereOdontologiaGeneral DEFAULT (0),
    NotasPlan VARCHAR(MAX) NULL;

-- ---------------------------------------------------------------------
-- 3. Catálogo de tipos de mordida
--    Solo inserta los que falten, para que sea idempotente.
-- ---------------------------------------------------------------------
INSERT INTO dbo.tipo_mordida (nombre, estado)
SELECT v.nombre, 1
FROM (VALUES
    ('Mordida abierta'),
    ('Mordida profunda'),
    ('Mordida cruzada'),
    ('Otros')
) AS v(nombre)
WHERE NOT EXISTS (
    SELECT 1 FROM dbo.tipo_mordida t WHERE t.nombre = v.nombre
);

COMMIT TRANSACTION;

-- ROLLBACK;
