-- SP 3: Motivos de cita más frecuentes (top 10)
CREATE OR ALTER PROCEDURE dbo.sp_reporte_motivos_frecuentes
AS
BEGIN
    SET NOCOUNT ON;
    SELECT TOP 10
        m.nombre  AS motivo,
        COUNT(*)  AS total
    FROM cita c
    INNER JOIN motivo_cita m ON c.motivo_Id = m.id
    GROUP BY m.nombre
    ORDER BY total DESC;
END;
