-- =====================================================================
-- V5 — Salidas de caja en el cierre del día
--
-- Herlinda paga a los doctores en efectivo cada día y paga los laboratorios
-- y envíos de la caja. El efectivo que debe quedar es:
--     efectivo recibido − líquido pagado a doctores − ajustes pagados
-- (el IVA no sale: se queda y se paga a SAT mensual).
-- Se guarda el desglose para que el cierre histórico explique su número.
-- Cierres anteriores a V5 quedan con NULL (su efectivo_esperado era solo lo recibido).
-- Columnas nuevas en PascalCase aunque cierre_caja sea tabla legacy.
-- =====================================================================

BEGIN TRANSACTION;

ALTER TABLE dbo.cierre_caja ADD
    EfectivoRecibido DECIMAL(12,2) NULL,
    PagadoDoctores   DECIMAL(12,2) NULL,
    PagadoAjustes    DECIMAL(12,2) NULL;

COMMIT TRANSACTION;

-- ROLLBACK;
