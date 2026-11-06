-- 3. Actualizar SP de Reporte de DiagnÃ³stico para el nuevo modelo granular
-- Este SP ahora consolida los hallazgos dinÃ¡micos en un texto entendible para el paciente/doctor.
CREATE OR ALTER PROCEDURE [dbo].[sp_generar_reporte_diagnostico]
    @exploracion_id INT
AS
BEGIN
    SET NOCOUNT ON;

    -- CTE para consolidar hallazgos por cada diente
    WITH HallazgosDiente AS (
        SELECT 
            oh.odontograma_id,
            STRING_AGG(h.nombre + COALESCE(' (' + s.nombre + ')', ''), ', ') WITHIN GROUP (ORDER BY h.categoria) AS DetalleHallazgos,
            MAX(CASE WHEN h.categoria = 'Vitalidad' THEN h.nombre ELSE NULL END) AS Vitalidad,
            MAX(CASE WHEN h.categoria = 'Movilidad' THEN h.nombre ELSE NULL END) AS Movilidad
        FROM odontograma_hallazgo oh
        INNER JOIN hallazgo_clinico_catalogo h ON oh.hallazgo_id = h.id
        LEFT JOIN superficie_dental s ON oh.superficie_id = s.id
        GROUP BY oh.odontograma_id
    ),
    TratamientosDiente AS (
        SELECT 
            ot.odontograma_id,
            STRING_AGG(tc.nombre + COALESCE(': ' + ot.notas, ''), ' | ') AS DetalleTratamientos
        FROM odontograma_tratamiento_sugerido ot
        INNER JOIN tratamiento_catalogo tc ON ot.tratamiento_catalogo_id = tc.id
        GROUP BY ot.odontograma_id
    )
    SELECT 
        pd.codigo_fdi AS NumeroDiente,
        pd.nombre AS NombreDiente,
        -- LÃ³gica de Cuadrantes (PDF PÃ¡gina 3/4)
        CASE 
            WHEN CAST(pd.codigo_fdi AS FLOAT) BETWEEN 11 AND 18 THEN 1
            WHEN CAST(pd.codigo_fdi AS FLOAT) BETWEEN 21 AND 28 THEN 2
            WHEN CAST(pd.codigo_fdi AS FLOAT) BETWEEN 31 AND 38 THEN 3
            WHEN CAST(pd.codigo_fdi AS FLOAT) BETWEEN 41 AND 48 THEN 4
            ELSE 5 -- Temporales
        END AS Cuadrante,
        CASE WHEN CAST(pd.codigo_fdi AS FLOAT) > 50 THEN 'Temporal' ELSE 'Permanente' END AS TipoDenticion,
        COALESCE(hd.Vitalidad, 'No evaluado') AS Vitalidad,
        COALESCE(hd.DetalleHallazgos, 'Sano / Sin hallazgos') AS EstadoCaries, -- Mapeamos a este campo para compatibilidad con DTO
        '' AS SuperficiesAfectadas, -- Ya incluido en DetalleHallazgos
        '' AS Infecciones, -- Ya incluido en DetalleHallazgos
        'Nivel ' + CAST(o.nivel_dolor AS VARCHAR) AS NivelDolor,
        COALESCE(hd.Movilidad, 'Normal') AS NivelMovilidad,
        CASE WHEN hd.DetalleHallazgos LIKE '%Ausente%' THEN 'Ausente' ELSE 'Presente' END AS EstadoPresencia,
        COALESCE(td.DetalleTratamientos, 'Ninguno') AS TratamientosSugeridos,
        o.observaciones AS Observaciones,
        
        -- LEYENDA LEGAL (PDF PÃ¡gina 9)
        -- Si requiere ortodoncia o rehabilitaciÃ³n, devolvemos la leyenda para que el reporte la muestre
        CASE 
            WHEN ec.requiere_rehabilitacion = 1 OR ec.requiere_ortodoncia = 1 
            THEN 'DEBIDO A LA CONDICIÃ“N ACTUAL DEL SISTEMA MASTICATORIO ES NECESARIA UNA INTERCONSULTA CON EL AREA DE ' 
                 + CASE WHEN ec.requiere_rehabilitacion = 1 AND ec.requiere_ortodoncia = 1 THEN 'REHABILITACIÃ“N Y ORTODONCIA'
                        WHEN ec.requiere_rehabilitacion = 1 THEN 'REHABILITACIÃ“N'
                        ELSE 'ORTODONCIA' END 
                 + ' PARA PODER BRINDARLE LAS OPCIONES ADECUADAS PARA RESOLVER SU CASO DE FORMA INTEGRA.'
            ELSE '' 
        END AS LeyendaInterconsulta

    FROM odontograma o
    INNER JOIN pieza_dental pd ON o.pieza_dental_id = pd.id
    INNER JOIN exploracion_clinica ec ON o.exploracion_id = ec.id
    LEFT JOIN HallazgosDiente hd ON o.id = hd.odontograma_id
    LEFT JOIN TratamientosDiente td ON o.id = td.odontograma_id
    WHERE o.exploracion_id = @exploracion_id
    ORDER BY pd.id;
END;
