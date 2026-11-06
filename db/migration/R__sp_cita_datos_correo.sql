CREATE OR ALTER PROCEDURE dbo.sp_cita_datos_correo
  @cita_id INT
AS
BEGIN
  SET NOCOUNT ON;

  SELECT
      p.email                                AS PacienteEmail,
      CONCAT(p.nombre, ' ', p.apellido)      AS PacienteNombre,
      CAST(c.fecha_hora_inicio AS date)      AS Fecha,
      CAST(c.fecha_hora_inicio AS time)      AS HoraInicio,
      CAST(c.fecha_hora_fin    AS time)      AS HoraFin,
      CONCAT(o.nombre, ' ', o.apellido)      AS OdontologoNombre,
      s.nombre                                AS SedeNombre
  FROM dbo.cita c
  JOIN dbo.paciente   p ON p.id = c.paciente_id
  JOIN dbo.odontologo o ON o.id = c.odontologo_id
  JOIN dbo.sede       s ON s.id = c.sede_id
  WHERE c.id = @cita_id;
END
