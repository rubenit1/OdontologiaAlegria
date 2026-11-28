-- =====================================================================
-- V9 — Historial de cierres de caja reemplazados (P18)
--
-- Después de cerrar la caja de un día todavía se puede cobrar o anular un
-- pago de ese día (a veces llega un paciente tarde). El cierre guardado deja
-- de coincidir con la caja. La pantalla avisa y permite "volver a cerrar":
-- el cierre se actualiza con los números de hoy y la foto anterior se copia
-- aquí, con quién la hizo, quién la reemplazó y por qué.
--
-- Tabla nueva en PascalCase. No modifica cierre_caja ni cierre_caja_detalle,
-- así que no requiere respaldo.
-- Excepción declarada: no lleva columna Estado. Es una bitácora que solo
-- crece; nunca se desactiva una fila.
-- FechaCierre y FechaReemplazo se guardan como cierre_caja.fecha_cierre
-- (GETDATE() del servidor: UTC en Azure SQL).
-- =====================================================================

BEGIN TRANSACTION;

CREATE TABLE dbo.CierreCajaHistorial (
    Id                 INT IDENTITY(1,1) NOT NULL CONSTRAINT PK_CierreCajaHistorial PRIMARY KEY,
    CierreId           INT            NOT NULL CONSTRAINT FK_CierreCajaHistorial_Cierre REFERENCES dbo.cierre_caja(id),
    TotalGeneral       DECIMAL(12,2)  NOT NULL,
    CantidadPagos      INT            NOT NULL,
    EfectivoRecibido   DECIMAL(12,2)  NULL,
    PagadoDoctores     DECIMAL(12,2)  NULL,
    PagadoAjustes      DECIMAL(12,2)  NULL,
    EfectivoEsperado   DECIMAL(12,2)  NOT NULL,
    EfectivoContado    DECIMAL(12,2)  NOT NULL,
    Diferencia         DECIMAL(12,2)  NOT NULL,
    Observaciones      NVARCHAR(500)  NULL,
    UsuarioId          INT            NOT NULL CONSTRAINT FK_CierreCajaHistorial_UsuarioCierre REFERENCES dbo.usuario(id),   -- quién hizo ese cierre
    FechaCierre        DATETIME       NOT NULL,   -- cuándo (UTC, como cierre_caja.fecha_cierre)
    DesgloseJson       NVARCHAR(MAX)  NULL,       -- foto de cierre_caja_detalle de ese cierre
    ReemplazadoPorId   INT            NOT NULL CONSTRAINT FK_CierreCajaHistorial_Usuario REFERENCES dbo.usuario(id),
    FechaReemplazo     DATETIME       NOT NULL CONSTRAINT DF_CierreCajaHistorial_Fecha DEFAULT (GETDATE()),
    Motivo             NVARCHAR(500)  NOT NULL
);

CREATE INDEX IX_CierreCajaHistorial_CierreId ON dbo.CierreCajaHistorial(CierreId);

COMMIT TRANSACTION;

-- ROLLBACK;
