-- Reportes de gerencia (P16): presupuestos.
--   1) Presupuestos activos CREADOS en el mes de Guatemala, por estado, con lo cobrado
--      de ellos. No existen fechas de presentación ni de aprobación: el corte es la
--      creación (fecha_creacion = GETDATE() del servidor, UTC en Azure).
--   2) A hoy: líneas de presupuestos aprobados que no tienen ningún abono confirmado,
--      por doctor. No se usa estatus_detalle_id: anular un pago no devuelve la línea a
--      Pendiente y el estatus se puede cambiar a mano. Mismo join de doctor que Honorarios.
CREATE OR ALTER PROCEDURE dbo.sp_gerencia_presupuestos
    @anio INT,
    @mes  INT
AS
BEGIN
    SET NOCOUNT ON;

    DECLARE @desde_utc DATETIME = DATEADD(HOUR, 6, CAST(DATEFROMPARTS(@anio, @mes, 1) AS DATETIME));
    DECLARE @hasta_utc DATETIME = DATEADD(MONTH, 1, @desde_utc);

    -- 1) Por estado
    WITH cobrado AS (
        SELECT pg.plan_id, SUM(pg.monto) AS cobrado
        FROM dbo.pago pg
        WHERE pg.estado_pago_id = 1 AND pg.plan_id IS NOT NULL
        GROUP BY pg.plan_id
    )
    SELECT
        ce.id                             AS EstatusPlanId,
        ce.nombre                         AS Estatus,
        COUNT(*)                          AS Cantidad,
        ISNULL(SUM(pt.total_final), 0)    AS Total,
        ISNULL(SUM(c.cobrado), 0)         AS Cobrado
    FROM dbo.plan_tratamiento pt
    INNER JOIN dbo.cat_estatus_plan ce ON ce.id = pt.estatus_plan_id
    LEFT JOIN cobrado c                ON c.plan_id = pt.id
    WHERE pt.activo = 1
      AND pt.fecha_creacion >= @desde_utc
      AND pt.fecha_creacion <  @hasta_utc
    GROUP BY ce.id, ce.nombre
    ORDER BY ce.id;

    -- 2) Aprobado sin abonos, a hoy, por doctor
    SELECT
        o.id                                                        AS OdontologoId,
        ISNULL(o.nombre + ' ' + ISNULL(o.apellido, ''), 'Sin doctor asignado') AS Odontologo,
        COUNT(*)                                                    AS Lineas,
        ISNULL(SUM(pd.subtotal_final), 0)                           AS Monto
    FROM dbo.plan_detalle pd
    INNER JOIN dbo.plan_tratamiento pt ON pt.id = pd.plan_tratamiento_id
    LEFT JOIN dbo.odontologo o         ON o.usuario_id = pd.medico_asignado_id AND o.estado = 1
    WHERE pd.activo = 1
      AND ISNULL(pd.estatus_detalle_id, 1) <> 4   -- Cancelado
      AND pt.activo = 1
      AND pt.estatus_plan_id = 3              -- Aprobado
      AND NOT EXISTS (
            SELECT 1
            FROM dbo.pago_aplicacion pa
            INNER JOIN dbo.pago pg ON pg.id = pa.pago_id
            WHERE pa.plan_detalle_id = pd.id AND pg.estado_pago_id = 1)
    GROUP BY o.id, o.nombre, o.apellido
    ORDER BY Monto DESC;
END
