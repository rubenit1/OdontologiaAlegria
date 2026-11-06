CREATE OR ALTER PROCEDURE [dbo].[sp_recalcular_plan]
    @plan_id INT
AS
BEGIN
    SET NOCOUNT ON;
    
    UPDATE T
    SET 
        total_bruto = (SELECT ISNULL(SUM(precio_unitario_base * cantidad), 0) 
                       FROM plan_detalle WHERE plan_tratamiento_id = @plan_id AND activo = 1),
                       
        total_final = (SELECT ISNULL(SUM(subtotal_final), 0) 
                       FROM plan_detalle WHERE plan_tratamiento_id = @plan_id AND activo = 1),
                       
        total_descuento = (SELECT ISNULL(SUM((precio_unitario_base * cantidad) - subtotal_final), 0) 
                           FROM plan_detalle WHERE plan_tratamiento_id = @plan_id AND activo = 1)
    FROM plan_tratamiento T
    WHERE T.id = @plan_id;
END
