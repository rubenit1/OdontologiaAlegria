-- ============================================================
-- 027 — Fix: recordatorio_log.tipo demasiado corto
-- La columna 'tipo' era VARCHAR(5): cabían '24H' y '2H', pero
-- 'SEGUIMIENTO' (11 chars) reventaba el INSERT de LogAsync por
-- truncamiento. Como el log nunca se grababa, el dedup
-- (NOT EXISTS sobre recordatorio_log) jamás se activaba y el
-- BackgroundService reenviaba el correo de seguimiento cada 15
-- min en loop. Se ensancha a VARCHAR(20).
-- (También deja margen para 'WHATSAPP' a futuro.)
-- ============================================================

BEGIN TRANSACTION;

ALTER TABLE dbo.recordatorio_log
    ALTER COLUMN tipo VARCHAR(20) NOT NULL;

COMMIT;
-- ROLLBACK;
