-- ============================================================
-- ACTUALIZAR SP PARA LISTADO CON HISTORIAL DE USUARIOS (CORREGIDO)
-- ============================================================

CREATE OR ALTER PROCEDURE [dbo].[sp_listar_exploraciones_por_paciente]
    @paciente_id INT
AS
BEGIN
    SET NOCOUNT ON;

    SELECT 
        ec.*,
        p.nombre AS PacienteNombre,
        c.fecha_hora_inicio AS FechaCita,
        u.nombre_usuario AS CreadoPorUsuarioNombre,
        COALESCE(mm.Nombres, tm.nombre) AS TipoMordidaNombre
    FROM exploracion_clinica ec
    INNER JOIN paciente p ON ec.paciente_id = p.id
    LEFT JOIN cita c ON ec.cita_id = c.id
    LEFT JOIN usuario u ON ec.creado_por_usuario_id = u.id
    LEFT JOIN tipo_mordida tm ON ec.tipo_mordida_id = tm.id
    OUTER APPLY (SELECT STRING_AGG(t.nombre, ', ') WITHIN GROUP (ORDER BY ISNULL(t.Orden, 999), t.id) AS Nombres
                 FROM dbo.ExploracionMordida em
                 JOIN dbo.tipo_mordida t ON t.id = em.TipoMordidaId
                 WHERE em.ExploracionId = ec.id AND em.Estado = 1) mm  -- P19: todas las marcas
    WHERE ec.paciente_id = @paciente_id 
      AND ec.estado = 1
    ORDER BY ec.fecha DESC, ec.fecha_creacion DESC;
END;
