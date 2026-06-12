-- ============================================================
-- 031 — Índice único filtrado en paciente.dpi
--  Garantía dura (Capa 1) contra DPI repetido: el DPI es único
--  CUANDO está presente; se permiten múltiples NULL/vacío
--  (emergencias, menores, pacientes que no lo recuerdan).
--  Requiere que no existan DPIs duplicados (resueltos por fusión
--  de expedientes — ver sp_fusionar_paciente, migración 030).
-- ============================================================

BEGIN TRANSACTION;

CREATE UNIQUE INDEX UX_paciente_dpi
    ON dbo.paciente (dpi)
    WHERE dpi IS NOT NULL AND dpi <> '';

COMMIT;
-- ROLLBACK;
-- DROP INDEX UX_paciente_dpi ON dbo.paciente;
