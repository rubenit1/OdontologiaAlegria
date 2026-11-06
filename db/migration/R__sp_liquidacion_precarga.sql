-- ============================================================
-- Precarga: citas del día por sede con su odontólogo (sugerencias)
-- ============================================================
CREATE OR ALTER PROCEDURE dbo.sp_liquidacion_precarga
    @sede_id INT,
    @fecha DATE
AS
BEGIN
    SET NOCOUNT ON;
    SELECT c.id AS CitaId,
           c.paciente_id AS PacienteId,
           p.nombre + ' ' + ISNULL(p.apellido,'') AS PacienteNombre,
           c.odontologo_id AS OdontologoId,
           o.nombre + ' ' + ISNULL(o.apellido,'') AS OdontologoNombre
    FROM dbo.cita c
    INNER JOIN dbo.paciente p ON p.id = c.paciente_id
    INNER JOIN dbo.odontologo o ON o.id = c.odontologo_id
    WHERE c.sede_id = @sede_id
      AND CAST(c.fecha_hora_inicio AS DATE) = @fecha
    ORDER BY o.nombre, c.fecha_hora_inicio;
END
