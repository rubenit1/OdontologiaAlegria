CREATE OR ALTER PROCEDURE [dbo].[sp_obtener_exploracion_completa]
    @exploracion_id INT
AS
BEGIN
    SET NOCOUNT ON;

    -- 1. Datos de la exploraciÃ³n clÃ­nica
    SELECT * FROM exploracion_clinica WHERE id = @exploracion_id;

    -- 2. Odontograma (Piezas base)
    SELECT 
        o.id,
        o.exploracion_id AS ExploracionId,
        o.pieza_dental_id AS PiezaDentalId,
        p.codigo_fdi AS CodigoFdi,
        p.nombre AS PiezaDentalNombre,
        o.nivel_dolor AS NivelDolor,
        o.observaciones AS Observaciones,
        o.estado AS Estado
    FROM odontograma o
    INNER JOIN pieza_dental p ON o.pieza_dental_id = p.id
    WHERE o.exploracion_id = @exploracion_id;

    -- 3. DETALLE DE HALLAZGOS POR SUPERFICIE (Granular)
    SELECT 
        oh.id AS HallazgoRelacionId,
        oh.odontograma_id AS OdontogramaId,
        o.pieza_dental_id AS PiezaDentalId,
        oh.hallazgo_id AS HallazgoId,
        h.nombre AS HallazgoNombre,
        h.categoria AS Categoria,
        oh.superficie_id AS SuperficieId,
        s.nombre AS SuperficieNombre
    FROM odontograma_hallazgo oh
    INNER JOIN odontograma o ON oh.odontograma_id = o.id
    INNER JOIN hallazgo_clinico_catalogo h ON oh.hallazgo_id = h.id
    LEFT JOIN superficie_dental s ON oh.superficie_id = s.id
    WHERE o.exploracion_id = @exploracion_id;

    -- 4. Tratamientos Sugeridos
    SELECT 
        ot.id AS TratamientoSugeridoId,
        ot.odontograma_id AS OdontogramaId,
        o.pieza_dental_id AS PiezaDentalId,
        ot.tratamiento_catalogo_id AS TratamientoCatalogoId,
        tc.nombre AS TratamientoNombre,
        ot.prioridad AS Prioridad,
        ot.notas AS Notas
    FROM odontograma_tratamiento_sugerido ot
    INNER JOIN odontograma o ON ot.odontograma_id = o.id
    INNER JOIN tratamiento_catalogo tc ON ot.tratamiento_catalogo_id = tc.id
    WHERE o.exploracion_id = @exploracion_id;

    -- 5. RadiografÃ­as (Corregido segÃºn esquema real)
    SELECT * FROM radiografia WHERE exploracion_id = @exploracion_id AND estado = 1;

END;
