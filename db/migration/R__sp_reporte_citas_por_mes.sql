-- Migración 014: Stored Procedures para Reportes de Negocio
-- Fecha: 2026-06-04
-- Nota: CREATE/ALTER PROCEDURE debe ir en su propio batch (GO), no dentro de BEGIN TRAN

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
