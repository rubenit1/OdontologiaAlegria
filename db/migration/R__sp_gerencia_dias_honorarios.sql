-- Reportes de gerencia (P16): qué (sede, día) del mes tienen algo que calcular en
-- Honorarios. El reporte "qué le queda a la clínica" llama a sp_honorarios_reporte por
-- cada uno y suma: así da lo mismo que Honorarios y Cierre de Caja, sin fórmula nueva.
--   1) (sede, día) con pagos confirmados (día de Guatemala; fecha_pago está en UTC)
--      o con ajustes de comisión (PlanDetalleAjuste.Fecha es fecha de calendario: SIN desfase)
--   2) lo cobrado en el mes sin sede: Honorarios no lo ve, se informa aparte
CREATE OR ALTER PROCEDURE dbo.sp_gerencia_dias_honorarios
    @anio INT,
    @mes  INT
AS
BEGIN
    SET NOCOUNT ON;

    DECLARE @mes_desde DATE = DATEFROMPARTS(@anio, @mes, 1);
    DECLARE @mes_hasta DATE = DATEADD(MONTH, 1, @mes_desde);
    DECLARE @desde_utc DATETIME = DATEADD(HOUR, 6, CAST(@mes_desde AS DATETIME));
    DECLARE @hasta_utc DATETIME = DATEADD(MONTH, 1, @desde_utc);

    SELECT pg.SedeId AS SedeId, CAST(DATEADD(HOUR, -6, pg.fecha_pago) AS DATE) AS Dia
    FROM dbo.pago pg
    WHERE pg.estado_pago_id = 1
      AND pg.SedeId IS NOT NULL
      AND pg.fecha_pago >= @desde_utc
      AND pg.fecha_pago <  @hasta_utc
    UNION
    SELECT a.SedeId, a.Fecha
    FROM dbo.PlanDetalleAjuste a
    WHERE a.Estado = 1
      AND a.SedeId IS NOT NULL
      AND a.Fecha >= @mes_desde
      AND a.Fecha <  @mes_hasta
    ORDER BY Dia, SedeId;

    SELECT ISNULL(SUM(pg.monto), 0) AS CobradoSinSede, COUNT(*) AS Cantidad
    FROM dbo.pago pg
    WHERE pg.estado_pago_id = 1
      AND pg.SedeId IS NULL
      AND pg.fecha_pago >= @desde_utc
      AND pg.fecha_pago <  @hasta_utc;
END
