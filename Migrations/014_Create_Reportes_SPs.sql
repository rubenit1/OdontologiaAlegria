-- Migración 014: Stored Procedures para Reportes de Negocio
-- Fecha: 2026-06-04

BEGIN TRANSACTION;

-- SP 1: Citas por mes (últimos 24 meses)
CREATE OR ALTER PROCEDURE dbo.sp_reporte_citas_por_mes
AS
BEGIN
    SET NOCOUNT ON;
    SELECT
        YEAR(c.fecha_Hora_Inicio)  AS anio,
        MONTH(c.fecha_Hora_Inicio) AS mes,
        COUNT(*)                   AS total,
        SUM(CASE WHEN c.estado_Id = 3 THEN 1 ELSE 0 END) AS finalizadas,
        SUM(CASE WHEN c.estado_Id = 4 THEN 1 ELSE 0 END) AS canceladas,
        SUM(CASE WHEN c.estado_Id IN (1,2) THEN 1 ELSE 0 END) AS pendientes
    FROM cita c
    WHERE c.fecha_Hora_Inicio >= DATEADD(MONTH, -23,
          DATEFROMPARTS(YEAR(GETDATE()), MONTH(GETDATE()), 1))
    GROUP BY YEAR(c.fecha_Hora_Inicio), MONTH(c.fecha_Hora_Inicio)
    ORDER BY anio, mes;
END;
GO

-- SP 2: Tasa de cancelación por odontólogo
CREATE OR ALTER PROCEDURE dbo.sp_reporte_cancelaciones_odontologo
AS
BEGIN
    SET NOCOUNT ON;
    SELECT
        o.id                                   AS odontologo_id,
        o.nombre + ' ' + o.apellido            AS odontologo_nombre,
        COUNT(*)                               AS total_citas,
        SUM(CASE WHEN c.estado_Id = 4 THEN 1 ELSE 0 END) AS canceladas,
        CAST(
            SUM(CASE WHEN c.estado_Id = 4 THEN 1.0 ELSE 0 END)
            / NULLIF(COUNT(*), 0) * 100
        AS DECIMAL(5,2))                       AS tasa_cancelacion
    FROM cita c
    INNER JOIN odontologo o ON c.odontologo_Id = o.id
    GROUP BY o.id, o.nombre, o.apellido
    ORDER BY canceladas DESC;
END;
GO

-- SP 3: Motivos de cita más frecuentes (top 10)
CREATE OR ALTER PROCEDURE dbo.sp_reporte_motivos_frecuentes
AS
BEGIN
    SET NOCOUNT ON;
    SELECT TOP 10
        m.nombre  AS motivo,
        COUNT(*)  AS total
    FROM cita c
    INNER JOIN motivo_cita m ON c.motivo_Id = m.id
    GROUP BY m.nombre
    ORDER BY total DESC;
END;
GO

-- SP 4: Pacientes nuevos por mes (primera cita = paciente nuevo)
CREATE OR ALTER PROCEDURE dbo.sp_reporte_pacientes_nuevos
AS
BEGIN
    SET NOCOUNT ON;
    WITH primera_cita AS (
        SELECT
            paciente_Id,
            MIN(fecha_Hora_Inicio) AS primera_visita
        FROM cita
        GROUP BY paciente_Id
    )
    SELECT
        YEAR(primera_visita)  AS anio,
        MONTH(primera_visita) AS mes,
        COUNT(*)              AS pacientes_nuevos
    FROM primera_cita
    WHERE primera_visita >= DATEADD(MONTH, -23,
          DATEFROMPARTS(YEAR(GETDATE()), MONTH(GETDATE()), 1))
    GROUP BY YEAR(primera_visita), MONTH(primera_visita)
    ORDER BY anio, mes;
END;
GO

COMMIT;
-- ROLLBACK; ← descomentar si algo falla durante la ejecución
