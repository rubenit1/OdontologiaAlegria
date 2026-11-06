CREATE OR ALTER PROCEDURE dbo.sp_obtener_exploracion_por_id
    @exploracion_id INT
AS
BEGIN
    SET NOCOUNT ON;

    SELECT 
        ec.id AS Id,
        ec.cita_id AS CitaId,
        ec.paciente_id AS PacienteId,
        p.nombre + ' ' + p.apellido AS PacienteNombre,
        ec.fecha AS Fecha,
        c.fecha_hora_inicio AS FechaCita,
        
        -- Evaluación extraoral
        ec.palpacion_temporales_maseteros AS PalpacionTemporalesMaseteros,
        ec.palpacion_atm AS PalpacionAtm,
        ec.palpacion_cervicales AS PalpacionCervicales,
        ec.DolorCabeza AS DolorCabeza,
        ec.DolorCabezaObs AS DolorCabezaObs,
        ec.DolorOidos AS DolorOidos,
        ec.DolorOidosObs AS DolorOidosObs,
        ec.DolorCuello AS DolorCuello,
        ec.DolorCuelloObs AS DolorCuelloObs,
        ec.NotasExtraoral AS NotasExtraoral,
        
        -- Evaluación intraoral
        ec.guia_canina_derecha AS GuiaCaninaDerecha,
        ec.guia_canina_izquierda AS GuiaCaninaIzquierda,
        ec.guia_anterior AS GuiaAnterior,
        ec.tipo_mordida_id AS TipoMordidaId,
        tm.nombre AS TipoMordidaNombre,
        
        -- Observaciones tejidos
        ec.tejidos_blandos_hallazgo AS TejidosBlandosHallazgo,
        ec.tejidos_blandos_obs AS TejidosBlandosObs,
        ec.encias_hallazgo AS EnciasHallazgo,
        ec.encias_obs AS EnciasObs,
        ec.lengua_hallazgo AS LenguaHallazgo,
        ec.lengua_obs AS LenguaObs,
        ec.paladar_hallazgo AS PaladarHallazgo,
        ec.paladar_obs AS PaladarObs,
        ec.piso_boca_hallazgo AS PisoBocaHallazgo,
        ec.piso_boca_obs AS PisoBocaObs,
        
        -- Clasificación
        ec.requiere_escaneo AS RequiereEscaneo,
        ec.requiere_rehabilitacion AS RequiereRehabilitacion,
        ec.requiere_ortodoncia AS RequiereOrtodoncia,
        ec.requiere_ateneo AS RequiereAteneo,
        ec.estudios_complementarios AS EstudiosComplementarios,
        ec.RequiereRadiografiasComplementarias AS RequiereRadiografiasComplementarias,
        ec.RequiereOdontologiaGeneral AS RequiereOdontologiaGeneral,
        ec.NotasPlan AS NotasPlan,
        
        -- Auditoría
        ec.creado_por_usuario_id AS CreadoPorUsuarioId,
        ec.fecha_creacion AS FechaCreacion,
        ec.estado AS Estado
    FROM 
        exploracion_clinica ec
        INNER JOIN paciente p ON ec.paciente_id = p.id
        INNER JOIN cita c ON ec.cita_id = c.id
        LEFT JOIN tipo_mordida tm ON ec.tipo_mordida_id = tm.id
    WHERE 
        ec.id = @exploracion_id
        AND ec.estado = 1;  -- Solo exploraciones activas
END
