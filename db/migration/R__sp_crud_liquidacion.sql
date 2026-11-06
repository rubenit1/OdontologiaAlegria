CREATE OR ALTER PROCEDURE dbo.sp_crud_liquidacion
    @opcion CHAR(1), @id INT = NULL, @sede_id INT = NULL, @fecha DATE = NULL,
    @efectivo_contado DECIMAL(10,2) = NULL, @observaciones NVARCHAR(MAX) = NULL, @usuario_id INT = NULL
AS
BEGIN
    SET NOCOUNT ON;
    IF @opcion = 'C'
    BEGIN
        IF @sede_id IS NULL OR @fecha IS NULL BEGIN SELECT 'Error: sede_id y fecha son obligatorios.' AS Mensaje, 400 AS Codigo; RETURN; END
        DECLARE @existeId INT = (SELECT Id FROM dbo.LiquidacionCaja WHERE SedeId=@sede_id AND Fecha=@fecha);
        IF @existeId IS NOT NULL BEGIN SELECT 'Liquidación existente.' AS Mensaje, 200 AS Codigo, @existeId AS Id; RETURN; END
        INSERT INTO dbo.LiquidacionCaja (SedeId, Fecha, UsuarioId) VALUES (@sede_id, @fecha, @usuario_id);
        SELECT 'Liquidación creada.' AS Mensaje, 201 AS Codigo, SCOPE_IDENTITY() AS Id; RETURN;
    END
    IF @opcion = 'R'
    BEGIN
        IF @id IS NULL AND @sede_id IS NOT NULL AND @fecha IS NOT NULL SET @id = (SELECT Id FROM dbo.LiquidacionCaja WHERE SedeId=@sede_id AND Fecha=@fecha);
        SELECT c.Id, c.SedeId, s.nombre AS SedeNombre, c.Fecha, c.Estado, c.TotalGeneral, c.EfectivoEsperado, c.EfectivoContado, c.Diferencia, c.Observaciones, c.UsuarioId, c.FechaCreacion, c.FechaCierre
        FROM dbo.LiquidacionCaja c LEFT JOIN dbo.sede s ON s.id=c.SedeId WHERE (@id IS NOT NULL AND c.Id=@id);
        SELECT d.Id, d.LiquidacionId, d.OdontologoId, o.nombre + ' ' + ISNULL(o.apellido,'') AS OdontologoNombre,
               d.PacienteId, d.PacienteNombre, d.TratamientoId, d.TratamientoDesc, d.Valor, d.Abono, d.Saldo,
               d.MetodoPagoId, mp.nombre AS MetodoPago, d.RequiereFactura, d.MontoFactura, d.BaseHonorario,
               d.MontoDoctor, d.MontoClinica, d.ComisionReferente, d.EsManual, d.PlanDetalleId, d.PagoId
        FROM dbo.LiquidacionDetalle d LEFT JOIN dbo.odontologo o ON o.id=d.OdontologoId
        LEFT JOIN dbo.metodo_pago mp ON mp.id=d.MetodoPagoId WHERE d.LiquidacionId=@id ORDER BY o.nombre, d.Id; RETURN;
    END
    IF @opcion = 'U'
    BEGIN
        IF NOT EXISTS (SELECT 1 FROM dbo.LiquidacionCaja WHERE Id=@id) BEGIN SELECT 'Liquidación no encontrada.' AS Mensaje, 404 AS Codigo; RETURN; END
        UPDATE dbo.LiquidacionCaja SET EfectivoContado=@efectivo_contado, Diferencia=ISNULL(@efectivo_contado,0)-EfectivoEsperado, Observaciones=@observaciones, Estado='CERRADA', FechaCierre=GETDATE() WHERE Id=@id;
        SELECT 'Caja cerrada.' AS Mensaje, 200 AS Codigo; RETURN;
    END
    IF @opcion = 'D'
    BEGIN
        DELETE FROM dbo.LiquidacionDetalle WHERE LiquidacionId=@id;
        DELETE FROM dbo.LiquidacionCaja WHERE Id=@id;
        SELECT 'Liquidación eliminada.' AS Mensaje, 204 AS Codigo; RETURN;
    END
END
