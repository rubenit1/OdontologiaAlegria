-- Reportes de gerencia (P16): pacientes con saldo por cobrar, a hoy.
-- MISMA definición que Estado de Cuenta (EstadoCuentaRepo.ObtenerAsync):
--   facturado = planes activos en estatus 3 (Aprobado) o 5 (Finalizado)
--   pagado    = TODOS los pagos Confirmados del paciente, tengan plan o no
-- Planes y pagos se agregan por separado: un join directo plan × pago duplica montos.
-- No se filtra paciente.estado: Estado de Cuenta tampoco.
-- UltimoPago y PlanMasAntiguo salen en UTC; los días sin abonar se calculan en C#
-- con el día de Guatemala.
CREATE OR ALTER PROCEDURE dbo.sp_gerencia_por_cobrar
AS
BEGIN
    SET NOCOUNT ON;

    WITH planes AS (
        SELECT pt.paciente_id,
               ISNULL(SUM(pt.total_final), 0) AS facturado,
               MIN(pt.fecha_creacion)         AS plan_mas_antiguo
        FROM dbo.plan_tratamiento pt
        WHERE pt.activo = 1
          AND pt.estatus_plan_id IN (3, 5)
        GROUP BY pt.paciente_id
    ),
    pagos AS (
        SELECT pg.paciente_id,
               SUM(pg.monto)      AS pagado,
               MAX(pg.fecha_pago) AS ultimo_pago
        FROM dbo.pago pg
        WHERE pg.estado_pago_id = 1
        GROUP BY pg.paciente_id
    )
    SELECT
        p.id                                         AS PacienteId,
        p.nombre + ' ' + ISNULL(p.apellido, '')      AS PacienteNombre,
        CAST(p.telefono AS VARCHAR(20))              AS Telefono,
        pl.facturado                                 AS Facturado,
        ISNULL(pa.pagado, 0)                         AS Pagado,
        pl.facturado - ISNULL(pa.pagado, 0)          AS Saldo,
        pa.ultimo_pago                               AS UltimoPago,
        pl.plan_mas_antiguo                          AS PlanMasAntiguo
    FROM planes pl
    INNER JOIN dbo.paciente p ON p.id = pl.paciente_id
    LEFT JOIN pagos pa        ON pa.paciente_id = pl.paciente_id
    WHERE pl.facturado - ISNULL(pa.pagado, 0) > 0
    ORDER BY Saldo DESC, PacienteNombre;
END
