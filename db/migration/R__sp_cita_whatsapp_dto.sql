CREATE OR ALTER PROCEDURE dbo.sp_cita_whatsapp_dto
    @cita_id int
as
begin
    set nocount on;

    select
        p.nombre                  as paciente_nombre,
        p.telefono                as paciente_telefono,
        '502'                     as paciente_pais_codigo,   -- si ya lo guardas, usa esa columna
        o.nombre                  as odontologo_nombre,
        cast(c.fecha_hora_inicio as datetime) as fecha_hora,             -- si tienes fecha/hora separadas, combínalas aquí
        s.nombre                  as sede_nombre,
        s.direccion               as sede_ubicacion
    from cita c
    join paciente   p on p.id = c.paciente_id
    join odontologo o on o.id = c.odontologo_id
    join sede       s on s.id = c.sede_id
    where c.id = @cita_id;
end
