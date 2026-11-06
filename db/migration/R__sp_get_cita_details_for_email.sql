CREATE OR ALTER PROCEDURE dbo.sp_get_cita_details_for_email
    @cita_id INT
AS
BEGIN
    SET NOCOUNT ON;
    
    SELECT 
        p.email                                AS PacienteEmail,
        CONCAT(p.nombre, ' ', p.apellido)      AS PacienteNombre,
        CONVERT(date, c.fecha_hora_inicio)     AS Fecha,
        CONVERT(time(0), c.fecha_hora_inicio)  AS HoraInicio,
        CONVERT(time(0), c.fecha_hora_fin)     AS HoraFin,
        CONCAT(o.nombre, ' ', o.apellido)      AS OdontologoNombre,
        s.nombre                                AS SedeNombre
    FROM dbo.cita c
    JOIN dbo.paciente   p ON c.paciente_id   = p.id
    JOIN dbo.odontologo o ON c.odontologo_id = o.id
    JOIN dbo.sede       s ON c.sede_id       = s.id
    WHERE c.id = @cita_id
      AND p.email IS NOT NULL  -- 👈 AGREGAR ESTA VALIDACIÓN
      AND p.email <> '';       -- 👈 Y ESTA
END
