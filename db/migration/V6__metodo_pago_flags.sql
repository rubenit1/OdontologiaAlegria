-- =====================================================================
-- V6 — Banderas explícitas en metodo_pago
--
-- El reporte de honorarios decidía "lleva factura (12%)" y "es efectivo"
-- por el NOMBRE del método (LIKE '%pos%'), y "Depósito" contiene "pos":
-- un depósito le habría descontado el 12% al doctor. Ahora es un dato.
--
-- Valores iniciales por nombre, con reglas estrictas. Revisar en Azure después
-- de migrar:  SELECT id, nombre, RequiereFactura, EsEfectivo FROM metodo_pago;
-- =====================================================================

BEGIN TRANSACTION;

ALTER TABLE dbo.metodo_pago ADD
    RequiereFactura BIT NOT NULL CONSTRAINT DF_metodo_pago_RequiereFactura DEFAULT (0),
    EsEfectivo      BIT NOT NULL CONSTRAINT DF_metodo_pago_EsEfectivo      DEFAULT (0);
GO

UPDATE dbo.metodo_pago
   SET EsEfectivo = 1
 WHERE nombre LIKE '%efectivo%';

-- POS / tarjeta: "Pos ..." como palabra, no dentro de otra (de-pós-ito)
UPDATE dbo.metodo_pago
   SET RequiereFactura = 1
 WHERE nombre LIKE 'pos %' OR nombre = 'pos' OR nombre LIKE '% pos' OR nombre LIKE '% pos %'
    OR nombre LIKE '%tarjeta%' OR nombre LIKE '%visa%';

COMMIT TRANSACTION;

-- ROLLBACK;
