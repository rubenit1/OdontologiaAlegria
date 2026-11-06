-- =====================================================================
-- V4 — Comisiones: regla congelada por línea del presupuesto + ajustes
--
-- Replica el corte de caja en Excel de Sololá (ver CONTEXTO_CAJAS.md):
--   · Al agregar un tratamiento al presupuesto se COPIA la regla de comisión
--     vigente (base para doctor, % del doctor, monto fijo TCR, modelo
--     DIRECTO/REFERENTE). Si mañana cambia el % de un doctor o la base de un
--     tratamiento, lo ya cotizado no cambia.
--     Columnas NULL = línea anterior a V4 → el reporte usa el catálogo vigente.
--   · Catálogo de ajustes de comisión (Laboratorio, Envío Guatex…): se usa
--     poco, se administra fuera del menú operativo.
--   · Ajustes registrados contra la línea del presupuesto del paciente, con
--     fecha y sede, para que salgan en el reporte de honorarios de ese día.
--
-- Todo es aditivo (columnas NULL, tablas nuevas). No modifica datos.
-- Columnas nuevas en PascalCase aunque plan_detalle sea tabla legacy
-- (mismo criterio que pago.SedeId).
-- =====================================================================

BEGIN TRANSACTION;

-- ---------------------------------------------------------------------
-- 1. Regla de comisión congelada en la línea del presupuesto
-- ---------------------------------------------------------------------
ALTER TABLE dbo.plan_detalle ADD
    TipoComision          VARCHAR(20)    NULL,   -- PORCENTAJE | MONTO_FIJO
    BaseHonorario         DECIMAL(10,2)  NULL,   -- costo para doctor, por unidad
    MontoDoctor           DECIMAL(10,2)  NULL,   -- monto fijo (TCR) por unidad
    MontoClinica          DECIMAL(10,2)  NULL,
    ModeloComision        VARCHAR(20)    NULL,   -- ESTANDAR | DIRECTO | REFERENTE
    PorcentajeDoctor      DECIMAL(5,2)   NULL,
    ReferenteOdontologoId INT            NULL,
    PorcentajeReferente   DECIMAL(5,2)   NULL;

ALTER TABLE dbo.plan_detalle ADD CONSTRAINT FK_PlanDetalle_ReferenteOdontologo
    FOREIGN KEY (ReferenteOdontologoId) REFERENCES dbo.odontologo (id);

-- El reporte busca "lo ya abonado a esta línea": la PK de pago_aplicacion
-- empieza por pago_id, así que hace falta índice por la línea.
CREATE NONCLUSTERED INDEX IX_pago_aplicacion_plan_detalle
    ON dbo.pago_aplicacion (plan_detalle_id) INCLUDE (pago_id, monto_aplicado);

-- ---------------------------------------------------------------------
-- 2. Catálogo de ajustes de comisión
--    Aplicacion = BASE   → se resta de la base antes del % (cada quien
--                          absorbe su parte; ej. laboratorio)
--    Aplicacion = DOCTOR → se resta completo del líquido del doctor
--                          (ej. envío Guatex)
-- ---------------------------------------------------------------------
CREATE TABLE dbo.AjusteComision (
    Id             INT IDENTITY(1,1) NOT NULL CONSTRAINT PK_AjusteComision PRIMARY KEY,
    Nombre         VARCHAR(100)  NOT NULL,
    Aplicacion     VARCHAR(20)   NOT NULL CONSTRAINT CK_AjusteComision_Aplicacion CHECK (Aplicacion IN ('BASE','DOCTOR')),
    Descripcion    VARCHAR(255)  NULL,
    Estado         BIT           NOT NULL CONSTRAINT DF_AjusteComision_Estado DEFAULT (1),
    FechaCreacion  DATETIME      NOT NULL CONSTRAINT DF_AjusteComision_FechaCreacion DEFAULT (GETDATE())
);

CREATE UNIQUE NONCLUSTERED INDEX UX_AjusteComision_Nombre
    ON dbo.AjusteComision (Nombre) WHERE Estado = 1;

INSERT INTO dbo.AjusteComision (Nombre, Aplicacion, Descripcion)
VALUES
    ('Laboratorio', 'BASE',   'Costo de laboratorio del caso. Se resta antes de calcular el % del doctor.'),
    ('Envío Guatex', 'DOCTOR', 'Envío de casos. Se descuenta completo del líquido del doctor.');

-- ---------------------------------------------------------------------
-- 3. Ajustes aplicados a una línea del presupuesto
-- ---------------------------------------------------------------------
CREATE TABLE dbo.PlanDetalleAjuste (
    Id                INT IDENTITY(1,1) NOT NULL CONSTRAINT PK_PlanDetalleAjuste PRIMARY KEY,
    PlanDetalleId     INT            NOT NULL,
    AjusteComisionId  INT            NOT NULL,
    Monto             DECIMAL(10,2)  NOT NULL CONSTRAINT CK_PlanDetalleAjuste_Monto CHECK (Monto > 0),
    Fecha             DATE           NOT NULL,
    SedeId            INT            NOT NULL,
    Observacion       VARCHAR(255)   NULL,
    UsuarioId         INT            NULL,
    FechaCreacion     DATETIME       NOT NULL CONSTRAINT DF_PlanDetalleAjuste_FechaCreacion DEFAULT (GETDATE()),
    Estado            BIT            NOT NULL CONSTRAINT DF_PlanDetalleAjuste_Estado DEFAULT (1),
    CONSTRAINT FK_PlanDetalleAjuste_PlanDetalle    FOREIGN KEY (PlanDetalleId)    REFERENCES dbo.plan_detalle (id),
    CONSTRAINT FK_PlanDetalleAjuste_AjusteComision FOREIGN KEY (AjusteComisionId) REFERENCES dbo.AjusteComision (Id),
    CONSTRAINT FK_PlanDetalleAjuste_Sede           FOREIGN KEY (SedeId)           REFERENCES dbo.sede (id),
    CONSTRAINT FK_PlanDetalleAjuste_Usuario        FOREIGN KEY (UsuarioId)        REFERENCES dbo.usuario (id)
);

CREATE NONCLUSTERED INDEX IX_PlanDetalleAjuste_PlanDetalle
    ON dbo.PlanDetalleAjuste (PlanDetalleId) WHERE Estado = 1;
CREATE NONCLUSTERED INDEX IX_PlanDetalleAjuste_SedeFecha
    ON dbo.PlanDetalleAjuste (SedeId, Fecha) WHERE Estado = 1;
CREATE NONCLUSTERED INDEX IX_PlanDetalleAjuste_AjusteComision
    ON dbo.PlanDetalleAjuste (AjusteComisionId);

-- ---------------------------------------------------------------------
-- 4. Pantalla de configuración de comisiones (menú Administración).
--    Se asigna a los roles desde Usuarios → Roles y permisos.
-- ---------------------------------------------------------------------
IF NOT EXISTS (SELECT 1 FROM dbo.Permisos WHERE Url = '/inicio/comisiones')
    INSERT INTO dbo.Permisos (PermisoNombre, Url, Icono)
    VALUES ('Comisiones', '/inicio/comisiones', 'pi pi-sliders-h');

COMMIT TRANSACTION;

-- ROLLBACK;
