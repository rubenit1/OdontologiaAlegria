-- SP 2: Tasa de cancelación por odontólogo
CREATE OR ALTER PROCEDURE dbo.sp_reporte_cancelaciones_odontologo
AS
BEGIN
    SET NOCOUNT ON;
    SELECT
        o.id                                   AS odontologo_id,
        o.nombre + ' ' + o.apellido            AS odontologo_nombre,
        COUNT(*)                               AS total_citas,
        SUM(CASE WHEN c.estado_Id = 4 THEN 1 ELSE 0 END) AS canceladas,
        CAST(
            SUM(CASE WHEN c.estado_Id = 4 THEN 1.0 ELSE 0 END)
            / NULLIF(COUNT(*), 0) * 100
        AS DECIMAL(5,2))                       AS tasa_cancelacion
    FROM cita c
    INNER JOIN odontologo o ON c.odontologo_Id = o.id
    GROUP BY o.id, o.nombre, o.apellido
    ORDER BY canceladas DESC;
END;
