-- =====================================================================
-- DEPLOY Honorarios: dar acceso a Honorarios y Comisiones
-- La API ahora EXIGE estos permisos ([RequierePermiso]); sin esto nadie entra.
-- Editar la lista de roles antes de correr. Idempotente.
-- =====================================================================
SET NOCOUNT ON;
SET XACT_ABORT ON;

DECLARE @roles TABLE (nombre VARCHAR(255));
INSERT INTO @roles (nombre) VALUES
    ('Administrador');          -- agregar aquí ('Recepcionista') si Herlinda debe ver Honorarios

BEGIN TRANSACTION;

IF NOT EXISTS (SELECT 1 FROM dbo.Permisos WHERE Url = '/inicio/honorarios')
    INSERT INTO dbo.Permisos (PermisoNombre, Url, Icono) VALUES ('Honorarios', '/inicio/honorarios', 'pi pi-percentage');
IF NOT EXISTS (SELECT 1 FROM dbo.Permisos WHERE Url = '/inicio/comisiones')
    INSERT INTO dbo.Permisos (PermisoNombre, Url, Icono) VALUES ('Comisiones', '/inicio/comisiones', 'pi pi-sliders-h');

INSERT INTO dbo.Roles_Permisos (RolID, PermisosID)
SELECT r.id, p.Id
FROM dbo.rol r
INNER JOIN @roles x ON x.nombre = r.nombre
CROSS JOIN dbo.Permisos p
WHERE p.Url IN ('/inicio/honorarios', '/inicio/comisiones')
  AND NOT EXISTS (SELECT 1 FROM dbo.Roles_Permisos rp WHERE rp.RolID = r.id AND rp.PermisosID = p.Id);

COMMIT TRANSACTION;

SELECT r.nombre AS rol, p.PermisoNombre, p.Url
FROM dbo.Roles_Permisos rp
JOIN dbo.rol r ON r.id = rp.RolID
JOIN dbo.Permisos p ON p.Id = rp.PermisosID
WHERE p.Url IN ('/inicio/honorarios', '/inicio/comisiones', '/inicio/presupuesto')
ORDER BY r.nombre, p.Url;
-- Los usuarios deben cerrar sesión y volver a entrar para ver el menú nuevo.
