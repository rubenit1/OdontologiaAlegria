-- =====================================================================
-- V7 — Recetas: quién la emitió y quién la anuló (paquete P11a, S-048)
--
-- Hoy la receta solo guarda el odontólogo, y ese lo elige quien llena el
-- formulario: si una asistente emite a nombre de un doctor, no queda rastro.
-- Anular solo cambiaba el estado, sin quién, cuándo ni por qué.
--   · EmitidaPorUsuarioId: usuario del token que la creó (nunca del formulario).
--   · AnuladaPorUsuarioId, FechaAnulacion (UTC), MotivoAnulacion.
-- NULL = receta anterior a V7. No se rellenan.
--
-- Todo es aditivo. No modifica datos. No toca el hash de integridad.
-- Columnas en PascalCase aunque receta sea tabla legacy (criterio de V4).
-- Diseño: .claude/skills/alegria-construir/references/paquetes/P11a-recetas-quien-emitio.md
-- =====================================================================

BEGIN TRANSACTION;

ALTER TABLE dbo.receta ADD
    EmitidaPorUsuarioId INT           NULL,
    AnuladaPorUsuarioId INT           NULL,
    FechaAnulacion      DATETIME      NULL,
    MotivoAnulacion     NVARCHAR(255) NULL;

ALTER TABLE dbo.receta ADD CONSTRAINT FK_receta_UsuarioEmitio
    FOREIGN KEY (EmitidaPorUsuarioId) REFERENCES dbo.usuario (id);
ALTER TABLE dbo.receta ADD CONSTRAINT FK_receta_UsuarioAnulo
    FOREIGN KEY (AnuladaPorUsuarioId) REFERENCES dbo.usuario (id);

COMMIT TRANSACTION;
GO

-- Índices en lote aparte: el compilador debe ver ya las columnas nuevas.
BEGIN TRANSACTION;

CREATE NONCLUSTERED INDEX IX_receta_EmitidaPorUsuarioId
    ON dbo.receta (EmitidaPorUsuarioId) WHERE EmitidaPorUsuarioId IS NOT NULL;
CREATE NONCLUSTERED INDEX IX_receta_AnuladaPorUsuarioId
    ON dbo.receta (AnuladaPorUsuarioId) WHERE AnuladaPorUsuarioId IS NOT NULL;

COMMIT TRANSACTION;

-- ROLLBACK;
