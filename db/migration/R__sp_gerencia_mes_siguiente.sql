-- Reportes de gerencia (P16): citas ya agendadas del mes calendario siguiente al elegido.
-- cita.fecha_hora_inicio se guarda en hora local: sin desfase (igual que sp_reporte_citas_por_mes).
-- Estados 1 y 2 = citas vigentes todavía no atendidas ni canceladas.
CREATE OR ALTER PROCEDURE dbo.sp_gerencia_mes_siguiente
    @anio INT,
    @mes  INT
AS
BEGIN
    SET NOCOUNT ON;

    DECLARE @desde DATETIME = DATEADD(MONTH, 1, CAST(DATEFROMPARTS(@anio, @mes, 1) AS DATETIME));
    DECLARE @hasta DATETIME = DATEADD(MONTH, 1, @desde);

    SELECT COUNT(*) AS CitasAgendadas
    FROM dbo.cita c
    WHERE c.estado_id IN (1, 2)
      AND c.fecha_hora_inicio >= @desde
      AND c.fecha_hora_inicio <  @hasta;
END
