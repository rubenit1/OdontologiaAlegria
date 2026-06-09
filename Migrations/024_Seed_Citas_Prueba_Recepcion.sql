-- Migración 024: Seed Citas de Prueba para Recepción
-- Fecha: 2026-06-08
-- Descripción: Inserta citas para el día de hoy (2026-06-08) en distintos estados y horarios
--              para poder interactuar con el tablero de recepción (GET /api/recepcion/hoy).
--              Pacientes: Adriana Tovar (35), RUBEN PEREZ (23), Adriana Figuero (25).
--              Odontólogos: Dr Juan Hidalgo (5), Aquiles Bailo (8).
--              Sede: Zona 10 (1), consultorios 1 y 2.
--              Ejecutar SOLO en ambiente de pruebas/desarrollo contra Azure SQL si se desea
--              poblar datos de demo; no afecta lógica de negocio.

BEGIN TRANSACTION;

-- Cita 1: Agendada – próxima a iniciar (09:00)
INSERT INTO dbo.cita (paciente_id, odontologo_id, sede_id, consultorio_id,
    fecha_hora_inicio, fecha_hora_fin, motivo_id, estado_id, notas)
VALUES (35, 5, 1, 1,
    '2026-06-08T09:00:00', '2026-06-08T09:45:00',
    1, 1, 'Primera visita del día – Adriana Tovar, consulta general.');

-- Cita 2: Confirmada – en horario de mañana (10:00)
INSERT INTO dbo.cita (paciente_id, odontologo_id, sede_id, consultorio_id,
    fecha_hora_inicio, fecha_hora_fin, motivo_id, estado_id, notas)
VALUES (23, 5, 1, 2,
    '2026-06-08T10:00:00', '2026-06-08T10:30:00',
    4, 2, 'Paciente refiere dolor molar inferior derecho – confirmada vía teléfono.');

-- Cita 3: Agendada – media mañana (11:15)
INSERT INTO dbo.cita (paciente_id, odontologo_id, sede_id, consultorio_id,
    fecha_hora_inicio, fecha_hora_fin, motivo_id, estado_id, notas)
VALUES (25, 8, 1, 1,
    '2026-06-08T11:15:00', '2026-06-08T12:00:00',
    2, 1, 'Cirugía de extracción programada – Adriana Figuero.');

-- Cita 4: Finalizada – ya atendida (08:00)
INSERT INTO dbo.cita (paciente_id, odontologo_id, sede_id, consultorio_id,
    fecha_hora_inicio, fecha_hora_fin, motivo_id, estado_id, notas)
VALUES (23, 8, 1, 2,
    '2026-06-08T08:00:00', '2026-06-08T08:30:00',
    1, 3, 'Consulta matutina finalizada – revisión de tratamiento previo.');

-- Cita 5: Agendada – tarde (14:00)
INSERT INTO dbo.cita (paciente_id, odontologo_id, sede_id, consultorio_id,
    fecha_hora_inicio, fecha_hora_fin, motivo_id, estado_id, notas)
VALUES (35, 8, 1, 1,
    '2026-06-08T14:00:00', '2026-06-08T14:45:00',
    5, 1, 'Seguimiento post-tratamiento periodontal.');

-- Cita 6: Reagendada – tarde (15:30)
INSERT INTO dbo.cita (paciente_id, odontologo_id, sede_id, consultorio_id,
    fecha_hora_inicio, fecha_hora_fin, motivo_id, estado_id, notas)
VALUES (25, 5, 1, 2,
    '2026-06-08T15:30:00', '2026-06-08T16:00:00',
    7, 5, 'Estudio radiográfico reprogramado desde la semana pasada.');

-- Cita 7: Cancelada – no debe aparecer en el tablero (estado_id=4 excluido por la vista)
INSERT INTO dbo.cita (paciente_id, odontologo_id, sede_id, consultorio_id,
    fecha_hora_inicio, fecha_hora_fin, motivo_id, estado_id, notas)
VALUES (23, 5, 1, 1,
    '2026-06-08T13:00:00', '2026-06-08T13:30:00',
    3, 4, 'Emergencia cancelada – paciente no se presentó.');

COMMIT;
-- ROLLBACK; ← descomentar si algo falla durante la ejecución
