-- =====================================================================
-- CATÁLOGOS BASE PARA LA BD LOCAL DE DOCKER (nunca Azure).
-- Producción tiene sus catálogos reales; esto es para poder operar en local.
-- IDs fijos donde el código los usa:
--   estado_cita 1 Agendado, 2 Confirmada, 3 Finalizada, 4 Cancelada (sp_crud_cita, reportes)
--   motivo_cita 3 = Emergencia (sp_crud_cita @ID_MOTIVO_EMERGENCIA)
-- Idempotente: solo inserta si la tabla está vacía.
--   sqlcmd -S tcp:localhost,14333 -U sa -P '<sa local>' -C -d DBOdontologia -i db/seed-local/seed_catalogos_local.sql
-- =====================================================================
SET NOCOUNT ON;
SET XACT_ABORT ON;
BEGIN TRANSACTION;

IF NOT EXISTS (SELECT 1 FROM dbo.estado_cita)
BEGIN
    SET IDENTITY_INSERT dbo.estado_cita ON;
    INSERT INTO dbo.estado_cita (id, nombre) VALUES (1,'Agendado'),(2,'Confirmada'),(3,'Finalizada'),(4,'Cancelada');
    SET IDENTITY_INSERT dbo.estado_cita OFF;
END

IF NOT EXISTS (SELECT 1 FROM dbo.motivo_cita)
BEGIN
    SET IDENTITY_INSERT dbo.motivo_cita ON;
    INSERT INTO dbo.motivo_cita (id, nombre) VALUES
      (1,'Consulta general'),(2,'Limpieza'),(3,'Emergencia'),(4,'Control / Seguimiento'),
      (5,'Ortodoncia'),(6,'Endodoncia (TCR)'),(7,'Cirugía'),(8,'Estética / Blanqueamiento');
    SET IDENTITY_INSERT dbo.motivo_cita OFF;
END

-- Dos consultorios por sede activa
IF NOT EXISTS (SELECT 1 FROM dbo.consultorio)
    INSERT INTO dbo.consultorio (sede_id, nombre)
    SELECT s.id, v.n FROM dbo.sede s CROSS JOIN (VALUES ('Consultorio 1'),('Consultorio 2')) v(n) WHERE s.estado = 1;

-- Todos los doctores atienden en todas las sedes
INSERT INTO dbo.odontologo_sede (odontologo_id, sede_id, estado)
SELECT o.id, s.id, 1 FROM dbo.odontologo o CROSS JOIN dbo.sede s
WHERE o.estado = 1 AND s.estado = 1
  AND NOT EXISTS (SELECT 1 FROM dbo.odontologo_sede x WHERE x.odontologo_id = o.id AND x.sede_id = s.id);

IF NOT EXISTS (SELECT 1 FROM dbo.canal_confirmacion)
    INSERT INTO dbo.canal_confirmacion (nombre) VALUES ('Llamada'),('WhatsApp'),('SMS'),('Correo'),('Presencial');
IF NOT EXISTS (SELECT 1 FROM dbo.resultado_confirmacion)
    INSERT INTO dbo.resultado_confirmacion (nombre) VALUES ('Confirmó'),('Canceló'),('No contestó'),('Pidió reprogramar');
IF NOT EXISTS (SELECT 1 FROM dbo.especialidad)
    INSERT INTO dbo.especialidad (nombre) VALUES ('Odontología general'),('Ortodoncia'),('Endodoncia'),('Cirugía oral'),('Periodoncia'),('Odontopediatría'),('Rehabilitación oral');
IF NOT EXISTS (SELECT 1 FROM dbo.estado_civil)
    INSERT INTO dbo.estado_civil (nombre) VALUES ('Soltero(a)'),('Casado(a)'),('Unido(a)'),('Divorciado(a)'),('Viudo(a)');
IF NOT EXISTS (SELECT 1 FROM dbo.tipo_sangre)
    INSERT INTO dbo.tipo_sangre (nombre) VALUES ('O+'),('O-'),('A+'),('A-'),('B+'),('B-'),('AB+'),('AB-');
IF NOT EXISTS (SELECT 1 FROM dbo.origen_paciente)
    INSERT INTO dbo.origen_paciente (nombre) VALUES ('Referido por paciente'),('Facebook'),('Instagram'),('TikTok'),('Google'),('Rótulo / pasó por la clínica'),('Radio / TV'),('Otro');

-- Piezas dentales permanentes (FDI 11-48)
IF NOT EXISTS (SELECT 1 FROM dbo.pieza_dental)
    INSERT INTO dbo.pieza_dental (codigo_fdi, nombre, cuadrante)
    SELECT CAST(q.c * 10 + p.n AS VARCHAR(10)),
           CASE p.n WHEN 1 THEN 'Incisivo central' WHEN 2 THEN 'Incisivo lateral' WHEN 3 THEN 'Canino'
                    WHEN 4 THEN 'Primer premolar' WHEN 5 THEN 'Segundo premolar' WHEN 6 THEN 'Primer molar'
                    WHEN 7 THEN 'Segundo molar' ELSE 'Tercer molar' END,
           q.c
    FROM (VALUES (1),(2),(3),(4)) q(c) CROSS JOIN (VALUES (1),(2),(3),(4),(5),(6),(7),(8)) p(n)
    ORDER BY q.c, p.n;
IF NOT EXISTS (SELECT 1 FROM dbo.superficie_dental)
    INSERT INTO dbo.superficie_dental (nombre) VALUES ('Oclusal'),('Mesial'),('Distal'),('Vestibular'),('Lingual/Palatino');

COMMIT TRANSACTION;

SELECT 'estado_cita' t, COUNT(*) n FROM dbo.estado_cita UNION ALL SELECT 'motivo_cita', COUNT(*) FROM dbo.motivo_cita
UNION ALL SELECT 'consultorio', COUNT(*) FROM dbo.consultorio UNION ALL SELECT 'odontologo_sede', COUNT(*) FROM dbo.odontologo_sede
UNION ALL SELECT 'canal_confirmacion', COUNT(*) FROM dbo.canal_confirmacion UNION ALL SELECT 'resultado_confirmacion', COUNT(*) FROM dbo.resultado_confirmacion
UNION ALL SELECT 'especialidad', COUNT(*) FROM dbo.especialidad UNION ALL SELECT 'estado_civil', COUNT(*) FROM dbo.estado_civil
UNION ALL SELECT 'tipo_sangre', COUNT(*) FROM dbo.tipo_sangre UNION ALL SELECT 'origen_paciente', COUNT(*) FROM dbo.origen_paciente
UNION ALL SELECT 'pieza_dental', COUNT(*) FROM dbo.pieza_dental UNION ALL SELECT 'superficie_dental', COUNT(*) FROM dbo.superficie_dental;
