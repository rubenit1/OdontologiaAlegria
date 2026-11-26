-- Reportes de gerencia (P16): ingresos del mes. Mismo filtro que Cierre de Caja
-- (pagos Confirmados, sin filtrar sede), para que el mes sea la suma exacta de sus días.
-- fecha_pago se guarda con GETDATE() del servidor (Azure SQL = UTC): el mes es el de
-- Guatemala (UTC-6 todo el año), rango en UTC y sargable.
-- Cuatro result sets: 1) serie de 12 meses  2) por método  3) por sede  4) por día
CREATE OR ALTER PROCEDURE dbo.sp_gerencia_ingresos
    @anio INT,
    @mes  INT
AS
BEGIN
    SET NOCOUNT ON;

    DECLARE @desde_utc DATETIME = DATEADD(HOUR, 6, CAST(DATEFROMPARTS(@anio, @mes, 1) AS DATETIME));
    DECLARE @hasta_utc DATETIME = DATEADD(MONTH, 1, @desde_utc);
    DECLARE @serie_desde_utc DATETIME = DATEADD(MONTH, -11, @desde_utc);

    -- 1) Serie de 12 meses (los meses sin pagos se rellenan con 0 en C#)
    SELECT
        YEAR(x.fecha_gt)   AS Anio,
        MONTH(x.fecha_gt)  AS Mes,
        SUM(x.monto)       AS Total,
        COUNT(*)           AS Cantidad
    FROM (
        SELECT DATEADD(HOUR, -6, pg.fecha_pago) AS fecha_gt, pg.monto
        FROM dbo.pago pg
        WHERE pg.estado_pago_id = 1
          AND pg.fecha_pago >= @serie_desde_utc
          AND pg.fecha_pago <  @hasta_utc
    ) x
    GROUP BY YEAR(x.fecha_gt), MONTH(x.fecha_gt)
    ORDER BY Anio, Mes;

    -- 2) Mes elegido por método de pago
    SELECT
        mp.id          AS MetodoPagoId,
        mp.nombre      AS MetodoPago,
        SUM(pg.monto)  AS Total,
        COUNT(*)       AS Cantidad
    FROM dbo.pago pg
    INNER JOIN dbo.metodo_pago mp ON mp.id = pg.metodo_pago_id
    WHERE pg.estado_pago_id = 1
      AND pg.fecha_pago >= @desde_utc
      AND pg.fecha_pago <  @hasta_utc
    GROUP BY mp.id, mp.nombre
    ORDER BY mp.nombre;

    -- 3) Mes elegido por sede (pago.SedeId no tiene llave foránea)
    SELECT
        pg.SedeId      AS SedeId,
        CASE WHEN pg.SedeId IS NULL THEN 'Sin sede'
             WHEN s.id IS NULL      THEN 'Sede desconocida'
             ELSE s.nombre END AS Sede,
        SUM(pg.monto)  AS Total,
        COUNT(*)       AS Cantidad
    FROM dbo.pago pg
    LEFT JOIN dbo.sede s ON s.id = pg.SedeId
    WHERE pg.estado_pago_id = 1
      AND pg.fecha_pago >= @desde_utc
      AND pg.fecha_pago <  @hasta_utc
    GROUP BY pg.SedeId, s.id, s.nombre
    ORDER BY Sede;

    -- 4) Mes elegido por día de Guatemala
    SELECT
        CAST(DATEADD(HOUR, -6, pg.fecha_pago) AS DATE) AS Dia,
        SUM(pg.monto)  AS Total,
        COUNT(*)       AS Cantidad
    FROM dbo.pago pg
    WHERE pg.estado_pago_id = 1
      AND pg.fecha_pago >= @desde_utc
      AND pg.fecha_pago <  @hasta_utc
    GROUP BY CAST(DATEADD(HOUR, -6, pg.fecha_pago) AS DATE)
    ORDER BY Dia;
END
