-- Reporte de Honorarios — filas crudas del día por sede (el cálculo se hace en C#)
CREATE OR ALTER PROCEDURE dbo.sp_honorarios_reporte
    @sede_id INT,
    @fecha DATE
AS
BEGIN
    SET NOCOUNT ON;
    SELECT
        pa.pago_id                                   AS PagoId,
        p.nombre + ' ' + ISNULL(p.apellido,'')       AS PacienteNombre,
        tc.id                                        AS TratamientoId,
        tc.nombre                                    AS TratamientoNombre,
        pd.subtotal_final                            AS Valor,
        pa.monto_aplicado                            AS Abono,
        -- lo ya abonado a esta línea en pagos anteriores (para prorratear el honorario sin perder centavos)
        ISNULL((SELECT SUM(pa2.monto_aplicado)
                FROM dbo.pago_aplicacion pa2
                INNER JOIN dbo.pago pg2 ON pg2.id = pa2.pago_id
                WHERE pa2.plan_detalle_id = pa.plan_detalle_id
                  AND pg2.estado_pago_id = 1
                  AND pg2.id < pg.id), 0)            AS PagadoPrevio,
        pg.metodo_pago_id                            AS MetodoPagoId,
        mp.nombre                                    AS MetodoPago,
        o.id                                         AS OdontologoId,
        o.nombre + ' ' + ISNULL(o.apellido,'')       AS OdontologoNombre,
        -- regla de comisión del tratamiento
        tc.precio                                    AS Precio,
        tc.BaseHonorario                             AS BaseHonorario,
        ISNULL(tc.TipoComision,'PORCENTAJE')         AS TipoComision,
        tc.MontoDoctor                               AS TxMontoDoctor,
        tc.MontoClinica                              AS TxMontoClinica,
        -- config del doctor
        ISNULL(c.Modelo,'ESTANDAR')                  AS Modelo,
        c.PorcentajeDoctor                           AS PorcentajeDoctor,
        c.ReferenteOdontologoId                      AS ReferenteOdontologoId,
        c.PorcentajeReferente                        AS PorcentajeReferente
    FROM dbo.pago pg
    INNER JOIN dbo.pago_aplicacion pa ON pa.pago_id = pg.id
    INNER JOIN dbo.plan_detalle pd    ON pd.id = pa.plan_detalle_id
    INNER JOIN dbo.paciente p         ON p.id = pg.paciente_id
    LEFT JOIN dbo.tratamiento_catalogo tc ON tc.id = pd.tratamiento_catalogo_id
    LEFT JOIN dbo.metodo_pago mp      ON mp.id = pg.metodo_pago_id
    LEFT JOIN dbo.odontologo o        ON o.usuario_id = pd.medico_asignado_id AND o.estado = 1
    LEFT JOIN dbo.OdontologoLiquidacion c ON c.OdontologoId = o.id AND c.Estado = 1
    WHERE pg.estado_pago_id = 1                       -- Confirmado
      AND pg.SedeId = @sede_id
      AND CAST(pg.fecha_pago AS DATE) = @fecha
    ORDER BY o.nombre, pa.pago_id;
END
