----SP Para buscar referido por nombre y no ID ----
CREATE OR ALTER PROCEDURE [dbo].[sp_buscar_paciente_referido]
    @termino_busqueda NVARCHAR(200) -- mejor NVARCHAR
AS
BEGIN
    SET NOCOUNT ON;

    SET @termino_busqueda = LTRIM(RTRIM(@termino_busqueda));

    IF @termino_busqueda = N''
    BEGIN
        SELECT TOP 0 0 AS id, '' AS nombreCompleto;
        RETURN;
    END

    SELECT TOP 10
        p.id,
        CONCAT(p.nombre, ' ', p.apellido, ' (DPI: ', p.dpi, ')') AS nombreCompleto
    FROM dbo.paciente AS p
    WHERE 
        (
            p.nombre   COLLATE Latin1_General_CI_AI LIKE '%' + @termino_busqueda + '%'
            OR
            p.apellido COLLATE Latin1_General_CI_AI LIKE '%' + @termino_busqueda + '%'
        )
        AND p.estado = 1
    ORDER BY p.nombre, p.apellido;
END
