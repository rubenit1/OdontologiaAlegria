-- Recalcula totales de cabecera (efectivo = método 2)
CREATE OR ALTER PROCEDURE dbo.sp_liquidacion_recalcular
    @liquidacion_id INT
AS
BEGIN
    SET NOCOUNT ON;
    UPDATE c
       SET TotalGeneral = ISNULL(t.TotalValor,0),
           EfectivoEsperado = ISNULL(t.TotalEfectivo,0),
           Diferencia = CASE WHEN c.EfectivoContado IS NULL THEN NULL ELSE c.EfectivoContado - ISNULL(t.TotalEfectivo,0) END
    FROM dbo.LiquidacionCaja c
    OUTER APPLY (
        SELECT SUM(d.Valor) AS TotalValor,
               SUM(CASE WHEN d.MetodoPagoId = 2 THEN d.Abono ELSE 0 END) AS TotalEfectivo
        FROM dbo.LiquidacionDetalle d
        WHERE d.LiquidacionId = c.Id
    ) t
    WHERE c.Id = @liquidacion_id;
END
