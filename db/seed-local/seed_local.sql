-- =====================================================================
-- SEED SOLO PARA LA BD LOCAL DE DOCKER (db/README.md → "Probar contra una BD local").
-- NUNCA correr contra Azure. Flyway no lo toma (está fuera de db/migration).
--
--   sqlcmd -S tcp:localhost,14333 -U sa -P '<sa local>' -C -d DBOdontologia -i db/seed-local/seed_local.sql
--
-- Usuario de prueba: admin.local  /  contraseña: Prueba-c8a736ba
-- Datos tomados de las capturas del Excel de Sololá (CONTEXTO_CAJAS.md).
-- Pacientes: solo los de prueba permitidos (Ruben, Adriana Tovar, Rolando).
-- =====================================================================
SET NOCOUNT ON;
BEGIN TRANSACTION;

INSERT INTO dbo.rol (nombre, descripcion) VALUES ('Administrador','Acceso total'), ('Odontologo','Doctor'), ('Recepcionista','Recepción');
INSERT INTO dbo.genero (nombre) VALUES ('Masculino'), ('Femenino');
INSERT INTO dbo.sede (nombre, direccion) VALUES ('Sololá','Sololá'), ('Zona 10','Ciudad de Guatemala');
INSERT INTO dbo.metodo_pago (nombre) VALUES ('Pos bac'), ('Efectivo'), ('Transferencia');
INSERT INTO dbo.estado_pago (nombre) VALUES ('Confirmado'), ('Anulado');
INSERT INTO dbo.cat_estatus_plan (id, nombre) VALUES (1,'Borrador'),(2,'Presentado'),(3,'Aprobado'),(4,'Rechazado'),(5,'Finalizado'),(6,'Anulado');
INSERT INTO dbo.cat_estatus_detalle (id, nombre) VALUES (1,'Pendiente'),(2,'En Proceso'),(3,'Realizado'),(4,'Cancelado');

-- Usuarios (el admin entra; los doctores solo existen para el reporte)
DECLARE @admin INT, @rolDoc INT = (SELECT id FROM dbo.rol WHERE nombre='Odontologo');
INSERT INTO dbo.usuario (nombre_usuario, password_hash, rol_id, email)
VALUES ('admin.local', '$2a$11$S0xP/dEs1YJZCFfbYT5T4.YlaciIAtHXiO.t2CkJC04hDjzMbxSK.', (SELECT id FROM dbo.rol WHERE nombre='Administrador'), 'admin.local@example.test');
SET @admin = SCOPE_IDENTITY();
INSERT INTO dbo.usuario (nombre_usuario, password_hash, rol_id, email, estado) VALUES
 ('dra.danna', '$2a$11$S0xP/dEs1YJZCFfbYT5T4.YlaciIAtHXiO.t2CkJC04hDjzMbxSK.', @rolDoc, 'danna@example.test', 1),
 ('dra.danya', '$2a$11$S0xP/dEs1YJZCFfbYT5T4.YlaciIAtHXiO.t2CkJC04hDjzMbxSK.', @rolDoc, 'danya@example.test', 1),
 ('dra.luisa', '$2a$11$S0xP/dEs1YJZCFfbYT5T4.YlaciIAtHXiO.t2CkJC04hDjzMbxSK.', @rolDoc, 'luisa@example.test', 1),
 ('dr.contreras', '$2a$11$S0xP/dEs1YJZCFfbYT5T4.YlaciIAtHXiO.t2CkJC04hDjzMbxSK.', @rolDoc, 'contreras@example.test', 1);
INSERT INTO dbo.odontologo (usuario_id, nombre, apellido, matricula)
SELECT id, v.n, v.a, v.m FROM dbo.usuario u
JOIN (VALUES ('dra.danna','Danna','Leiva','M-001'),('dra.danya','Danya','Urizar','M-002'),
             ('dra.luisa','Luisa','Ortodoncia','M-003'),('dr.contreras','José','Contreras','M-004')) v(u,n,a,m)
  ON v.u = u.nombre_usuario;

-- Comisión por doctor (Excel): Danna 40%, Danya 45%, Contreras directo, Luisa da 20% a Contreras
DECLARE @danna INT=(SELECT id FROM dbo.odontologo WHERE nombre='Danna'), @danya INT=(SELECT id FROM dbo.odontologo WHERE nombre='Danya'),
        @luisa INT=(SELECT id FROM dbo.odontologo WHERE nombre='Luisa'), @jc INT=(SELECT id FROM dbo.odontologo WHERE nombre='José');
INSERT INTO dbo.OdontologoLiquidacion (OdontologoId, Modelo, PorcentajeDoctor, ReferenteOdontologoId, PorcentajeReferente) VALUES
 (@danna,'ESTANDAR',40,NULL,NULL), (@danya,'ESTANDAR',45,NULL,NULL), (@jc,'DIRECTO',NULL,NULL,NULL), (@luisa,'REFERENTE',NULL,@jc,20);

-- Tratamientos con su base para doctor (Excel) y TCR a monto fijo
INSERT INTO dbo.categoria_tratamiento (nombre) VALUES ('General'), ('Endodoncia'), ('Ortodoncia');
DECLARE @gen INT=(SELECT id FROM dbo.categoria_tratamiento WHERE nombre='General'),
        @endo INT=(SELECT id FROM dbo.categoria_tratamiento WHERE nombre='Endodoncia'),
        @orto INT=(SELECT id FROM dbo.categoria_tratamiento WHERE nombre='Ortodoncia');
INSERT INTO dbo.tratamiento_catalogo (categoria_id, nombre, precio, BaseHonorario, TipoComision, MontoDoctor, MontoClinica) VALUES
 (@gen,'Limpieza',375,325,'PORCENTAJE',NULL,NULL),
 (@gen,'Relleno',285,225,'PORCENTAJE',NULL,NULL),
 (@gen,'Reconstrucción con pin',650,525,'PORCENTAJE',NULL,NULL),
 (@gen,'Cementación',1052,NULL,'PORCENTAJE',NULL,NULL),
 (@endo,'TCR monorradicular',950,NULL,'MONTO_FIJO',400,550),
 (@endo,'TCR multirradicular',1200,NULL,'MONTO_FIJO',600,600),
 (@orto,'Control de ortodoncia',300,NULL,'PORCENTAJE',NULL,NULL);

-- Pacientes de prueba permitidos
DECLARE @g INT = (SELECT id FROM dbo.genero WHERE nombre='Masculino'), @sol INT = (SELECT id FROM dbo.sede WHERE nombre='Sololá');
INSERT INTO dbo.paciente (nombre, apellido, genero_id, sede_id) VALUES
 ('Ruben','Perez',@g,@sol), ('Adriana','Tovar',(SELECT id FROM dbo.genero WHERE nombre='Femenino'),@sol), ('Rolando','Prueba',@g,@sol);

-- Menú: todos los permisos al Administrador
INSERT INTO dbo.Permisos (PermisoNombre, Url, Icono)
SELECT v.n, v.u, v.i FROM (VALUES
 ('Inicio','/inicio','pi pi-home'), ('Pacientes','/inicio/pacientes','pi pi-users'),
 ('Presupuestos','/inicio/presupuesto','pi pi-file'), ('Estado de Cuenta','/inicio/estado-cuenta','pi pi-wallet'),
 ('Cierre de Caja','/inicio/cierre-caja','pi pi-dollar'), ('Honorarios','/inicio/honorarios','pi pi-percentage'),
 ('Catálogo de Tratamientos','/inicio/presupuesto/catalogo','pi pi-book')) v(n,u,i)
WHERE NOT EXISTS (SELECT 1 FROM dbo.Permisos p WHERE p.Url = v.u);
INSERT INTO dbo.Roles_Permisos (RolID, PermisosID)
SELECT (SELECT id FROM dbo.rol WHERE nombre='Administrador'), p.Id FROM dbo.Permisos p;

COMMIT TRANSACTION;
SELECT 'seed local OK' AS resultado;

-- =====================================================================
-- Usuario personal de Rubén para la BD LOCAL (rol Administrador, todos los permisos)
--   Usuario: rubperz145  /  contraseña: Ruben-da9db9ec
-- Idempotente: si ya existe, actualiza la contraseña y lo desbloquea.
-- =====================================================================
DECLARE @rolAdmin INT = (SELECT id FROM dbo.rol WHERE nombre = 'Administrador');
IF EXISTS (SELECT 1 FROM dbo.usuario WHERE nombre_usuario = 'rubperz145')
    UPDATE dbo.usuario SET password_hash = '$2a$12$dwp/uZxY2YeA6qhw7Z9hnOE2CcLvZimbh4.DLZpC.wbNKEdGmD6JK', rol_id = @rolAdmin, estado = 1,
           intentos_fallidos = 0, bloqueado_hasta = NULL
     WHERE nombre_usuario = 'rubperz145';
ELSE
    INSERT INTO dbo.usuario (nombre_usuario, password_hash, rol_id, email)
    VALUES ('rubperz145', '$2a$12$dwp/uZxY2YeA6qhw7Z9hnOE2CcLvZimbh4.DLZpC.wbNKEdGmD6JK', @rolAdmin, 'rubperz145@local.test');

-- Todos los permisos de menú al Administrador
INSERT INTO dbo.Roles_Permisos (RolID, PermisosID)
SELECT @rolAdmin, p.Id FROM dbo.Permisos p
WHERE NOT EXISTS (SELECT 1 FROM dbo.Roles_Permisos rp WHERE rp.RolID = @rolAdmin AND rp.PermisosID = p.Id);

-- =====================================================================
-- Menú completo (16 secciones, igual que la tabla Permisos de producción)
-- y TODOS los permisos al rol Administrador. Idempotente.
-- =====================================================================
INSERT INTO dbo.Permisos (PermisoNombre, Url, Icono)
SELECT v.n, v.u, v.i FROM (VALUES
 ('Inicio','/inicio','pi pi-home'),
 ('Recepción','/inicio/recepcion','pi pi-desktop'),
 ('Pacientes','/inicio/pacientes','pi pi-users'),
 ('Citas','/inicio/citas','pi pi-calendar'),
 ('Recetas Médicas','/inicio/recetas','pi pi-file-edit'),
 ('Gestión de Cancelaciones','/inicio/pendientes','pi pi-phone'),
 ('Presupuestos','/inicio/presupuesto','pi pi-file'),
 ('Estado de Cuenta','/inicio/estado-cuenta','pi pi-wallet'),
 ('Cierre de Caja','/inicio/cierre-caja','pi pi-dollar'),
 ('Honorarios','/inicio/honorarios','pi pi-percentage'),
 ('Catálogo de Tratamientos','/inicio/presupuesto/catalogo','pi pi-book'),
 ('Catálogos','/inicio/cat','pi pi-tags'),
 ('Odontólogos','/inicio/odontologos','pi pi-user-plus'),
 ('Comisiones','/inicio/comisiones','pi pi-sliders-h'),
 ('Marketing Automático','/inicio/marketing','pi pi-megaphone'),
 ('Usuarios','/inicio/usuarios','pi pi-shield')) v(n,u,i)
WHERE NOT EXISTS (SELECT 1 FROM dbo.Permisos p WHERE p.Url = v.u);

INSERT INTO dbo.Roles_Permisos (RolID, PermisosID)
SELECT r.id, p.Id FROM dbo.rol r CROSS JOIN dbo.Permisos p
WHERE r.nombre = 'Administrador'
  AND NOT EXISTS (SELECT 1 FROM dbo.Roles_Permisos rp WHERE rp.RolID = r.id AND rp.PermisosID = p.Id);
