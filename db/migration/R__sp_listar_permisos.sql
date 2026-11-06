CREATE OR ALTER PROCEDURE [dbo].[sp_listar_permisos]
    @buscar VARCHAR(100) = NULL
AS
BEGIN
    SET NOCOUNT ON;

    SELECT  Id,
            PermisoNombre,
            Url,
			Icono
    FROM dbo.Permisos
    WHERE (@buscar IS NULL
        OR PermisoNombre LIKE '%' + @buscar + '%'
        OR Url           LIKE '%' + @buscar + '%')
    ORDER BY PermisoNombre;
END
