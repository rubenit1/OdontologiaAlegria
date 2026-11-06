-- Update sp_auth_login to also return lockout fields
CREATE OR ALTER PROCEDURE dbo.sp_auth_login
    @UsuarioNombre VARCHAR(255)
AS
BEGIN
    SET NOCOUNT ON;

    DECLARE @Auth TABLE (
        Id               INT,
        UsuarioNombre    VARCHAR(255),
        [Password]       VARCHAR(255),
        Rol              VARCHAR(255),
        IntentosFallidos INT,
        BloqueadoHasta   DATETIME2
    );

    INSERT INTO @Auth (Id, UsuarioNombre, [Password], Rol, IntentosFallidos, BloqueadoHasta)
    SELECT TOP 1
        u.id,
        u.nombre_usuario,
        u.password_hash,
        r.nombre,
        u.intentos_fallidos,
        u.bloqueado_hasta
    FROM dbo.[usuario] u
    INNER JOIN dbo.[rol] r ON r.id = u.rol_id
    WHERE u.estado = 1
      AND (u.nombre_usuario = @UsuarioNombre OR u.email = @UsuarioNombre)
    ORDER BY u.id ASC;

    IF EXISTS (SELECT 1 FROM @Auth)
    BEGIN
        UPDATE u
        SET u.ultimo_acceso = GETDATE()
        FROM dbo.[usuario] u
        INNER JOIN @Auth a ON a.Id = u.id;
    END;

    SELECT Id, UsuarioNombre, [Password], Rol, IntentosFallidos, BloqueadoHasta
    FROM @Auth;
END;
