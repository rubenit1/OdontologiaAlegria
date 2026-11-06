-- SP 4: Pacientes nuevos por mes (primera cita = paciente nuevo)
CREATE OR ALTER PROCEDURE dbo.sp_reporte_pacientes_nuevos
AS
BEGIN
    SET NOCOUNT ON;
    WITH primera_cita AS (
        SELECT
            paciente_Id,
            MIN(fecha_Hora_Inicio) AS primera_visita
        FROM cita
        GROUP BY paciente_Id
    )
    SELECT
        YEAR(primera_visita)  AS anio,
        MONTH(primera_visita) AS mes,
        COUNT(*)              AS pacientes_nuevos
    FROM primera_cita
    WHERE primera_visita >= DATEADD(MONTH, -23,
          DATEFROMPARTS(YEAR(GETDATE()), MONTH(GETDATE()), 1))
    GROUP BY YEAR(primera_visita), MONTH(primera_visita)
    ORDER BY anio, mes;
END;
