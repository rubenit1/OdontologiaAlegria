-- ============================================================
-- Aplicar / revertir pago contra una línea del presupuesto
-- ============================================================
CREATE OR ALTER PROCEDURE dbo.sp_liquidacion_aplicar_pago
    @opcion CHAR(1),                 -- C, D
    @plan_detalle_id INT,
    @plan_id INT = NULL,
    @paciente_id INT = NULL,
    @metodo_pago_id INT = NULL,
    @abono DECIMAL(10,2) = NULL,
    @usuario_id INT = NULL,
    @pago_id INT = NULL
AS
BEGIN
    SET NOCOUNT ON;

    IF @opcion = 'C'
    BEGIN
        BEGIN TRY
            BEGIN TRANSACTION;
            DECLARE @nuevoPago INT;
            INSERT INTO dbo.pago
                (paciente_id, plan_id, metodo_pago_id, estado_pago_id, monto, fecha_pago, registrado_por_usuario_id)
            VALUES (@paciente_id, @plan_id, @metodo_pago_id, 1, @abono, GETDATE(), @usuario_id);
            SET @nuevoPago = SCOPE_IDENTITY();

            INSERT INTO dbo.pago_aplicacion (pago_id, plan_detalle_id, monto_aplicado)
            VALUES (@nuevoPago, @plan_detalle_id, @abono);

            UPDATE dbo.plan_detalle SET estatus_detalle_id = 3 WHERE id = @plan_detalle_id; -- Realizado

            COMMIT;
            SELECT 'Pago aplicado.' AS Mensaje, 201 AS Codigo, @nuevoPago AS PagoId;
        END TRY
        BEGIN CATCH
            IF @@TRANCOUNT > 0 ROLLBACK;
            SELECT 'Error al aplicar pago: ' + ERROR_MESSAGE() AS Mensaje, 500 AS Codigo;
        END CATCH
        RETURN;
    END

    IF @opcion = 'D'
    BEGIN
        BEGIN TRY
            BEGIN TRANSACTION;
            DELETE FROM dbo.pago_aplicacion WHERE pago_id = @pago_id;
            DELETE FROM dbo.pago WHERE id = @pago_id;
            UPDATE dbo.plan_detalle SET estatus_detalle_id = 1 WHERE id = @plan_detalle_id; -- vuelve a Pendiente
            COMMIT;
            SELECT 'Pago revertido.' AS Mensaje, 200 AS Codigo;
        END TRY
        BEGIN CATCH
            IF @@TRANCOUNT > 0 ROLLBACK;
            SELECT 'Error al revertir: ' + ERROR_MESSAGE() AS Mensaje, 500 AS Codigo;
        END CATCH
        RETURN;
    END
END
