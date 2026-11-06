-- ============================================================
-- Ampliar sp_liquidacion_detalle: persistir PlanDetalleId + PagoId
-- ============================================================
CREATE OR ALTER PROCEDURE dbo.sp_liquidacion_detalle
    @opcion CHAR(1),
    @id INT = NULL,
    @liquidacion_id INT = NULL,
    @odontologo_id INT = NULL,
    @paciente_id INT = NULL,
    @paciente_nombre VARCHAR(255) = NULL,
    @tratamiento_id INT = NULL,
    @tratamiento_desc VARCHAR(255) = NULL,
    @valor DECIMAL(10,2) = NULL,
    @abono DECIMAL(10,2) = NULL,
    @metodo_pago_id INT = NULL,
    @requiere_factura BIT = 0,
    @monto_factura DECIMAL(10,2) = NULL,
    @base_honorario DECIMAL(10,2) = NULL,
    @monto_doctor DECIMAL(10,2) = NULL,
    @monto_clinica DECIMAL(10,2) = NULL,
    @comision_referente DECIMAL(10,2) = NULL,
    @es_manual BIT = 0,
    @plan_detalle_id INT = NULL,
    @pago_id INT = NULL
AS
BEGIN
    SET NOCOUNT ON;
    DECLARE @liq INT = @liquidacion_id;

    IF @opcion = 'C'
    BEGIN
        INSERT INTO dbo.LiquidacionDetalle
            (LiquidacionId, OdontologoId, PacienteId, PacienteNombre, TratamientoId, TratamientoDesc,
             Valor, Abono, Saldo, MetodoPagoId, RequiereFactura, MontoFactura, BaseHonorario,
             MontoDoctor, MontoClinica, ComisionReferente, EsManual, PlanDetalleId, PagoId)
        VALUES
            (@liquidacion_id, @odontologo_id, @paciente_id, @paciente_nombre, @tratamiento_id, @tratamiento_desc,
             @valor, @abono, ISNULL(@valor,0) - ISNULL(@abono,0), @metodo_pago_id, @requiere_factura, @monto_factura, @base_honorario,
             @monto_doctor, @monto_clinica, @comision_referente, @es_manual, @plan_detalle_id, @pago_id);
        DECLARE @newId INT = SCOPE_IDENTITY();
        EXEC dbo.sp_liquidacion_recalcular @liquidacion_id;
        SELECT 'Fila agregada.' AS Mensaje, 201 AS Codigo, @newId AS Id;
        RETURN;
    END

    IF @opcion = 'U'
    BEGIN
        SET @liq = (SELECT LiquidacionId FROM dbo.LiquidacionDetalle WHERE Id = @id);
        IF @liq IS NULL BEGIN SELECT 'Fila no encontrada.' AS Mensaje, 404 AS Codigo; RETURN; END
        UPDATE dbo.LiquidacionDetalle
           SET OdontologoId = @odontologo_id, PacienteId = @paciente_id, PacienteNombre = @paciente_nombre,
               TratamientoId = @tratamiento_id, TratamientoDesc = @tratamiento_desc,
               Valor = @valor, Abono = @abono, Saldo = ISNULL(@valor,0) - ISNULL(@abono,0),
               MetodoPagoId = @metodo_pago_id, RequiereFactura = @requiere_factura, MontoFactura = @monto_factura,
               BaseHonorario = @base_honorario, MontoDoctor = @monto_doctor, MontoClinica = @monto_clinica,
               ComisionReferente = @comision_referente, EsManual = @es_manual
         WHERE Id = @id;
        EXEC dbo.sp_liquidacion_recalcular @liq;
        SELECT 'Fila actualizada.' AS Mensaje, 200 AS Codigo;
        RETURN;
    END

    IF @opcion = 'D'
    BEGIN
        SET @liq = (SELECT LiquidacionId FROM dbo.LiquidacionDetalle WHERE Id = @id);
        DELETE FROM dbo.LiquidacionDetalle WHERE Id = @id;
        EXEC dbo.sp_liquidacion_recalcular @liq;
        SELECT 'Fila eliminada.' AS Mensaje, 204 AS Codigo;
        RETURN;
    END
END
