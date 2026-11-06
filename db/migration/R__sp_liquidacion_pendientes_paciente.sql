CREATE OR ALTER PROCEDURE dbo.sp_liquidacion_pendientes_paciente
    @paciente_id INT
AS
BEGIN
    SET NOCOUNT ON;
    SELECT pd.id AS PlanDetalleId, pd.plan_tratamiento_id AS PlanTratamientoId,
           pd.tratamiento_catalogo_id AS TratamientoId, tc.nombre AS TratamientoNombre,
           pd.subtotal_final AS Precio, o.id AS OdontologoId,
           o.nombre + ' ' + ISNULL(o.apellido,'') AS OdontologoNombre, ed.nombre AS Estatus
    FROM dbo.plan_detalle pd
    INNER JOIN dbo.plan_tratamiento pt ON pt.id = pd.plan_tratamiento_id
    LEFT JOIN dbo.tratamiento_catalogo tc ON tc.id = pd.tratamiento_catalogo_id
    LEFT JOIN dbo.odontologo o ON o.usuario_id = pd.medico_asignado_id AND o.estado = 1
    LEFT JOIN dbo.cat_estatus_detalle ed ON ed.id = pd.estatus_detalle_id
    WHERE pt.paciente_id = @paciente_id AND pd.activo = 1 AND pt.activo = 1
      AND pd.estatus_detalle_id IN (1,2)
    ORDER BY pd.id;
END
