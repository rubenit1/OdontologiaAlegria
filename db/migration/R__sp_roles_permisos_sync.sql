CREATE OR ALTER PROCEDURE dbo.sp_roles_permisos_sync
    @RolId     INT,
    @Permisos  dbo.TVP_PermisoId READONLY
AS
BEGIN
    SET NOCOUNT ON;

    BEGIN TRY
        -- Validaciones básicas
        IF NOT EXISTS (SELECT 1 FROM dbo.rol WHERE id = @RolId AND estado = 1)
        BEGIN
            SELECT 'Error: No existe un rol activo con ese ID.' AS Mensaje, 404 AS Codigo;
            RETURN;
        END

        -- Verifica que todos los PermisosID existan
        IF EXISTS (
            SELECT p.PermisosID
            FROM @Permisos p
            LEFT JOIN dbo.Permisos pe ON pe.Id = p.PermisosID
            WHERE pe.Id IS NULL
        )
        BEGIN
            SELECT 'Error: Se enviaron PermisosID inexistentes.' AS Mensaje, 400 AS Codigo;
            RETURN;
        END

        BEGIN TRAN;

        -- 1) Eliminar los vínculos que ya no vengan en la lista
        DELETE rp
        FROM dbo.Roles_Permisos rp
        WHERE rp.RolID = @RolId
          AND NOT EXISTS (SELECT 1 FROM @Permisos t WHERE t.PermisosID = rp.PermisosID);

        -- 2) Insertar los nuevos vínculos que falten
        INSERT INTO dbo.Roles_Permisos (RolID, PermisosID)
        SELECT @RolId, t.PermisosID
        FROM @Permisos t
        WHERE NOT EXISTS (
            SELECT 1
            FROM dbo.Roles_Permisos rp
            WHERE rp.RolID = @RolId AND rp.PermisosID = t.PermisosID
        );

        COMMIT;

        SELECT 'Permisos sincronizados correctamente.' AS Mensaje, 200 AS Codigo;
    END TRY
    BEGIN CATCH
        IF @@TRANCOUNT > 0 ROLLBACK;
        SELECT 'Error interno: ' + ERROR_MESSAGE() AS Mensaje, 500 AS Codigo;
    END CATCH
END
