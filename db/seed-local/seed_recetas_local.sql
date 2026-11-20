-- =====================================================================
-- SEED LOCAL (solo Docker) para probar P11a: recetas con emisor y anulación.
-- Idempotente: se puede correr varias veces. NO correr en Azure.
-- No toca seed_local.sql (volver a correrlo duplicaría datos).
--
--   sqlcmd -S localhost,14333 -d DBOdontologia -U sa -C -i db/seed-local/seed_recetas_local.sql
--
-- Usuarios de prueba (contraseña de los tres: Prueba-e98efe7c):
--   doc.prueba    rol Odontologo
--   asis.prueba   rol Asistente
--   recep.prueba  rol Recepcionista
-- No tienen menú asignado: entrar por la URL /inicio/recetas.
-- =====================================================================
-- Freno: este seed crea usuarios con contraseña conocida. Si el servidor es
-- Azure SQL (EngineEdition 5) o Managed Instance (8), no ejecuta nada.
-- El freno es SET NOEXEC ON (vale en sqlcmd, SSMS, Azure Data Studio y VS Code).
-- No usar ':on error exit' aquí: fuera de sqlcmd rompe este lote y anula el freno.
IF CAST(SERVERPROPERTY('EngineEdition') AS INT) IN (5, 8)
BEGIN
    RAISERROR('seed_recetas_local.sql es SOLO para la BD local de Docker. No se ejecutó nada.', 16, 1);
    SET NOEXEC ON;
END
GO

SET NOCOUNT ON;
SET XACT_ABORT ON;
BEGIN TRANSACTION;

-- Rol Asistente (en producción se confirma el nombre real con el volcado, S-043)
IF NOT EXISTS (SELECT 1 FROM dbo.rol WHERE nombre = 'Asistente')
    INSERT INTO dbo.rol (nombre, descripcion) VALUES ('Asistente', 'Asistente dental');
IF NOT EXISTS (SELECT 1 FROM dbo.rol WHERE nombre = 'Recepcionista')
    INSERT INTO dbo.rol (nombre, descripcion) VALUES ('Recepcionista', 'Recepción');

DECLARE @hash VARCHAR(255) = '$2a$12$S.wec0WcfOIUaElzkDII1uHGR8mcV9GOeiXMv8GH3Qnq.iov4Ewnu';

IF NOT EXISTS (SELECT 1 FROM dbo.usuario WHERE nombre_usuario = 'doc.prueba')
    INSERT INTO dbo.usuario (nombre_usuario, password_hash, rol_id, email)
    VALUES ('doc.prueba', @hash, (SELECT id FROM dbo.rol WHERE nombre = 'Odontologo'), 'doc.prueba@example.test');
IF NOT EXISTS (SELECT 1 FROM dbo.usuario WHERE nombre_usuario = 'asis.prueba')
    INSERT INTO dbo.usuario (nombre_usuario, password_hash, rol_id, email)
    VALUES ('asis.prueba', @hash, (SELECT id FROM dbo.rol WHERE nombre = 'Asistente'), 'asis.prueba@example.test');
IF NOT EXISTS (SELECT 1 FROM dbo.usuario WHERE nombre_usuario = 'recep.prueba')
    INSERT INTO dbo.usuario (nombre_usuario, password_hash, rol_id, email)
    VALUES ('recep.prueba', @hash, (SELECT id FROM dbo.rol WHERE nombre = 'Recepcionista'), 'recep.prueba@example.test');

-- DPI y correo ficticios para el paciente de prueba Rolando (verificación pública).
-- Solo si los tiene vacíos y nadie más usa ese DPI (índice único UX_paciente_dpi).
DECLARE @dpi VARCHAR(20) = '9999000000101';
IF NOT EXISTS (SELECT 1 FROM dbo.paciente WHERE dpi = @dpi)
    UPDATE TOP (1) dbo.paciente
       SET dpi = @dpi
     WHERE nombre LIKE 'Rolando%' AND (dpi IS NULL OR dpi = '');
UPDATE dbo.paciente
   SET email = 'rolando.prueba@example.test'
 WHERE dpi = @dpi AND (email IS NULL OR email = '');

-- Medicamentos de prueba, solo si el catálogo está vacío
IF NOT EXISTS (SELECT 1 FROM dbo.medicamento_catalogo)
    INSERT INTO dbo.medicamento_catalogo (nombre_generico, nombre_comercial)
    VALUES ('Ibuprofeno', 'Advil'), ('Amoxicilina', NULL);

COMMIT TRANSACTION;

SELECT u.nombre_usuario, r.nombre AS rol FROM dbo.usuario u JOIN dbo.rol r ON r.id = u.rol_id
WHERE u.nombre_usuario IN ('doc.prueba','asis.prueba','recep.prueba');
SELECT id, nombre, apellido, dpi FROM dbo.paciente WHERE dpi = @dpi;
GO
SET NOEXEC OFF;
