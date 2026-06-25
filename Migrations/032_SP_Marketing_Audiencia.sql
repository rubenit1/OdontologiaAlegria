BEGIN TRANSACTION;

CREATE OR ALTER PROCEDURE dbo.sp_marketing_audiencia
    @tipo_campana NVARCHAR(50)
AS
BEGIN
    SET NOCOUNT ON;

    SELECT
        p.id,
        p.nombre + ' ' + ISNULL(p.apellido, '')      AS nombreCompleto,
        ISNULL(p.telefono, '')                         AS telefono,
        ISNULL(p.email, '')                            AS email,
        DATEDIFF(YEAR, p.fecha_nacimiento, GETDATE())  AS edad,
        ISNULL(g.nombre, '')                           AS genero,
        ISNULL(ec.nombre, '')                          AS estadoCivil,
        ISNULL(p.tiene_hijos, 0)                       AS tieneHijos
    FROM dbo.paciente p
    LEFT JOIN dbo.genero       g  ON p.genero_id       = g.id
    LEFT JOIN dbo.estado_civil ec ON p.estado_civil_id = ec.id
    WHERE p.estado = 1
      AND (
          (@tipo_campana = 'DIA_NINO'      AND p.tiene_hijos = 1)
       OR (@tipo_campana = 'DIA_MADRE'     AND p.tiene_hijos = 1 AND g.nombre = 'Femenino')
       OR (@tipo_campana = 'DIA_PADRE'     AND p.tiene_hijos = 1 AND g.nombre = 'Masculino')
       OR (@tipo_campana = 'CUMPLEANEROS'  AND MONTH(p.fecha_nacimiento) = MONTH(GETDATE()))
       OR (@tipo_campana IN ('NAVIDAD', 'BLACK_FRIDAY', 'BONO_14', 'AGUINALDO'))
      );
END

COMMIT;
-- ROLLBACK;
