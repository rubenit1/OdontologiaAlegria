-- Reporte de Honorarios: filas crudas del día por sede (el cálculo se hace en C#,
-- HonorariosCalculator). Tres result sets:
--   1) abonos del día a líneas del presupuesto, con la regla de comisión de la línea
--      (congelada en V4; si la línea es anterior, la del catálogo vigente)
--   2) ajustes de comisión del día (laboratorio, envíos…) registrados en líneas
--   3) parte de cada pago del día que no se aplicó a ninguna línea (pago general o
--      reparto menor al monto): es de la clínica, pero cuenta en lo cobrado y en caja
CREATE OR ALTER PROCEDURE dbo.sp_honorarios_reporte
    @sede_id INT,
    @fecha DATE
AS
BEGIN
    SET NOCOUNT ON;

    -- fecha_pago se guarda con GETDATE() del servidor (Azure SQL = UTC). El día del
    -- corte es el de Guatemala (UTC-6 todo el año): rango en UTC, sargable.
    DECLARE @desde_utc DATETIME = DATEADD(HOUR, 6, CAST(@fecha AS DATETIME));
    DECLARE @hasta_utc DATETIME = DATEADD(DAY, 1, @desde_utc);

    -- 1) Abonos
    SELECT
        pa.pago_id                                   AS PagoId,
        pd.id                                        AS PlanDetalleId,
        p.nombre + ' ' + ISNULL(p.apellido,'')       AS PacienteNombre,
        tc.nombre                                    AS TratamientoNombre,
        ISNULL(pd.cantidad, 1)                       AS Cantidad,
        pd.subtotal_final                            AS Valor,
        pa.monto_aplicado                            AS Abono,
        -- lo abonado a esta línea en pagos anteriores: el honorario se paga completo en el primero
        ISNULL((SELECT SUM(pa2.monto_aplicado)
                FROM dbo.pago_aplicacion pa2
                INNER JOIN dbo.pago pg2 ON pg2.id = pa2.pago_id
                WHERE pa2.plan_detalle_id = pa.plan_detalle_id
                  AND pg2.estado_pago_id = 1
                  AND pg2.id < pg.id), 0)            AS PagadoPrevio,
        CAST(CASE WHEN ISNULL(pd.descuento_porcentaje,0) > 0 OR ISNULL(pd.descuento_monto,0) > 0
                  THEN 1 ELSE 0 END AS BIT)          AS TieneDescuento,
        pg.metodo_pago_id                            AS MetodoPagoId,
        mp.nombre                                    AS MetodoPago,
        ISNULL(mp.RequiereFactura, 0)                AS RequiereFactura,   -- V6
        ISNULL(mp.EsEfectivo, 0)                     AS EsEfectivo,
        o.id                                         AS OdontologoId,
        o.nombre + ' ' + ISNULL(o.apellido,'')       AS OdontologoNombre,
        -- regla del tratamiento (congelada en la línea, o del catálogo)
        -- la regla se toma COMPLETA de la línea (si se congeló) o del catálogo, nunca mezclada
        CASE WHEN pd.TipoComision IS NOT NULL THEN pd.BaseHonorario ELSE tc.BaseHonorario END AS BaseHonorario,
        COALESCE(pd.TipoComision, tc.TipoComision, 'PORCENTAJE')                             AS TipoComision,
        CASE WHEN pd.TipoComision IS NOT NULL THEN pd.MontoDoctor  ELSE tc.MontoDoctor  END AS TxMontoDoctor,
        CASE WHEN pd.TipoComision IS NOT NULL THEN pd.MontoClinica ELSE tc.MontoClinica END AS TxMontoClinica,
        -- regla del doctor (congelada en la línea, o la config vigente)
        COALESCE(pd.ModeloComision, c.Modelo, 'ESTANDAR')                                                      AS Modelo,
        CASE WHEN pd.ModeloComision IS NOT NULL THEN pd.PorcentajeDoctor      ELSE c.PorcentajeDoctor      END AS PorcentajeDoctor,
        CASE WHEN pd.ModeloComision IS NOT NULL THEN pd.ReferenteOdontologoId ELSE c.ReferenteOdontologoId END AS ReferenteOdontologoId,
        r.nombre + ' ' + ISNULL(r.apellido,'')                                                                 AS ReferenteNombre,
        CASE WHEN pd.ModeloComision IS NOT NULL THEN pd.PorcentajeReferente   ELSE c.PorcentajeReferente   END AS PorcentajeReferente
    FROM dbo.pago pg
    INNER JOIN dbo.pago_aplicacion pa ON pa.pago_id = pg.id
    INNER JOIN dbo.plan_detalle pd    ON pd.id = pa.plan_detalle_id
    INNER JOIN dbo.paciente p         ON p.id = pg.paciente_id
    LEFT JOIN dbo.tratamiento_catalogo tc ON tc.id = pd.tratamiento_catalogo_id
    LEFT JOIN dbo.metodo_pago mp      ON mp.id = pg.metodo_pago_id
    LEFT JOIN dbo.odontologo o        ON o.usuario_id = pd.medico_asignado_id AND o.estado = 1
    LEFT JOIN dbo.OdontologoLiquidacion c ON c.OdontologoId = o.id AND c.Estado = 1
    LEFT JOIN dbo.odontologo r        ON r.id = CASE WHEN pd.ModeloComision IS NOT NULL THEN pd.ReferenteOdontologoId ELSE c.ReferenteOdontologoId END
    WHERE pg.estado_pago_id = 1                       -- Confirmado
      AND pg.SedeId = @sede_id
      AND pg.fecha_pago >= @desde_utc
      AND pg.fecha_pago <  @hasta_utc
    ORDER BY o.nombre, pa.pago_id;

    -- 2) Ajustes de comisión del día
    SELECT
        a.Id                                         AS AjusteId,
        pd.id                                        AS PlanDetalleId,
        p.nombre + ' ' + ISNULL(p.apellido,'')       AS PacienteNombre,
        tc.nombre                                    AS TratamientoNombre,
        ac.Nombre                                    AS AjusteNombre,
        ac.Aplicacion                                AS Aplicacion,
        a.Monto                                      AS Monto,
        a.Observacion                                AS Observacion,
        o.id                                         AS OdontologoId,
        o.nombre + ' ' + ISNULL(o.apellido,'')       AS OdontologoNombre,
        COALESCE(pd.ModeloComision, c.Modelo, 'ESTANDAR')                                                      AS Modelo,
        CASE WHEN pd.ModeloComision IS NOT NULL THEN pd.PorcentajeDoctor      ELSE c.PorcentajeDoctor      END AS PorcentajeDoctor,
        CASE WHEN pd.ModeloComision IS NOT NULL THEN pd.ReferenteOdontologoId ELSE c.ReferenteOdontologoId END AS ReferenteOdontologoId,
        r.nombre + ' ' + ISNULL(r.apellido,'')                                                                 AS ReferenteNombre,
        CASE WHEN pd.ModeloComision IS NOT NULL THEN pd.PorcentajeReferente   ELSE c.PorcentajeReferente   END AS PorcentajeReferente
    FROM dbo.PlanDetalleAjuste a
    INNER JOIN dbo.AjusteComision ac   ON ac.Id = a.AjusteComisionId
    INNER JOIN dbo.plan_detalle pd     ON pd.id = a.PlanDetalleId
    INNER JOIN dbo.plan_tratamiento pt ON pt.id = pd.plan_tratamiento_id
    INNER JOIN dbo.paciente p          ON p.id = pt.paciente_id
    LEFT JOIN dbo.tratamiento_catalogo tc ON tc.id = pd.tratamiento_catalogo_id
    LEFT JOIN dbo.odontologo o         ON o.usuario_id = pd.medico_asignado_id AND o.estado = 1
    LEFT JOIN dbo.OdontologoLiquidacion c ON c.OdontologoId = o.id AND c.Estado = 1
    LEFT JOIN dbo.odontologo r         ON r.id = CASE WHEN pd.ModeloComision IS NOT NULL THEN pd.ReferenteOdontologoId ELSE c.ReferenteOdontologoId END
    WHERE a.Estado = 1
      AND a.SedeId = @sede_id
      AND a.Fecha = @fecha
    ORDER BY o.nombre, a.Id;

    -- 3) Cobrado sin aplicar a líneas
    SELECT
        pg.id                                        AS PagoId,
        p.nombre + ' ' + ISNULL(p.apellido,'')       AS PacienteNombre,
        mp.nombre                                    AS MetodoPago,
        ISNULL(mp.EsEfectivo, 0)                     AS EsEfectivo,
        pg.monto - ISNULL(ap.aplicado, 0)            AS Monto
    FROM dbo.pago pg
    INNER JOIN dbo.paciente p     ON p.id = pg.paciente_id
    LEFT JOIN dbo.metodo_pago mp  ON mp.id = pg.metodo_pago_id
    OUTER APPLY (SELECT SUM(pa.monto_aplicado) AS aplicado
                 FROM dbo.pago_aplicacion pa WHERE pa.pago_id = pg.id) ap
    WHERE pg.estado_pago_id = 1
      AND pg.SedeId = @sede_id
      AND pg.fecha_pago >= @desde_utc
      AND pg.fecha_pago <  @hasta_utc
      AND pg.monto - ISNULL(ap.aplicado, 0) > 0
    ORDER BY pg.id;
END
