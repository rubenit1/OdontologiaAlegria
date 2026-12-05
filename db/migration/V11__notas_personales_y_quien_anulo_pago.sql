-- =====================================================================
-- V11 — Notas personales del paciente y quién anuló cada pago
--       (paquete P20, S-025 y S-026)
--
-- S-025: el doctor pidió notas personales ("falleció su abuelita") que
-- salgan primero en el historial. Tabla nueva PacienteNotaPersonal:
--   · quién la escribió (CreadaPorUsuarioId, del token) y cuándo (UTC);
--   · borrado lógico con quién y cuándo (Estado, BorradaPorUsuarioId,
--     FechaBorrado). Nunca DELETE.
-- S-026: el pago ya guarda quién lo registró (registrado_por_usuario_id),
-- pero anularlo solo cambiaba el estado. Columnas nuevas en pago:
--   · AnuladoPorUsuarioId, FechaAnulacion (UTC, como fecha_pago).
--   NULL = pago no anulado o anulado antes de V11. No se rellenan.
--
-- Todo es aditivo. No modifica datos ni montos. Respaldo previo de pago:
-- db/deploy/08_backup_pago.sql. Columnas en PascalCase (criterio de V4).
-- Diseño: .claude/skills/alegria-construir/references/paquetes/P20-notas-personales-quien-cobro.md
-- =====================================================================

BEGIN TRANSACTION;

CREATE TABLE dbo.PacienteNotaPersonal (
    Id                  INT IDENTITY(1,1) NOT NULL CONSTRAINT PK_PacienteNotaPersonal PRIMARY KEY,
    PacienteId          INT            NOT NULL CONSTRAINT FK_PacienteNotaPersonal_Paciente REFERENCES dbo.paciente (id),
    Texto               NVARCHAR(1000) NOT NULL,
    CreadaPorUsuarioId  INT            NOT NULL CONSTRAINT FK_PacienteNotaPersonal_UsuarioCreo REFERENCES dbo.usuario (id),
    FechaCreacion       DATETIME       NOT NULL CONSTRAINT DF_PacienteNotaPersonal_Fecha DEFAULT (GETDATE()),
    Estado              BIT            NOT NULL CONSTRAINT DF_PacienteNotaPersonal_Estado DEFAULT (1),
    BorradaPorUsuarioId INT            NULL     CONSTRAINT FK_PacienteNotaPersonal_UsuarioBorro REFERENCES dbo.usuario (id),
    FechaBorrado        DATETIME       NULL
);

ALTER TABLE dbo.pago ADD
    AnuladoPorUsuarioId INT      NULL,
    FechaAnulacion      DATETIME NULL;

ALTER TABLE dbo.pago ADD CONSTRAINT FK_pago_UsuarioAnulo
    FOREIGN KEY (AnuladoPorUsuarioId) REFERENCES dbo.usuario (id);

COMMIT TRANSACTION;
GO

-- Índices en lote aparte: el compilador debe ver ya las columnas nuevas.
BEGIN TRANSACTION;

CREATE NONCLUSTERED INDEX IX_PacienteNotaPersonal_PacienteId
    ON dbo.PacienteNotaPersonal (PacienteId, FechaCreacion DESC) WHERE Estado = 1;
CREATE NONCLUSTERED INDEX IX_PacienteNotaPersonal_CreadaPorUsuarioId
    ON dbo.PacienteNotaPersonal (CreadaPorUsuarioId);
CREATE NONCLUSTERED INDEX IX_PacienteNotaPersonal_BorradaPorUsuarioId
    ON dbo.PacienteNotaPersonal (BorradaPorUsuarioId) WHERE BorradaPorUsuarioId IS NOT NULL;
CREATE NONCLUSTERED INDEX IX_pago_AnuladoPorUsuarioId
    ON dbo.pago (AnuladoPorUsuarioId) WHERE AnuladoPorUsuarioId IS NOT NULL;

COMMIT TRANSACTION;

-- ROLLBACK;
