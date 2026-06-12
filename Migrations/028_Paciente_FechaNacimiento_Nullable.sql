-- ============================================================
-- 028 — paciente.fecha_nacimiento ahora opcional (nullable)
-- El personal de odontología no puede registrar pacientes
-- antiguos que no tienen fecha de nacimiento en archivo.
-- Junto con DTO DateOnly? y el frontend sin 'required', permite
-- guardar la ficha sin fecha. (dpi ya era nullable, no se toca.)
-- ============================================================

BEGIN TRANSACTION;

ALTER TABLE dbo.paciente
    ALTER COLUMN fecha_nacimiento DATE NULL;

COMMIT;
-- ROLLBACK;
