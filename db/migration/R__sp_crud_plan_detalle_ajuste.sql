-- Ajustes de comisión aplicados a una línea del presupuesto (V4). Soft delete.
CREATE OR ALTER PROCEDURE dbo.sp_crud_plan_detalle_ajuste
    @opcion CHAR(1),                 -- C, R, D
    @id INT = NULL,
    @plan_detalle_id INT = NULL,
    @plan_tratamiento_id INT = NULL, -- R: todos los ajustes del presupuesto
    @ajuste_comision_id INT = NULL,
    @monto DECIMAL(10,2) = NULL,
    @fecha DATE = NULL,
    @sede_id INT = NULL,
    @observacion VARCHAR(255) = NULL,
    @usuario_id INT = NULL
AS
BEGIN
    SET NOCOUNT ON;

    IF @opcion = 'R'
    BEGIN
        SELECT a.Id, a.PlanDetalleId, a.AjusteComisionId, ac.Nombre AS AjusteNombre, ac.Aplicacion,
               a.Monto, a.Fecha, a.SedeId, s.nombre AS SedeNombre, a.Observacion
        FROM dbo.PlanDetalleAjuste a
        INNER JOIN dbo.AjusteComision ac ON ac.Id = a.AjusteComisionId
        INNER JOIN dbo.plan_detalle pd   ON pd.id = a.PlanDetalleId
        LEFT  JOIN dbo.sede s            ON s.id = a.SedeId
        WHERE a.Estado = 1
          AND (@plan_detalle_id IS NULL OR a.PlanDetalleId = @plan_detalle_id)
          AND (@plan_tratamiento_id IS NULL OR pd.plan_tratamiento_id = @plan_tratamiento_id)
        ORDER BY a.Fecha DESC, a.Id DESC;
        RETURN;
    END

    IF @opcion = 'C'
    BEGIN
        IF NOT EXISTS (SELECT 1 FROM dbo.plan_detalle WHERE id = @plan_detalle_id AND activo = 1)
        BEGIN SELECT 'La línea del presupuesto no existe.' AS Mensaje, 404 AS Codigo; RETURN; END

        IF NOT EXISTS (SELECT 1 FROM dbo.AjusteComision WHERE Id = @ajuste_comision_id AND Estado = 1)
        BEGIN SELECT 'El tipo de ajuste no existe.' AS Mensaje, 404 AS Codigo; RETURN; END

        IF ISNULL(@monto, 0) <= 0 OR @fecha IS NULL OR @sede_id IS NULL
        BEGIN SELECT 'monto (mayor a 0), fecha y sede son obligatorios.' AS Mensaje, 400 AS Codigo; RETURN; END

        INSERT INTO dbo.PlanDetalleAjuste
            (PlanDetalleId, AjusteComisionId, Monto, Fecha, SedeId, Observacion, UsuarioId)
        VALUES
            (@plan_detalle_id, @ajuste_comision_id, @monto, @fecha, @sede_id, @observacion, @usuario_id);
        SELECT 'Ajuste registrado.' AS Mensaje, 201 AS Codigo, CAST(SCOPE_IDENTITY() AS INT) AS Id;
        RETURN;
    END

    IF @opcion = 'D'
    BEGIN
        IF NOT EXISTS (SELECT 1 FROM dbo.PlanDetalleAjuste WHERE Id = @id AND Estado = 1)
        BEGIN SELECT 'El ajuste no existe.' AS Mensaje, 404 AS Codigo; RETURN; END

        UPDATE dbo.PlanDetalleAjuste SET Estado = 0 WHERE Id = @id;
        SELECT 'Ajuste anulado.' AS Mensaje, 200 AS Codigo;
        RETURN;
    END

    SELECT 'Opción no válida.' AS Mensaje, 400 AS Codigo;
END
