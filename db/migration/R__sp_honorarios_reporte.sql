-- Reporte de Honorarios — filas crudas del día por sede (el cálculo se hace en C#,
-- HonorariosCalculator). Dos result sets:
--   1) abonos del día a líneas del presupuesto, con la regla de comisión de la línea
--      (congelada en V4; si la línea es anterior, la del catálogo vigente)
--   2) ajustes de comisión del día (laboratorio, envíos…) registrados en líneas
CREATE OR ALTER PROCEDURE dbo.sp_honorarios_reporte
    @sede_id INT,
    @fecha DATE
AS
BEGIN
    SET NOCOUNT ON;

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
        CAST(CASE WHEN mp.nombre LIKE '%pos%' OR mp.nombre LIKE '%tarjeta%' OR mp.nombre LIKE '%visa%'
                  THEN 1 ELSE 0 END AS BIT)          AS RequiereFactura,
        CAST(CASE WHEN mp.nombre LIKE '%efectivo%' THEN 1 ELSE 0 END AS BIT) AS EsEfectivo,
        o.id                                         AS OdontologoId,
        o.nombre + ' ' + ISNULL(o.apellido,'')       AS OdontologoNombre,
        -- regla del tratamiento (congelada en la línea, o del catálogo)
        ISNULL(pd.BaseHonorario, tc.BaseHonorario)                   AS BaseHonorario,
        COALESCE(pd.TipoComision, tc.TipoComision, 'PORCENTAJE')     AS TipoComision,
        ISNULL(pd.MontoDoctor, tc.MontoDoctor)                       AS TxMontoDoctor,
        ISNULL(pd.MontoClinica, tc.MontoClinica)                     AS TxMontoClinica,
        -- regla del doctor (congelada en la línea, o la config vigente)
        COALESCE(pd.ModeloComision, c.Modelo, 'ESTANDAR')            AS Modelo,
        ISNULL(pd.PorcentajeDoctor, c.PorcentajeDoctor)              AS PorcentajeDoctor,
        ISNULL(pd.ReferenteOdontologoId, c.ReferenteOdontologoId)    AS ReferenteOdontologoId,
        r.nombre + ' ' + ISNULL(r.apellido,'')                       AS ReferenteNombre,
        ISNULL(pd.PorcentajeReferente, c.PorcentajeReferente)        AS PorcentajeReferente
    FROM dbo.pago pg
    INNER JOIN dbo.pago_aplicacion pa ON pa.pago_id = pg.id
    INNER JOIN dbo.plan_detalle pd    ON pd.id = pa.plan_detalle_id
    INNER JOIN dbo.paciente p         ON p.id = pg.paciente_id
    LEFT JOIN dbo.tratamiento_catalogo tc ON tc.id = pd.tratamiento_catalogo_id
    LEFT JOIN dbo.metodo_pago mp      ON mp.id = pg.metodo_pago_id
    LEFT JOIN dbo.odontologo o        ON o.usuario_id = pd.medico_asignado_id AND o.estado = 1
    LEFT JOIN dbo.OdontologoLiquidacion c ON c.OdontologoId = o.id AND c.Estado = 1
    LEFT JOIN dbo.odontologo r        ON r.id = ISNULL(pd.ReferenteOdontologoId, c.ReferenteOdontologoId)
    WHERE pg.estado_pago_id = 1                       -- Confirmado
      AND pg.SedeId = @sede_id
      -- fecha_pago se guarda con GETDATE() del servidor (Azure SQL = UTC); el día del corte es el de Guatemala
      AND CAST(pg.fecha_pago AT TIME ZONE 'UTC' AT TIME ZONE 'Central America Standard Time' AS DATE) = @fecha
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
        COALESCE(pd.ModeloComision, c.Modelo, 'ESTANDAR')            AS Modelo,
        ISNULL(pd.PorcentajeDoctor, c.PorcentajeDoctor)              AS PorcentajeDoctor,
        ISNULL(pd.ReferenteOdontologoId, c.ReferenteOdontologoId)    AS ReferenteOdontologoId,
        r.nombre + ' ' + ISNULL(r.apellido,'')                       AS ReferenteNombre,
        ISNULL(pd.PorcentajeReferente, c.PorcentajeReferente)        AS PorcentajeReferente
    FROM dbo.PlanDetalleAjuste a
    INNER JOIN dbo.AjusteComision ac   ON ac.Id = a.AjusteComisionId
    INNER JOIN dbo.plan_detalle pd     ON pd.id = a.PlanDetalleId
    INNER JOIN dbo.plan_tratamiento pt ON pt.id = pd.plan_tratamiento_id
    INNER JOIN dbo.paciente p          ON p.id = pt.paciente_id
    LEFT JOIN dbo.tratamiento_catalogo tc ON tc.id = pd.tratamiento_catalogo_id
    LEFT JOIN dbo.odontologo o         ON o.usuario_id = pd.medico_asignado_id AND o.estado = 1
    LEFT JOIN dbo.OdontologoLiquidacion c ON c.OdontologoId = o.id AND c.Estado = 1
    LEFT JOIN dbo.odontologo r         ON r.id = ISNULL(pd.ReferenteOdontologoId, c.ReferenteOdontologoId)
    WHERE a.Estado = 1
      AND a.SedeId = @sede_id
      AND a.Fecha = @fecha
    ORDER BY o.nombre, a.Id;
END
