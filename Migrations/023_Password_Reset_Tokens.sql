-- Migración 023: Password Reset Tokens
-- Fecha: 2026-06-08
-- Descripción: Tabla para tokens de restablecimiento de contraseña (flujo "olvidé mi contraseña").
--              Cada token es un GUID v4, expira en 1 hora y solo puede usarse una vez.

BEGIN TRANSACTION;

CREATE TABLE dbo.password_reset_tokens (
    Id          INT           IDENTITY(1,1) PRIMARY KEY,
    UsuarioId   INT           NOT NULL REFERENCES dbo.usuario(id) ON DELETE CASCADE,
    Token       NVARCHAR(64)  NOT NULL,
    ExpiraEn    DATETIME2     NOT NULL,
    Usado       BIT           NOT NULL DEFAULT 0,
    CreadoEn    DATETIME2     NOT NULL DEFAULT GETUTCDATE()
);

CREATE UNIQUE INDEX UX_password_reset_tokens_Token
    ON dbo.password_reset_tokens(Token);

CREATE INDEX IX_password_reset_tokens_UsuarioId
    ON dbo.password_reset_tokens(UsuarioId);

COMMIT;
-- ROLLBACK; ← descomentar si algo falla durante la ejecución
