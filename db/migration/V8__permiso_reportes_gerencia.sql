-- =====================================================================
-- V8 — Permiso de menú "Reportes de gerencia" (paquete P16, S-072)
--
-- La pantalla /inicio/reportes existía sin permiso: no salía en ningún menú
-- y su API solo pedía sesión. Desde P16 la API exige este permiso
-- ([RequierePermiso("/inicio/reportes")]): muestra ingresos y lo que gana
-- cada doctor, igual que /inicio/honorarios.
--   · Crea el permiso si no existe.
--   · Lo asigna al rol Administrador. Otros roles: Usuarios → Roles y permisos.
--
-- Solo INSERT, idempotente. Roles_Permisos no tiene índice único: el NOT EXISTS
-- es obligatorio. No modifica ni borra nada.
-- Diseño: .claude/skills/alegria-construir/references/paquetes/P16-reportes-gerencia-dinero.md
-- =====================================================================

BEGIN TRANSACTION;

IF NOT EXISTS (SELECT 1 FROM dbo.Permisos WHERE Url = '/inicio/reportes')
    INSERT INTO dbo.Permisos (PermisoNombre, Url, Icono)
    VALUES ('Reportes de gerencia', '/inicio/reportes', 'pi pi-chart-bar');

INSERT INTO dbo.Roles_Permisos (RolID, PermisosID)
SELECT r.id, p.Id
FROM dbo.rol r
CROSS JOIN dbo.Permisos p
WHERE r.nombre = 'Administrador'
  AND p.Url = '/inicio/reportes'
  AND NOT EXISTS (SELECT 1 FROM dbo.Roles_Permisos rp WHERE rp.RolID = r.id AND rp.PermisosID = p.Id);

COMMIT TRANSACTION;

-- Verificación: debe devolver una fila (Administrador). Si no devuelve nada, el rol
-- no se llama exactamente 'Administrador' y hay que asignar el permiso a mano.
SELECT r.nombre AS Rol, p.PermisoNombre, p.Url
FROM dbo.Roles_Permisos rp
INNER JOIN dbo.rol r      ON r.id = rp.RolID
INNER JOIN dbo.Permisos p ON p.Id = rp.PermisosID
WHERE p.Url = '/inicio/reportes';

-- ROLLBACK;
