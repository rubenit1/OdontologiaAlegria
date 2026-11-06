-- =====================================================================
-- V1 — Baseline del esquema de DBOdontologia (Azure SQL)
--
-- Generado con SqlPackage /Action:Extract desde la BD de produccion.
-- Contiene: tipos de tabla, tablas (PK/FK inline, en orden de dependencia),
-- indices no clusterizados, vistas y extended properties.
--
-- Los stored procedures NO estan aqui: cada uno vive en su R__*.sql
-- para que Flyway los re-aplique solo cuando cambien.
--
-- La BD de produccion ya existe: se marca con `flyway baseline`, no se ejecuta.
-- Este archivo sirve para levantar un entorno nuevo desde cero.
-- =====================================================================

CREATE TABLE [dbo].[preferencia_catalogo] (
    [id]     INT           IDENTITY (1, 1) NOT NULL,
    [nombre] VARCHAR (255) NOT NULL,
    [tipo]   VARCHAR (255) NOT NULL,
    [estado] BIT           DEFAULT ((1)) NOT NULL,
    PRIMARY KEY CLUSTERED ([id] ASC),
    UNIQUE NONCLUSTERED ([nombre] ASC)
);
GO

CREATE TABLE [dbo].[LiquidacionDetalle] (
    [Id]                INT             IDENTITY (1, 1) NOT NULL,
    [LiquidacionId]     INT             NOT NULL,
    [OdontologoId]      INT             NOT NULL,
    [PacienteId]        INT             NULL,
    [PacienteNombre]    VARCHAR (255)   NOT NULL,
    [TratamientoId]     INT             NULL,
    [TratamientoDesc]   VARCHAR (255)   NULL,
    [Valor]             DECIMAL (10, 2) DEFAULT ((0)) NOT NULL,
    [Abono]             DECIMAL (10, 2) DEFAULT ((0)) NOT NULL,
    [Saldo]             DECIMAL (10, 2) DEFAULT ((0)) NOT NULL,
    [MetodoPagoId]      INT             NULL,
    [RequiereFactura]   BIT             DEFAULT ((0)) NOT NULL,
    [MontoFactura]      DECIMAL (10, 2) NULL,
    [BaseHonorario]     DECIMAL (10, 2) DEFAULT ((0)) NOT NULL,
    [MontoDoctor]       DECIMAL (10, 2) DEFAULT ((0)) NOT NULL,
    [MontoClinica]      DECIMAL (10, 2) DEFAULT ((0)) NOT NULL,
    [ComisionReferente] DECIMAL (10, 2) NULL,
    [EsManual]          BIT             DEFAULT ((0)) NOT NULL,
    [PlanDetalleId]     INT             NULL,
    [PagoId]            INT             NULL,
    PRIMARY KEY CLUSTERED ([Id] ASC)
);
GO

CREATE TABLE [dbo].[odontologo_sede] (
    [odontologo_id] INT NOT NULL,
    [sede_id]       INT NOT NULL,
    [estado]        BIT DEFAULT ((1)) NULL,
    PRIMARY KEY CLUSTERED ([odontologo_id] ASC, [sede_id] ASC)
);
GO

CREATE TABLE [dbo].[cat_estatus_plan] (
    [id]          INT           NOT NULL,
    [nombre]      VARCHAR (50)  NOT NULL,
    [descripcion] VARCHAR (200) NULL,
    [activo]      BIT           DEFAULT ((1)) NULL,
    PRIMARY KEY CLUSTERED ([id] ASC),
    UNIQUE NONCLUSTERED ([nombre] ASC)
);
GO

CREATE TABLE [dbo].[motivo_cita] (
    [id]     INT           IDENTITY (1, 1) NOT NULL,
    [nombre] VARCHAR (255) NOT NULL,
    [estado] BIT           DEFAULT ((1)) NOT NULL,
    PRIMARY KEY CLUSTERED ([id] ASC),
    UNIQUE NONCLUSTERED ([nombre] ASC)
);
GO

CREATE TABLE [dbo].[usuario] (
    [id]                INT           IDENTITY (1, 1) NOT NULL,
    [nombre_usuario]    VARCHAR (255) NOT NULL,
    [password_hash]     VARCHAR (255) NOT NULL,
    [rol_id]            INT           NOT NULL,
    [email]             VARCHAR (255) NOT NULL,
    [estado]            BIT           DEFAULT ((1)) NOT NULL,
    [ultimo_acceso]     DATETIME      NULL,
    [fecha_creacion]    DATETIME      DEFAULT (getdate()) NULL,
    [intentos_fallidos] INT           DEFAULT ((0)) NOT NULL,
    [bloqueado_hasta]   DATETIME2 (7) NULL,
    PRIMARY KEY CLUSTERED ([id] ASC),
    UNIQUE NONCLUSTERED ([email] ASC),
    UNIQUE NONCLUSTERED ([nombre_usuario] ASC)
);
GO

CREATE TABLE [dbo].[pieza_dental] (
    [id]         INT           IDENTITY (1, 1) NOT NULL,
    [codigo_fdi] VARCHAR (10)  NOT NULL,
    [nombre]     VARCHAR (255) NULL,
    [cuadrante]  INT           NULL,
    [estado]     BIT           DEFAULT ((1)) NOT NULL,
    PRIMARY KEY CLUSTERED ([id] ASC),
    UNIQUE NONCLUSTERED ([codigo_fdi] ASC)
);
GO

CREATE TABLE [dbo].[plan_tratamiento] (
    [id]                 INT             IDENTITY (1, 1) NOT NULL,
    [paciente_id]        INT             NOT NULL,
    [estatus_plan_id]    INT             DEFAULT ((1)) NOT NULL,
    [nombre_plan]        VARCHAR (100)   DEFAULT ('Plan de Tratamiento') NULL,
    [observaciones]      VARCHAR (500)   NULL,
    [total_bruto]        DECIMAL (18, 2) DEFAULT ((0.00)) NULL,
    [total_descuento]    DECIMAL (18, 2) DEFAULT ((0.00)) NULL,
    [total_final]        DECIMAL (18, 2) DEFAULT ((0.00)) NULL,
    [usuario_creador_id] INT             NOT NULL,
    [fecha_creacion]     DATETIME        DEFAULT (getdate()) NULL,
    [fecha_cierre]       DATETIME        NULL,
    [activo]             BIT             DEFAULT ((1)) NOT NULL,
    [fecha_borrado]      DATETIME        NULL,
    [usuario_borro_id]   INT             NULL,
    PRIMARY KEY CLUSTERED ([id] ASC)
);
GO

CREATE TABLE [dbo].[plan_detalle] (
    [id]                        INT             IDENTITY (1, 1) NOT NULL,
    [plan_tratamiento_id]       INT             NOT NULL,
    [tratamiento_catalogo_id]   INT             NOT NULL,
    [nivel_precio_seleccionado] INT             DEFAULT ((1)) NULL,
    [precio_unitario_base]      DECIMAL (18, 2) NOT NULL,
    [descuento_porcentaje]      DECIMAL (5, 2)  DEFAULT ((0.00)) NULL,
    [descuento_monto]           DECIMAL (18, 2) DEFAULT ((0.00)) NULL,
    [motivo_descuento]          VARCHAR (255)   NULL,
    [usuario_autorizo_id]       INT             NULL,
    [estatus_detalle_id]        INT             DEFAULT ((1)) NOT NULL,
    [medico_asignado_id]        INT             NULL,
    [cantidad]                  INT             DEFAULT ((1)) NULL,
    [subtotal_final]            DECIMAL (18, 2) NOT NULL,
    [activo]                    BIT             DEFAULT ((1)) NOT NULL,
    [fecha_borrado]             DATETIME        NULL,
    PRIMARY KEY CLUSTERED ([id] ASC)
);
GO

CREATE TABLE [dbo].[pago_bk_20260626] (
    [id]                        INT             IDENTITY (1, 1) NOT NULL,
    [paciente_id]               INT             NOT NULL,
    [plan_id]                   INT             NULL,
    [metodo_pago_id]            INT             NOT NULL,
    [estado_pago_id]            INT             NOT NULL,
    [monto]                     DECIMAL (12, 2) NOT NULL,
    [fecha_pago]                DATETIME        NULL,
    [referencia_externa]        VARCHAR (255)   NULL,
    [registrado_por_usuario_id] INT             NOT NULL
);
GO

CREATE TABLE [dbo].[recordatorio_log] (
    [id]         INT            IDENTITY (1, 1) NOT NULL,
    [cita_id]    INT            NOT NULL,
    [tipo]       VARCHAR (20)   NOT NULL,
    [canal]      VARCHAR (10)   DEFAULT ('EMAIL') NOT NULL,
    [enviado_en] DATETIME       DEFAULT (getdate()) NOT NULL,
    [exitoso]    BIT            DEFAULT ((1)) NOT NULL,
    [error_msg]  NVARCHAR (500) NULL,
    PRIMARY KEY CLUSTERED ([id] ASC)
);
GO

CREATE TABLE [dbo].[sugerencia_tratamiento_matriz] (
    [id]                             INT           IDENTITY (1, 1) NOT NULL,
    [tratamiento_catalogo_id]        INT           NOT NULL,
    [vitalidad_dental_id]            INT           NULL,
    [nivel_caries_id]                INT           NULL,
    [requiere_resto_radicular]       BIT           NULL,
    [requiere_fractura]              BIT           NULL,
    [requiere_ausente]               BIT           NULL,
    [requiere_retenido]              BIT           NULL,
    [requiere_infeccion_periapical]  BIT           NULL,
    [requiere_infeccion_periodontal] BIT           NULL,
    [es_obligatorio]                 BIT           DEFAULT ((0)) NOT NULL,
    [orden_prioridad]                INT           DEFAULT ((999)) NULL,
    [descripcion_regla]              VARCHAR (MAX) NULL,
    [estado]                         BIT           DEFAULT ((1)) NOT NULL,
    PRIMARY KEY CLUSTERED ([id] ASC)
);
GO

CREATE TABLE [dbo].[paciente_seguro] (
    [id]             INT           IDENTITY (1, 1) NOT NULL,
    [paciente_id]    INT           NOT NULL,
    [aseguradora_id] INT           NOT NULL,
    [numero_poliza]  VARCHAR (255) NOT NULL,
    [titular_poliza] VARCHAR (255) NOT NULL,
    [estado]         BIT           DEFAULT ((1)) NOT NULL,
    PRIMARY KEY CLUSTERED ([id] ASC)
);
GO

CREATE TABLE [dbo].[odontologo_especialidad] (
    [odontologo_id]   INT NOT NULL,
    [especialidad_id] INT NOT NULL,
    [estado]          BIT DEFAULT ((1)) NULL,
    PRIMARY KEY CLUSTERED ([odontologo_id] ASC, [especialidad_id] ASC)
);
GO

CREATE TABLE [dbo].[tipo_sangre] (
    [id]     INT           IDENTITY (1, 1) NOT NULL,
    [nombre] VARCHAR (255) NOT NULL,
    [estado] BIT           DEFAULT ((1)) NOT NULL,
    PRIMARY KEY CLUSTERED ([id] ASC),
    UNIQUE NONCLUSTERED ([nombre] ASC)
);
GO

CREATE TABLE [dbo].[sede] (
    [id]        INT           IDENTITY (1, 1) NOT NULL,
    [nombre]    VARCHAR (255) NOT NULL,
    [direccion] VARCHAR (255) NOT NULL,
    [estado]    BIT           DEFAULT ((1)) NOT NULL,
    PRIMARY KEY CLUSTERED ([id] ASC),
    UNIQUE NONCLUSTERED ([nombre] ASC)
);
GO

CREATE TABLE [dbo].[odontograma_infeccion] (
    [odontograma_id]    INT NOT NULL,
    [tipo_infeccion_id] INT NOT NULL,
    CONSTRAINT [PK_odontograma_infeccion] PRIMARY KEY CLUSTERED ([odontograma_id] ASC, [tipo_infeccion_id] ASC)
);
GO

CREATE TABLE [dbo].[odontograma] (
    [id]                        INT           IDENTITY (1, 1) NOT NULL,
    [exploracion_id]            INT           NOT NULL,
    [pieza_dental_id]           INT           NOT NULL,
    [nivel_dolor]               INT           DEFAULT ((0)) NOT NULL,
    [observaciones]             VARCHAR (MAX) NULL,
    [estado]                    BIT           DEFAULT ((1)) NOT NULL,
    [creado_por_usuario_id]     INT           NULL,
    [fecha_creacion]            DATETIME      DEFAULT (getdate()) NULL,
    [modificado_por_usuario_id] INT           NULL,
    [fecha_modificacion]        DATETIME      NULL,
    PRIMARY KEY CLUSTERED ([id] ASC),
    CONSTRAINT [CHK_nivel_dolor] CHECK ([nivel_dolor]>=(0) AND [nivel_dolor]<=(4)),
    CONSTRAINT [UQ_odontograma_exploracion_pieza] UNIQUE NONCLUSTERED ([exploracion_id] ASC, [pieza_dental_id] ASC)
);
GO

CREATE TABLE [dbo].[radiografia] (
    [id]                    INT            IDENTITY (1, 1) NOT NULL,
    [exploracion_id]        INT            NOT NULL,
    [dientes_incluidos]     VARCHAR (100)  NULL,
    [blob_name]             VARCHAR (200)  NULL,
    [fecha]                 DATETIME       DEFAULT (getdate()) NOT NULL,
    [estado]                BIT            DEFAULT ((1)) NOT NULL,
    [creado_por_usuario_id] INT            NULL,
    [fecha_creacion]        DATETIME       DEFAULT (getdate()) NOT NULL,
    [observaciones]         NVARCHAR (MAX) NULL,
    [categoria]             VARCHAR (20)   NOT NULL,
    PRIMARY KEY CLUSTERED ([id] ASC),
    CONSTRAINT [CHK_categoria] CHECK ([categoria]='Mandibula' OR [categoria]='Maxilar')
);
GO

CREATE TABLE [dbo].[pago_aplicacion] (
    [pago_id]         INT             NOT NULL,
    [plan_detalle_id] INT             NOT NULL,
    [monto_aplicado]  DECIMAL (12, 2) NOT NULL,
    PRIMARY KEY CLUSTERED ([pago_id] ASC, [plan_detalle_id] ASC)
);
GO

CREATE TABLE [dbo].[historial_clinico] (
    [id]              INT      IDENTITY (1, 1) NOT NULL,
    [cita_id]         INT      NOT NULL,
    [paciente_id]     INT      NOT NULL,
    [odontologo_id]   INT      NOT NULL,
    [motivo_consulta] TEXT     NOT NULL,
    [diagnostico]     TEXT     NOT NULL,
    [observaciones]   TEXT     NULL,
    [fecha_creacion]  DATETIME DEFAULT (getdate()) NULL,
    PRIMARY KEY CLUSTERED ([id] ASC),
    UNIQUE NONCLUSTERED ([cita_id] ASC)
);
GO

CREATE TABLE [dbo].[nota_evolucion] (
    [id]            INT             IDENTITY (1, 1) NOT NULL,
    [cita_id]       INT             NOT NULL,
    [paciente_id]   INT             NOT NULL,
    [odontologo_id] INT             NOT NULL,
    [subjetivo]     NVARCHAR (2000) NULL,
    [objetivo]      NVARCHAR (2000) NULL,
    [evaluacion]    NVARCHAR (2000) NULL,
    [plan]          NVARCHAR (2000) NULL,
    [created_at]    DATETIME        DEFAULT (getdate()) NOT NULL,
    [updated_at]    DATETIME        DEFAULT (getdate()) NOT NULL,
    PRIMARY KEY CLUSTERED ([id] ASC),
    CONSTRAINT [UQ_nota_evolucion_cita] UNIQUE NONCLUSTERED ([cita_id] ASC)
);
GO

CREATE TABLE [dbo].[OdontologoLiquidacion] (
    [Id]                     INT            IDENTITY (1, 1) NOT NULL,
    [OdontologoId]           INT            NOT NULL,
    [Modelo]                 VARCHAR (20)   DEFAULT ('ESTANDAR') NOT NULL,
    [PorcentajeDoctor]       DECIMAL (5, 2) NULL,
    [ReferenteOdontologoId]  INT            NULL,
    [PorcentajeReferente]    DECIMAL (5, 2) NULL,
    [FechaModificacion]      DATETIME       DEFAULT (getdate()) NOT NULL,
    [ModificadoPorUsuarioId] INT            NULL,
    [Estado]                 BIT            DEFAULT ((1)) NOT NULL,
    PRIMARY KEY CLUSTERED ([Id] ASC)
);
GO

CREATE TABLE [dbo].[receta] (
    [id]                     INT             IDENTITY (1, 1) NOT NULL,
    [paciente_id]            INT             NOT NULL,
    [odontologo_id]          INT             NOT NULL,
    [cita_id]                INT             NULL,
    [fecha]                  DATE            DEFAULT (CONVERT([date],getdate())) NOT NULL,
    [diagnostico]            NVARCHAR (500)  NULL,
    [indicaciones_generales] NVARCHAR (1000) NULL,
    [estado]                 VARCHAR (10)    DEFAULT ('ACTIVA') NOT NULL,
    [created_at]             DATETIME        DEFAULT (getdate()) NOT NULL,
    [codigo_verificacion]    VARCHAR (20)    NULL,
    [hash_contenido]         VARCHAR (64)    NULL,
    PRIMARY KEY CLUSTERED ([id] ASC)
);
GO

CREATE TABLE [dbo].[expediente_paciente] (
    [id]                  INT      IDENTITY (1, 1) NOT NULL,
    [paciente_id]         INT      NOT NULL,
    [notas_generales]     TEXT     NULL,
    [fecha_actualizacion] DATETIME DEFAULT (getdate()) NULL,
    PRIMARY KEY CLUSTERED ([id] ASC),
    UNIQUE NONCLUSTERED ([paciente_id] ASC)
);
GO

CREATE TABLE [dbo].[password_reset_tokens] (
    [Id]        INT           IDENTITY (1, 1) NOT NULL,
    [UsuarioId] INT           NOT NULL,
    [Token]     NVARCHAR (64) NOT NULL,
    [ExpiraEn]  DATETIME2 (7) NOT NULL,
    [Usado]     BIT           DEFAULT ((0)) NOT NULL,
    [CreadoEn]  DATETIME2 (7) DEFAULT (getutcdate()) NOT NULL,
    PRIMARY KEY CLUSTERED ([Id] ASC)
);
GO

CREATE TABLE [dbo].[consultorio] (
    [id]      INT           IDENTITY (1, 1) NOT NULL,
    [sede_id] INT           NOT NULL,
    [nombre]  VARCHAR (255) NOT NULL,
    [estado]  BIT           DEFAULT ((1)) NOT NULL,
    PRIMARY KEY CLUSTERED ([id] ASC)
);
GO

CREATE TABLE [dbo].[tipo_mordida] (
    [id]     INT          IDENTITY (1, 1) NOT NULL,
    [nombre] VARCHAR (50) NOT NULL,
    [estado] BIT          DEFAULT ((1)) NOT NULL,
    PRIMARY KEY CLUSTERED ([id] ASC),
    UNIQUE NONCLUSTERED ([nombre] ASC)
);
GO

CREATE TABLE [dbo].[tipo_radiografia] (
    [id]     INT           IDENTITY (1, 1) NOT NULL,
    [nombre] VARCHAR (100) NOT NULL,
    [estado] BIT           DEFAULT ((1)) NOT NULL,
    PRIMARY KEY CLUSTERED ([id] ASC),
    UNIQUE NONCLUSTERED ([nombre] ASC)
);
GO

CREATE TABLE [dbo].[historia_odontologica] (
    [id]                            INT            IDENTITY (1, 1) NOT NULL,
    [paciente_id]                   INT            NOT NULL,
    [experiencia_anterior]          VARCHAR (20)   NULL,
    [motivo_emergencia]             BIT            DEFAULT ((0)) NOT NULL,
    [motivo_consulta_general]       BIT            DEFAULT ((0)) NOT NULL,
    [motivo_implantes]              BIT            DEFAULT ((0)) NOT NULL,
    [motivo_rehabilitacion]         BIT            DEFAULT ((0)) NOT NULL,
    [motivo_ortodoncia]             BIT            DEFAULT ((0)) NOT NULL,
    [motivo_cirugia]                BIT            DEFAULT ((0)) NOT NULL,
    [motivo_estetica]               BIT            DEFAULT ((0)) NOT NULL,
    [motivo_operatoria]             BIT            DEFAULT ((0)) NOT NULL,
    [motivo_endodoncia]             BIT            DEFAULT ((0)) NOT NULL,
    [motivo_periodoncia]            BIT            DEFAULT ((0)) NOT NULL,
    [motivo_laser]                  BIT            DEFAULT ((0)) NOT NULL,
    [satisfecho_apariencia]         BIT            NULL,
    [satisfecho_apariencia_desc]    VARCHAR (500)  NULL,
    [presenta_dolor]                BIT            NULL,
    [sensibilidad_frio_calor_dulce] BIT            NULL,
    [sangrado_encias]               BIT            NULL,
    [mal_sabor_aliento]             BIT            NULL,
    [dientes_flojos_movilidad]      BIT            NULL,
    [comida_atrapada]               BIT            NULL,
    [aprieta_rechina_dientes]       BIT            NULL,
    [respira_nariz]                 BIT            NULL,
    [cepillado_diario]              INT            NULL,
    [usa_hilo_dental]               BIT            NULL,
    [observaciones]                 VARCHAR (1000) NULL,
    [estado]                        BIT            DEFAULT ((1)) NOT NULL,
    [usuario_creacion]              VARCHAR (60)   NULL,
    [fecha_creacion]                DATETIME2 (7)  DEFAULT (getdate()) NOT NULL,
    [usuario_modifico]              VARCHAR (60)   NULL,
    [fecha_modifico]                DATETIME2 (7)  NULL,
    PRIMARY KEY CLUSTERED ([id] ASC)
);
GO

CREATE TABLE [dbo].[tipo_infeccion] (
    [id]     INT          IDENTITY (1, 1) NOT NULL,
    [nombre] VARCHAR (50) NOT NULL,
    [estado] BIT          DEFAULT ((1)) NOT NULL,
    PRIMARY KEY CLUSTERED ([id] ASC),
    UNIQUE NONCLUSTERED ([nombre] ASC)
);
GO

CREATE TABLE [dbo].[cat_estatus_detalle] (
    [id]     INT          NOT NULL,
    [nombre] VARCHAR (50) NOT NULL,
    [activo] BIT          DEFAULT ((1)) NULL,
    PRIMARY KEY CLUSTERED ([id] ASC),
    UNIQUE NONCLUSTERED ([nombre] ASC)
);
GO

CREATE TABLE [dbo].[paciente_medicamento_actual] (
    [paciente_id]    INT           NOT NULL,
    [medicamento_id] INT           NOT NULL,
    [dosis]          VARCHAR (255) NULL,
    [frecuencia]     VARCHAR (255) NULL,
    [estado]         BIT           DEFAULT ((1)) NOT NULL,
    PRIMARY KEY CLUSTERED ([paciente_id] ASC, [medicamento_id] ASC)
);
GO

CREATE TABLE [dbo].[paciente_padecimiento] (
    [paciente_id]                 INT            NOT NULL,
    [padecimiento_id]             INT            NOT NULL,
    [observacion]                 TEXT           NULL,
    [estado]                      BIT            DEFAULT ((1)) NOT NULL,
    [diabetes_valor_preprandial]  DECIMAL (5, 2) NULL,
    [diabetes_valor_postprandial] DECIMAL (5, 2) NULL,
    [presion_tipo]                VARCHAR (20)   NULL,
    [presion_rango_actual]        VARCHAR (20)   NULL,
    [presion_controlado]          BIT            NULL,
    [presion_control_descripcion] VARCHAR (500)  NULL,
    PRIMARY KEY CLUSTERED ([paciente_id] ASC, [padecimiento_id] ASC)
);
GO

CREATE TABLE [dbo].[paciente_facturacion] (
    [id]                INT           IDENTITY (1, 1) NOT NULL,
    [paciente_id]       INT           NOT NULL,
    [nombre_factura]    VARCHAR (255) NOT NULL,
    [nit]               VARCHAR (20)  NOT NULL,
    [direccion_factura] VARCHAR (255) NOT NULL,
    [es_predeterminado] BIT           DEFAULT ((1)) NULL,
    PRIMARY KEY CLUSTERED ([id] ASC)
);
GO

CREATE TABLE [dbo].[cierre_caja_detalle] (
    [id]             INT             IDENTITY (1, 1) NOT NULL,
    [cierre_id]      INT             NOT NULL,
    [metodo_pago_id] INT             NOT NULL,
    [total]          DECIMAL (12, 2) NOT NULL,
    [cantidad]       INT             NOT NULL,
    PRIMARY KEY CLUSTERED ([id] ASC)
);
GO

CREATE TABLE [dbo].[odontograma_superficie] (
    [odontograma_id]       INT NOT NULL,
    [superficie_dental_id] INT NOT NULL,
    CONSTRAINT [PK_odontograma_superficie] PRIMARY KEY CLUSTERED ([odontograma_id] ASC, [superficie_dental_id] ASC)
);
GO

CREATE TABLE [dbo].[medicamento_catalogo] (
    [id]                   INT            IDENTITY (1, 1) NOT NULL,
    [nombre_generico]      VARCHAR (255)  NOT NULL,
    [nombre_comercial]     VARCHAR (255)  NULL,
    [estado]               BIT            DEFAULT ((1)) NOT NULL,
    [grupo_id]             INT            NULL,
    [dosis_json]           NVARCHAR (500) NULL,
    [frecuencia_json]      NVARCHAR (500) NULL,
    [dias_maximos]         INT            NULL,
    [advertencia_auto]     NVARCHAR (MAX) NULL,
    [instruccion_auto]     NVARCHAR (MAX) NULL,
    [requiere_acompanante] BIT            DEFAULT ((0)) NOT NULL,
    [es_ansiolisis_ligera] BIT            DEFAULT ((0)) NOT NULL,
    PRIMARY KEY CLUSTERED ([id] ASC)
);
GO

CREATE TABLE [dbo].[resultado_confirmacion] (
    [id]     INT           IDENTITY (1, 1) NOT NULL,
    [nombre] VARCHAR (255) NOT NULL,
    [estado] BIT           DEFAULT ((1)) NOT NULL,
    PRIMARY KEY CLUSTERED ([id] ASC),
    UNIQUE NONCLUSTERED ([nombre] ASC)
);
GO

CREATE TABLE [dbo].[paciente_alergia_medicamento] (
    [paciente_id]        INT  NOT NULL,
    [medicamento_id]     INT  NOT NULL,
    [reaccion_observada] TEXT NULL,
    [estado]             BIT  DEFAULT ((1)) NOT NULL,
    PRIMARY KEY CLUSTERED ([paciente_id] ASC, [medicamento_id] ASC)
);
GO

CREATE TABLE [dbo].[odontograma_tratamiento_sugerido] (
    [id]                      INT           IDENTITY (1, 1) NOT NULL,
    [odontograma_id]          INT           NOT NULL,
    [tratamiento_catalogo_id] INT           NOT NULL,
    [prioridad]               INT           DEFAULT ((1)) NOT NULL,
    [notas]                   VARCHAR (MAX) NULL,
    [estado]                  BIT           DEFAULT ((1)) NOT NULL,
    PRIMARY KEY CLUSTERED ([id] ASC),
    CONSTRAINT [CHK_prioridad] CHECK ([prioridad]>=(1) AND [prioridad]<=(3))
);
GO

CREATE TABLE [dbo].[categoria_tratamiento] (
    [id]          INT           IDENTITY (1, 1) NOT NULL,
    [nombre]      VARCHAR (100) NOT NULL,
    [descripcion] VARCHAR (500) NULL,
    [activo]      BIT           DEFAULT ((1)) NULL,
    PRIMARY KEY CLUSTERED ([id] ASC),
    UNIQUE NONCLUSTERED ([nombre] ASC)
);
GO

CREATE TABLE [dbo].[estado_civil] (
    [id]     INT           IDENTITY (1, 1) NOT NULL,
    [nombre] VARCHAR (255) NOT NULL,
    [estado] BIT           DEFAULT ((1)) NOT NULL,
    PRIMARY KEY CLUSTERED ([id] ASC),
    UNIQUE NONCLUSTERED ([nombre] ASC)
);
GO

CREATE TABLE [dbo].[radiografia_backup_20251217] (
    [id]                    INT           IDENTITY (1, 1) NOT NULL,
    [exploracion_id]        INT           NOT NULL,
    [tipo_radiografia_id]   INT           NOT NULL,
    [dientes_incluidos]     VARCHAR (100) NULL,
    [archivo_url]           VARCHAR (200) NULL,
    [fecha]                 DATETIME      NOT NULL,
    [estado]                BIT           NOT NULL,
    [creado_por_usuario_id] INT           NULL,
    [fecha_creacion]        DATETIME      NOT NULL
);
GO

CREATE TABLE [dbo].[cierre_caja] (
    [id]                INT             IDENTITY (1, 1) NOT NULL,
    [fecha]             DATE            NOT NULL,
    [total_general]     DECIMAL (12, 2) NOT NULL,
    [cantidad_pagos]    INT             NOT NULL,
    [efectivo_esperado] DECIMAL (12, 2) NOT NULL,
    [efectivo_contado]  DECIMAL (12, 2) NOT NULL,
    [diferencia]        DECIMAL (12, 2) NOT NULL,
    [observaciones]     NVARCHAR (500)  NULL,
    [usuario_id]        INT             NOT NULL,
    [fecha_cierre]      DATETIME        DEFAULT (getdate()) NOT NULL,
    PRIMARY KEY CLUSTERED ([id] ASC),
    CONSTRAINT [UQ_cierre_caja_fecha] UNIQUE NONCLUSTERED ([fecha] ASC)
);
GO

CREATE TABLE [dbo].[padecimiento_catalogo] (
    [id]          INT           IDENTITY (1, 1) NOT NULL,
    [nombre]      VARCHAR (255) NOT NULL,
    [descripcion] TEXT          NULL,
    [estado]      BIT           DEFAULT ((1)) NOT NULL,
    PRIMARY KEY CLUSTERED ([id] ASC),
    UNIQUE NONCLUSTERED ([nombre] ASC)
);
GO

CREATE TABLE [dbo].[material] (
    [id]         INT           IDENTITY (1, 1) NOT NULL,
    [nombre]     VARCHAR (255) NOT NULL,
    [estado]     BIT           DEFAULT ((1)) NOT NULL,
    [calidad_id] INT           NULL,
    PRIMARY KEY CLUSTERED ([id] ASC),
    UNIQUE NONCLUSTERED ([nombre] ASC)
);
GO

CREATE TABLE [dbo].[LiquidacionDetalle_bk_20260625] (
    [Id]                INT             IDENTITY (1, 1) NOT NULL,
    [LiquidacionId]     INT             NOT NULL,
    [OdontologoId]      INT             NOT NULL,
    [PacienteId]        INT             NULL,
    [PacienteNombre]    VARCHAR (255)   NOT NULL,
    [TratamientoId]     INT             NULL,
    [TratamientoDesc]   VARCHAR (255)   NULL,
    [Valor]             DECIMAL (10, 2) NOT NULL,
    [Abono]             DECIMAL (10, 2) NOT NULL,
    [Saldo]             DECIMAL (10, 2) NOT NULL,
    [MetodoPagoId]      INT             NULL,
    [RequiereFactura]   BIT             NOT NULL,
    [MontoFactura]      DECIMAL (10, 2) NULL,
    [BaseHonorario]     DECIMAL (10, 2) NOT NULL,
    [MontoDoctor]       DECIMAL (10, 2) NOT NULL,
    [MontoClinica]      DECIMAL (10, 2) NOT NULL,
    [ComisionReferente] DECIMAL (10, 2) NULL,
    [EsManual]          BIT             NOT NULL
);
GO

CREATE TABLE [dbo].[superficie_dental] (
    [id]     INT          IDENTITY (1, 1) NOT NULL,
    [nombre] VARCHAR (50) NOT NULL,
    [estado] BIT          DEFAULT ((1)) NOT NULL,
    PRIMARY KEY CLUSTERED ([id] ASC),
    UNIQUE NONCLUSTERED ([nombre] ASC)
);
GO

CREATE TABLE [dbo].[exploracion_clinica] (
    [id]                             INT           IDENTITY (1, 1) NOT NULL,
    [cita_id]                        INT           NOT NULL,
    [paciente_id]                    INT           NOT NULL,
    [fecha]                          DATETIME      DEFAULT (getdate()) NOT NULL,
    [palpacion_temporales_maseteros] VARCHAR (MAX) NULL,
    [palpacion_atm]                  VARCHAR (MAX) NULL,
    [palpacion_cervicales]           VARCHAR (MAX) NULL,
    [guia_canina_derecha]            VARCHAR (MAX) NULL,
    [guia_canina_izquierda]          VARCHAR (MAX) NULL,
    [guia_anterior]                  VARCHAR (MAX) NULL,
    [tipo_mordida_id]                INT           NULL,
    [tejidos_blandos_hallazgo]       VARCHAR (100) NULL,
    [tejidos_blandos_obs]            VARCHAR (MAX) NULL,
    [encias_hallazgo]                VARCHAR (100) NULL,
    [encias_obs]                     VARCHAR (MAX) NULL,
    [lengua_hallazgo]                VARCHAR (100) NULL,
    [lengua_obs]                     VARCHAR (MAX) NULL,
    [paladar_hallazgo]               VARCHAR (100) NULL,
    [paladar_obs]                    VARCHAR (MAX) NULL,
    [piso_boca_hallazgo]             VARCHAR (100) NULL,
    [piso_boca_obs]                  VARCHAR (MAX) NULL,
    [requiere_escaneo]               BIT           DEFAULT ((0)) NOT NULL,
    [requiere_rehabilitacion]        BIT           DEFAULT ((0)) NOT NULL,
    [requiere_ortodoncia]            BIT           DEFAULT ((0)) NOT NULL,
    [requiere_ateneo]                BIT           DEFAULT ((0)) NOT NULL,
    [estudios_complementarios]       VARCHAR (MAX) NULL,
    [estado]                         BIT           DEFAULT ((1)) NOT NULL,
    [creado_por_usuario_id]          INT           NULL,
    [fecha_creacion]                 DATETIME      DEFAULT (getdate()) NULL,
    [modificado_por_usuario_id]      INT           NULL,
    [fecha_modificacion]             DATETIME      NULL,
    PRIMARY KEY CLUSTERED ([id] ASC),
    CONSTRAINT [UQ_exploracion_cita] UNIQUE NONCLUSTERED ([cita_id] ASC)
);
GO

CREATE TABLE [dbo].[antecedente_medico] (
    [id]                                INT             IDENTITY (1, 1) NOT NULL,
    [paciente_id]                       INT             NOT NULL,
    [enf_sistemicas]                    BIT             DEFAULT ((0)) NOT NULL,
    [enf_sistemicas_desc]               NVARCHAR (1000) NULL,
    [medicamentos_regular]              NVARCHAR (1000) NULL,
    [trat_bifosfonatos]                 BIT             DEFAULT ((0)) NOT NULL,
    [trat_bifosfonatos_desc]            NVARCHAR (1000) NULL,
    [alergias]                          BIT             DEFAULT ((0)) NOT NULL,
    [alergias_desc]                     NVARCHAR (1000) NULL,
    [embarazada]                        BIT             NULL,
    [embarazada_meses]                  INT             NULL,
    [habitos_fuma]                      BIT             DEFAULT ((0)) NOT NULL,
    [habitos_alcohol]                   BIT             DEFAULT ((0)) NOT NULL,
    [habitos_unas]                      BIT             DEFAULT ((0)) NOT NULL,
    [habitos_rechina]                   BIT             DEFAULT ((0)) NOT NULL,
    [habitos_sustancias]                BIT             DEFAULT ((0)) NOT NULL,
    [habitos_otro_desc]                 NVARCHAR (500)  NULL,
    [dolor_cabeza]                      BIT             DEFAULT ((0)) NOT NULL,
    [dolor_oido]                        BIT             DEFAULT ((0)) NOT NULL,
    [dolor_oido_desc]                   NVARCHAR (500)  NULL,
    [dolor_cuello]                      BIT             DEFAULT ((0)) NOT NULL,
    [dolor_cuello_desc]                 NVARCHAR (500)  NULL,
    [estado]                            BIT             DEFAULT ((1)) NOT NULL,
    [usuario_creacion]                  VARCHAR (60)    NULL,
    [fecha_creacion]                    DATETIME2 (7)   DEFAULT (sysutcdatetime()) NOT NULL,
    [usuario_modifico]                  VARCHAR (60)    NULL,
    [fecha_modifico]                    DATETIME2 (7)   NULL,
    [diabetes]                          BIT             CONSTRAINT [DEFAULT_antecedente_medico_diabetes] DEFAULT ((0)) NOT NULL,
    [diabetes_obs]                      VARCHAR (50)    NULL,
    [cardiopatias]                      VARCHAR (300)   NULL,
    [problemas_hepaticos_renales]       VARCHAR (300)   NULL,
    [alteraciones_sanguineas]           VARCHAR (300)   NULL,
    [alteraciones_hormonales]           VARCHAR (300)   NULL,
    [osteoporosis]                      VARCHAR (300)   NULL,
    [artitis_reumatismo]                VARCHAR (300)   NULL,
    [gastritis_reflujo_desc]            VARCHAR (300)   NULL,
    [problemas_nerviosos_desc]          VARCHAR (300)   NULL,
    [asma_problemas_respiratorios_desc] VARCHAR (300)   NULL,
    [presion_arterial]                  BIT             CONSTRAINT [DF_antecedente_medico_Presion_Arterial] DEFAULT ((0)) NOT NULL,
    [Presion_Arterial_Observaciones]    VARCHAR (300)   NULL,
    [diabetes_valor_preprandial]        DECIMAL (5, 2)  NULL,
    [diabetes_valor_postprandial]       DECIMAL (5, 2)  NULL,
    [presion_tipo]                      VARCHAR (20)    NULL,
    [presion_rango_actual]              VARCHAR (20)    NULL,
    [presion_controlado]                BIT             NULL,
    [presion_control_descripcion]       VARCHAR (500)   NULL,
    [dolor_cabeza_region_frontal]       BIT             NULL,
    [dolor_cabeza_region_temporal]      BIT             NULL,
    [dolor_cabeza_region_occipital]     BIT             NULL,
    [dolor_cabeza_frecuencia]           VARCHAR (100)   NULL,
    [otros_padecimientos_desc]          VARCHAR (500)   NULL,
    PRIMARY KEY CLUSTERED ([id] ASC),
    CONSTRAINT [uq_antecedente_medico_paciente] UNIQUE NONCLUSTERED ([paciente_id] ASC)
);
GO

CREATE TABLE [dbo].[tratamiento_catalogo_bk_20260624] (
    [id]                        INT             IDENTITY (1, 1) NOT NULL,
    [categoria_id]              INT             NOT NULL,
    [nombre]                    VARCHAR (255)   NOT NULL,
    [descripcion]               VARCHAR (1000)  NULL,
    [precio]                    DECIMAL (18, 2) NULL,
    [activo]                    BIT             NULL,
    [fecha_creacion]            DATETIME        NULL,
    [fecha_modificacion]        DATETIME        NULL,
    [modificado_por_usuario_id] INT             NULL
);
GO

CREATE TABLE [dbo].[contacto_emergencia] (
    [id]          INT           IDENTITY (1, 1) NOT NULL,
    [paciente_id] INT           NOT NULL,
    [nombre]      VARCHAR (255) NOT NULL,
    [parentesco]  VARCHAR (255) NOT NULL,
    [telefono]    INT           NOT NULL,
    [estado]      BIT           NOT NULL,
    PRIMARY KEY CLUSTERED ([id] ASC)
);
GO

CREATE TABLE [dbo].[agenda_bloqueo] (
    [id]                    INT           IDENTITY (1, 1) NOT NULL,
    [odontologo_id]         INT           NOT NULL,
    [sede_id]               INT           NOT NULL,
    [consultorio_id]        INT           NULL,
    [fecha_inicio]          DATETIME      NOT NULL,
    [fecha_fin]             DATETIME      NOT NULL,
    [motivo]                VARCHAR (255) NULL,
    [creado_por_usuario_id] INT           NULL,
    [estado_activo]         BIT           NOT NULL,
    [fecha_modificacion]    DATETIME      NULL,
    PRIMARY KEY CLUSTERED ([id] ASC)
);
GO

CREATE TABLE [dbo].[metodo_pago] (
    [id]     INT           IDENTITY (1, 1) NOT NULL,
    [nombre] VARCHAR (255) NOT NULL,
    [estado] BIT           DEFAULT ((1)) NOT NULL,
    PRIMARY KEY CLUSTERED ([id] ASC),
    UNIQUE NONCLUSTERED ([nombre] ASC)
);
GO

CREATE TABLE [dbo].[receta_item] (
    [id]                 INT            IDENTITY (1, 1) NOT NULL,
    [receta_id]          INT            NOT NULL,
    [medicamento_id]     INT            NULL,
    [nombre_medicamento] NVARCHAR (200) NOT NULL,
    [dosis]              NVARCHAR (100) NOT NULL,
    [frecuencia]         NVARCHAR (100) NOT NULL,
    [duracion]           NVARCHAR (100) NOT NULL,
    [instrucciones]      NVARCHAR (500) NULL,
    [orden]              INT            DEFAULT ((1)) NOT NULL,
    PRIMARY KEY CLUSTERED ([id] ASC)
);
GO

CREATE TABLE [dbo].[cita] (
    [id]                    INT            IDENTITY (1, 1) NOT NULL,
    [paciente_id]           INT            NOT NULL,
    [odontologo_id]         INT            NOT NULL,
    [sede_id]               INT            NOT NULL,
    [consultorio_id]        INT            NOT NULL,
    [fecha_hora_inicio]     DATETIME       NOT NULL,
    [fecha_hora_fin]        DATETIME       NOT NULL,
    [motivo_id]             INT            NULL,
    [estado_id]             INT            NOT NULL,
    [creada_por_usuario_id] INT            NULL,
    [gcal_event_id]         VARCHAR (255)  NULL,
    [notas]                 TEXT           NULL,
    [estado_seguimiento]    VARCHAR (50)   NULL,
    [notas_seguimiento]     TEXT           NULL,
    [nota_recepcion]        NVARCHAR (500) NULL,
    PRIMARY KEY CLUSTERED ([id] ASC)
);
GO

CREATE TABLE [dbo].[calidad] (
    [id]     INT           IDENTITY (1, 1) NOT NULL,
    [nombre] VARCHAR (255) NOT NULL,
    [estado] BIT           DEFAULT ((1)) NOT NULL,
    PRIMARY KEY CLUSTERED ([id] ASC)
);
GO

CREATE TABLE [dbo].[whatsapp_plantilla] (
    [id]                         INT           IDENTITY (1, 1) NOT NULL,
    [clave]                      VARCHAR (50)  NOT NULL,
    [nombre]                     VARCHAR (120) NOT NULL,
    [estado]                     BIT           DEFAULT ((1)) NOT NULL,
    [usuario_creacion]           VARCHAR (60)  NULL,
    [fecha_creacion]             DATETIME2 (7) DEFAULT (sysutcdatetime()) NOT NULL,
    [usuario_modifico]           VARCHAR (60)  NULL,
    [fecha_modifico]             DATETIME2 (7) NULL,
    [twilio_template_identifier] NCHAR (50)    NULL,
    CONSTRAINT [pk_whatsapp_plantilla] PRIMARY KEY CLUSTERED ([id] ASC),
    UNIQUE NONCLUSTERED ([clave] ASC)
);
GO

CREATE TABLE [dbo].[audit_log] (
    [id]                  INT           IDENTITY (1, 1) NOT NULL,
    [tabla_afectada]      VARCHAR (255) NOT NULL,
    [registro_id]         INT           NOT NULL,
    [accion]              VARCHAR (50)  NOT NULL,
    [usuario_id]          INT           NULL,
    [timestamp]           DATETIME      DEFAULT (getdate()) NULL,
    [valores_viejos_json] TEXT          NULL,
    [valores_nuevos_json] TEXT          NULL,
    PRIMARY KEY CLUSTERED ([id] ASC)
);
GO

CREATE TABLE [dbo].[material_espera] (
    [id]        INT           IDENTITY (1, 1) NOT NULL,
    [nombre]    VARCHAR (255) NOT NULL,
    [stock]     INT           DEFAULT ((0)) NOT NULL,
    [apto_para] VARCHAR (255) NULL,
    [estado]    BIT           DEFAULT ((1)) NOT NULL,
    PRIMARY KEY CLUSTERED ([id] ASC),
    UNIQUE NONCLUSTERED ([nombre] ASC)
);
GO

CREATE TABLE [dbo].[odontograma_hallazgo] (
    [id]             INT IDENTITY (1, 1) NOT NULL,
    [odontograma_id] INT NOT NULL,
    [hallazgo_id]    INT NOT NULL,
    [superficie_id]  INT NULL,
    PRIMARY KEY CLUSTERED ([id] ASC)
);
GO

CREATE TABLE [dbo].[cierre_caja_bk_20260624] (
    [id]                INT             IDENTITY (1, 1) NOT NULL,
    [fecha]             DATE            NOT NULL,
    [total_general]     DECIMAL (12, 2) NOT NULL,
    [cantidad_pagos]    INT             NOT NULL,
    [efectivo_esperado] DECIMAL (12, 2) NOT NULL,
    [efectivo_contado]  DECIMAL (12, 2) NOT NULL,
    [diferencia]        DECIMAL (12, 2) NOT NULL,
    [observaciones]     NVARCHAR (500)  NULL,
    [usuario_id]        INT             NOT NULL,
    [fecha_cierre]      DATETIME        NOT NULL
);
GO

CREATE TABLE [dbo].[consentimiento] (
    [id]            INT             IDENTITY (1, 1) NOT NULL,
    [paciente_id]   INT             NOT NULL,
    [odontologo_id] INT             NOT NULL,
    [tipo_id]       INT             NOT NULL,
    [cita_id]       INT             NULL,
    [fecha]         DATETIME        DEFAULT (getdate()) NOT NULL,
    [firma_base64]  NVARCHAR (MAX)  NOT NULL,
    [observaciones] NVARCHAR (1000) NULL,
    [estado]        VARCHAR (20)    DEFAULT ('FIRMADO') NOT NULL,
    PRIMARY KEY CLUSTERED ([id] ASC)
);
GO

CREATE TABLE [dbo].[tratamiento_catalogo] (
    [id]                        INT             IDENTITY (1, 1) NOT NULL,
    [categoria_id]              INT             NOT NULL,
    [nombre]                    VARCHAR (255)   NOT NULL,
    [descripcion]               VARCHAR (1000)  NULL,
    [precio]                    DECIMAL (18, 2) DEFAULT ((0.00)) NULL,
    [activo]                    BIT             DEFAULT ((1)) NULL,
    [fecha_creacion]            DATETIME        DEFAULT (getdate()) NULL,
    [fecha_modificacion]        DATETIME        NULL,
    [modificado_por_usuario_id] INT             NULL,
    [BaseHonorario]             DECIMAL (10, 2) NULL,
    [TipoComision]              VARCHAR (20)    DEFAULT ('PORCENTAJE') NOT NULL,
    [MontoDoctor]               DECIMAL (10, 2) NULL,
    [MontoClinica]              DECIMAL (10, 2) NULL,
    PRIMARY KEY CLUSTERED ([id] ASC)
);
GO

CREATE TABLE [dbo].[nivel_caries] (
    [id]     INT          IDENTITY (1, 1) NOT NULL,
    [nombre] VARCHAR (50) NOT NULL,
    [estado] BIT          DEFAULT ((1)) NOT NULL,
    PRIMARY KEY CLUSTERED ([id] ASC),
    UNIQUE NONCLUSTERED ([nombre] ASC)
);
GO

CREATE TABLE [dbo].[acompanante] (
    [id]          INT           IDENTITY (1, 1) NOT NULL,
    [paciente_id] INT           NOT NULL,
    [nombre]      VARCHAR (255) NOT NULL,
    [parentesco]  VARCHAR (255) NULL,
    [es_habitual] BIT           DEFAULT ((0)) NULL,
    [estado]      BIT           CONSTRAINT [DF_acompanante_estado] DEFAULT ((1)) NOT NULL,
    PRIMARY KEY CLUSTERED ([id] ASC)
);
GO

CREATE TABLE [dbo].[origen_paciente] (
    [id]     INT           IDENTITY (1, 1) NOT NULL,
    [nombre] VARCHAR (255) NOT NULL,
    [estado] BIT           DEFAULT ((1)) NOT NULL,
    PRIMARY KEY CLUSTERED ([id] ASC),
    UNIQUE NONCLUSTERED ([nombre] ASC)
);
GO

CREATE TABLE [dbo].[pago] (
    [id]                        INT             IDENTITY (1, 1) NOT NULL,
    [paciente_id]               INT             NOT NULL,
    [plan_id]                   INT             NULL,
    [metodo_pago_id]            INT             NOT NULL,
    [estado_pago_id]            INT             NOT NULL,
    [monto]                     DECIMAL (12, 2) NOT NULL,
    [fecha_pago]                DATETIME        DEFAULT (getdate()) NULL,
    [referencia_externa]        VARCHAR (255)   NULL,
    [registrado_por_usuario_id] INT             NOT NULL,
    [SedeId]                    INT             NULL,
    PRIMARY KEY CLUSTERED ([id] ASC)
);
GO

CREATE TABLE [dbo].[cita_confirmacion] (
    [id]           INT      IDENTITY (1, 1) NOT NULL,
    [cita_id]      INT      NOT NULL,
    [intento]      SMALLINT NOT NULL,
    [canal_id]     INT      NOT NULL,
    [resultado_id] INT      NOT NULL,
    [fecha_hora]   DATETIME DEFAULT (getdate()) NOT NULL,
    [usuario_id]   INT      NULL,
    PRIMARY KEY CLUSTERED ([id] ASC),
    CONSTRAINT [UQ_cita_intento] UNIQUE NONCLUSTERED ([cita_id] ASC, [intento] ASC)
);
GO

CREATE TABLE [dbo].[Permisos] (
    [Id]            INT           IDENTITY (1, 1) NOT NULL,
    [PermisoNombre] VARCHAR (50)  NULL,
    [Url]           VARCHAR (255) NULL,
    [Icono]         VARCHAR (50)  NULL,
    CONSTRAINT [PK_Permisos] PRIMARY KEY CLUSTERED ([Id] ASC)
);
GO

CREATE TABLE [dbo].[odontologo] (
    [id]         INT           IDENTITY (1, 1) NOT NULL,
    [usuario_id] INT           NOT NULL,
    [nombre]     VARCHAR (255) NOT NULL,
    [apellido]   VARCHAR (255) NOT NULL,
    [matricula]  VARCHAR (255) NOT NULL,
    [estado]     BIT           DEFAULT ((1)) NOT NULL,
    PRIMARY KEY CLUSTERED ([id] ASC),
    UNIQUE NONCLUSTERED ([matricula] ASC),
    UNIQUE NONCLUSTERED ([usuario_id] ASC)
);
GO

CREATE TABLE [dbo].[genero] (
    [id]     INT           IDENTITY (1, 1) NOT NULL,
    [nombre] VARCHAR (255) NOT NULL,
    [estado] BIT           DEFAULT ((1)) NOT NULL,
    PRIMARY KEY CLUSTERED ([id] ASC),
    UNIQUE NONCLUSTERED ([nombre] ASC)
);
GO

CREATE TABLE [dbo].[LiquidacionCaja] (
    [Id]               INT             IDENTITY (1, 1) NOT NULL,
    [SedeId]           INT             NOT NULL,
    [Fecha]            DATE            NOT NULL,
    [Estado]           VARCHAR (20)    DEFAULT ('ABIERTA') NOT NULL,
    [TotalGeneral]     DECIMAL (10, 2) DEFAULT ((0)) NOT NULL,
    [EfectivoEsperado] DECIMAL (10, 2) DEFAULT ((0)) NOT NULL,
    [EfectivoContado]  DECIMAL (10, 2) NULL,
    [Diferencia]       DECIMAL (10, 2) NULL,
    [Observaciones]    NVARCHAR (MAX)  NULL,
    [UsuarioId]        INT             NULL,
    [FechaCreacion]    DATETIME        DEFAULT (getdate()) NOT NULL,
    [FechaCierre]      DATETIME        NULL,
    PRIMARY KEY CLUSTERED ([Id] ASC)
);
GO

CREATE TABLE [dbo].[especialidad] (
    [id]     INT           IDENTITY (1, 1) NOT NULL,
    [nombre] VARCHAR (255) NOT NULL,
    [estado] BIT           DEFAULT ((1)) NOT NULL,
    PRIMARY KEY CLUSTERED ([id] ASC),
    UNIQUE NONCLUSTERED ([nombre] ASC)
);
GO

CREATE TABLE [dbo].[ia_feedback] (
    [id]             INT            IDENTITY (1, 1) NOT NULL,
    [radiografia_id] INT            NOT NULL,
    [clase_modelo]   NVARCHAR (100) NOT NULL,
    [confianza]      DECIMAL (5, 2) NOT NULL,
    [bbox_x1]        INT            NULL,
    [bbox_y1]        INT            NULL,
    [bbox_x2]        INT            NULL,
    [bbox_y2]        INT            NULL,
    [veredicto]      VARCHAR (20)   NOT NULL,
    [clase_real]     NVARCHAR (100) NULL,
    [usuario_id]     INT            NOT NULL,
    [created_at]     DATETIME       DEFAULT (getdate()) NOT NULL,
    PRIMARY KEY CLUSTERED ([id] ASC),
    CONSTRAINT [CK_ia_feedback_veredicto] CHECK ([veredicto]='CORREGIDO' OR [veredicto]='FALSO_POSITIVO' OR [veredicto]='CORRECTO')
);
GO

CREATE TABLE [dbo].[consentimiento_tipo] (
    [id]          INT            IDENTITY (1, 1) NOT NULL,
    [nombre]      NVARCHAR (200) NOT NULL,
    [texto_legal] NVARCHAR (MAX) NOT NULL,
    [activo]      BIT            DEFAULT ((1)) NOT NULL,
    PRIMARY KEY CLUSTERED ([id] ASC)
);
GO

CREATE TABLE [dbo].[aseguradora] (
    [id]     INT           IDENTITY (1, 1) NOT NULL,
    [nombre] VARCHAR (255) NOT NULL,
    [estado] BIT           NOT NULL,
    PRIMARY KEY CLUSTERED ([id] ASC),
    UNIQUE NONCLUSTERED ([nombre] ASC)
);
GO

CREATE TABLE [dbo].[paciente_preferencia] (
    [paciente_id]    INT           NOT NULL,
    [preferencia_id] INT           NOT NULL,
    [nota]           VARCHAR (255) NULL,
    [estado]         BIT           DEFAULT ((1)) NOT NULL,
    PRIMARY KEY CLUSTERED ([paciente_id] ASC, [preferencia_id] ASC)
);
GO

CREATE TABLE [dbo].[cierre_caja_detalle_bk_20260624] (
    [id]             INT             IDENTITY (1, 1) NOT NULL,
    [cierre_id]      INT             NOT NULL,
    [metodo_pago_id] INT             NOT NULL,
    [total]          DECIMAL (12, 2) NOT NULL,
    [cantidad]       INT             NOT NULL
);
GO

CREATE TABLE [dbo].[medicamento_grupo] (
    [id]     INT            IDENTITY (1, 1) NOT NULL,
    [nombre] NVARCHAR (100) NOT NULL,
    [orden]  INT            DEFAULT ((0)) NOT NULL,
    PRIMARY KEY CLUSTERED ([id] ASC)
);
GO

CREATE TABLE [dbo].[estado_pago] (
    [id]     INT           IDENTITY (1, 1) NOT NULL,
    [nombre] VARCHAR (255) NOT NULL,
    [estado] BIT           DEFAULT ((1)) NOT NULL,
    PRIMARY KEY CLUSTERED ([id] ASC),
    UNIQUE NONCLUSTERED ([nombre] ASC)
);
GO

CREATE TABLE [dbo].[paciente] (
    [id]                       INT           IDENTITY (1, 1) NOT NULL,
    [nombre]                   VARCHAR (255) NOT NULL,
    [apellido]                 VARCHAR (255) NOT NULL,
    [fecha_nacimiento]         DATE          NULL,
    [genero_id]                INT           NOT NULL,
    [estado_civil_id]          INT           NULL,
    [dpi]                      VARCHAR (20)  NULL,
    [nit]                      VARCHAR (20)  NULL,
    [direccion]                VARCHAR (255) NULL,
    [email]                    VARCHAR (255) NULL,
    [tipo_sangre_id]           INT           NULL,
    [origen_id]                INT           NULL,
    [referido_por_paciente_id] INT           NULL,
    [fecha_registro]           DATETIME      DEFAULT (getdate()) NOT NULL,
    [estado]                   BIT           DEFAULT ((1)) NOT NULL,
    [sede_id]                  INT           NULL,
    [telefono]                 INT           NULL,
    [instagram]                VARCHAR (255) NULL,
    [tiktok]                   VARCHAR (255) NULL,
    [facebook]                 VARCHAR (255) NULL,
    [Nombre2]                  VARCHAR (50)  NULL,
    [Apellido2]                VARCHAR (50)  NULL,
    [telefono_secundario]      VARCHAR (20)  NULL,
    [telefono_terciario]       VARCHAR (20)  NULL,
    [tiene_hijos]              BIT           DEFAULT ((0)) NOT NULL,
    [es_menor]                 BIT           DEFAULT ((0)) NOT NULL,
    [responsable_paciente_id]  INT           NULL,
    [responsable_nombre]       VARCHAR (255) NULL,
    [responsable_dpi]          VARCHAR (20)  NULL,
    [responsable_telefono]     VARCHAR (20)  NULL,
    [responsable_parentesco]   VARCHAR (50)  NULL,
    PRIMARY KEY CLUSTERED ([id] ASC)
);
GO

CREATE TABLE [dbo].[procedimiento] (
    [id]                    INT           IDENTITY (1, 1) NOT NULL,
    [nombre]                VARCHAR (255) NOT NULL,
    [descripcion]           TEXT          NULL,
    [duracion_estimada_min] INT           NULL,
    [estado]                BIT           DEFAULT ((1)) NOT NULL,
    PRIMARY KEY CLUSTERED ([id] ASC),
    UNIQUE NONCLUSTERED ([nombre] ASC)
);
GO

CREATE TABLE [dbo].[acompanante_material] (
    [acompanante_id]     INT  NOT NULL,
    [material_espera_id] INT  NOT NULL,
    [nota]               TEXT NULL,
    [estado]             BIT  CONSTRAINT [DF_acompanante_material_estado] DEFAULT ((1)) NOT NULL,
    CONSTRAINT [PK_acompanante_material] PRIMARY KEY CLUSTERED ([acompanante_id] ASC, [material_espera_id] ASC)
);
GO

CREATE TABLE [dbo].[estado_cita] (
    [id]     INT           IDENTITY (1, 1) NOT NULL,
    [nombre] VARCHAR (255) NOT NULL,
    [estado] BIT           DEFAULT ((1)) NOT NULL,
    PRIMARY KEY CLUSTERED ([id] ASC),
    UNIQUE NONCLUSTERED ([nombre] ASC)
);
GO

CREATE TABLE [dbo].[rol] (
    [id]          INT           IDENTITY (1, 1) NOT NULL,
    [nombre]      VARCHAR (255) NOT NULL,
    [descripcion] VARCHAR (255) NOT NULL,
    [estado]      BIT           DEFAULT ((1)) NOT NULL,
    PRIMARY KEY CLUSTERED ([id] ASC),
    UNIQUE NONCLUSTERED ([nombre] ASC)
);
GO

CREATE TABLE [dbo].[hallazgo_clinico_catalogo] (
    [id]        INT           IDENTITY (1, 1) NOT NULL,
    [nombre]    VARCHAR (100) NOT NULL,
    [categoria] VARCHAR (50)  NULL,
    [estado]    BIT           DEFAULT ((1)) NOT NULL,
    PRIMARY KEY CLUSTERED ([id] ASC)
);
GO

CREATE TABLE [dbo].[canal_confirmacion] (
    [id]     INT           IDENTITY (1, 1) NOT NULL,
    [nombre] VARCHAR (255) NOT NULL,
    [estado] BIT           DEFAULT ((1)) NOT NULL,
    PRIMARY KEY CLUSTERED ([id] ASC),
    UNIQUE NONCLUSTERED ([nombre] ASC)
);
GO

CREATE TABLE [dbo].[refresh_token] (
    [id]         INT           IDENTITY (1, 1) NOT NULL,
    [usuario_id] INT           NOT NULL,
    [token_hash] VARCHAR (128) NOT NULL,
    [expira_en]  DATETIME2 (7) NOT NULL,
    [creado_en]  DATETIME2 (7) DEFAULT (getdate()) NOT NULL,
    [revocado]   BIT           DEFAULT ((0)) NOT NULL,
    PRIMARY KEY CLUSTERED ([id] ASC)
);
GO

CREATE TABLE [dbo].[Roles_Permisos] (
    [Id]         INT IDENTITY (1, 1) NOT NULL,
    [RolID]      INT NULL,
    [PermisosID] INT NULL,
    CONSTRAINT [PK_Roles_Permisos] PRIMARY KEY CLUSTERED ([Id] ASC)
);
GO

CREATE TABLE [dbo].[vitalidad_dental] (
    [id]     INT          IDENTITY (1, 1) NOT NULL,
    [nombre] VARCHAR (50) NOT NULL,
    [estado] BIT          DEFAULT ((1)) NOT NULL,
    PRIMARY KEY CLUSTERED ([id] ASC),
    UNIQUE NONCLUSTERED ([nombre] ASC)
);
GO

CREATE VIEW dbo.vw_cita_detalle AS
    SELECT
        c.id                          AS cita_id,
        c.paciente_id,
        p.nombre + ' ' + p.apellido   AS paciente_nombre,
        p.telefono                    AS paciente_telefono,
        c.fecha_hora_inicio,
        c.fecha_hora_fin,
        c.odontologo_id,
        o.nombre + ' ' + o.apellido   AS odontologo_nombre,
        c.sede_id,
        s.nombre                      AS sede_nombre,
        c.estado_id,
        ec.nombre                     AS estado_nombre,
        c.motivo_id,
        mc.nombre                     AS motivo_nombre
    FROM cita c
    INNER JOIN paciente    p  ON c.paciente_id  = p.id
    INNER JOIN odontologo  o  ON c.odontologo_id = o.id
    INNER JOIN sede        s  ON c.sede_id       = s.id
    INNER JOIN estado_cita ec ON c.estado_id     = ec.id
    LEFT  JOIN motivo_cita mc ON c.motivo_id     = mc.id;
GO

CREATE NONCLUSTERED INDEX [IX_cierre_caja_fecha]
    ON [dbo].[cierre_caja]([fecha] ASC);
GO

CREATE NONCLUSTERED INDEX [idx_audit_tabla_registro]
    ON [dbo].[audit_log]([tabla_afectada] ASC, [registro_id] ASC);
GO

CREATE NONCLUSTERED INDEX [IX_receta_paciente]
    ON [dbo].[receta]([paciente_id] ASC);
GO

CREATE NONCLUSTERED INDEX [IX_pago_paciente]
    ON [dbo].[pago]([paciente_id] ASC, [estado_pago_id] ASC);
GO

CREATE NONCLUSTERED INDEX [IX_radiografia_exploracion]
    ON [dbo].[radiografia]([exploracion_id] ASC);
GO

CREATE NONCLUSTERED INDEX [IX_ia_feedback_veredicto]
    ON [dbo].[ia_feedback]([veredicto] ASC);
GO

CREATE NONCLUSTERED INDEX [IX_stm_tratamiento]
    ON [dbo].[sugerencia_tratamiento_matriz]([tratamiento_catalogo_id] ASC);
GO

CREATE NONCLUSTERED INDEX [IX_ia_feedback_radiografia]
    ON [dbo].[ia_feedback]([radiografia_id] ASC);
GO

CREATE NONCLUSTERED INDEX [IX_nota_evolucion_odontologo]
    ON [dbo].[nota_evolucion]([odontologo_id] ASC);
GO

CREATE NONCLUSTERED INDEX [IX_stm_vitalidad]
    ON [dbo].[sugerencia_tratamiento_matriz]([vitalidad_dental_id] ASC);
GO

CREATE NONCLUSTERED INDEX [IX_nota_evolucion_paciente]
    ON [dbo].[nota_evolucion]([paciente_id] ASC);
GO

CREATE NONCLUSTERED INDEX [IX_consentimiento_odontologo]
    ON [dbo].[consentimiento]([odontologo_id] ASC);
GO

CREATE NONCLUSTERED INDEX [IX_rt_hash]
    ON [dbo].[refresh_token]([token_hash] ASC) WHERE ([revocado]=(0));
GO

CREATE NONCLUSTERED INDEX [IX_rt_usuario]
    ON [dbo].[refresh_token]([usuario_id] ASC);
GO

CREATE NONCLUSTERED INDEX [IX_consentimiento_paciente]
    ON [dbo].[consentimiento]([paciente_id] ASC);
GO

CREATE UNIQUE NONCLUSTERED INDEX [UX_paciente_dpi]
    ON [dbo].[paciente]([dpi] ASC) WHERE ([dpi] IS NOT NULL AND [dpi]<>'');
GO

CREATE NONCLUSTERED INDEX [IX_recordatorio_cita_tipo_canal]
    ON [dbo].[recordatorio_log]([cita_id] ASC, [tipo] ASC, [canal] ASC);
GO

CREATE NONCLUSTERED INDEX [idx_paciente_nombre_apellido]
    ON [dbo].[paciente]([apellido] ASC, [nombre] ASC);
GO

CREATE UNIQUE NONCLUSTERED INDEX [IX_receta_codigo_verificacion]
    ON [dbo].[receta]([codigo_verificacion] ASC) WHERE ([codigo_verificacion] IS NOT NULL);
GO

CREATE NONCLUSTERED INDEX [IX_odontograma_exploracion]
    ON [dbo].[odontograma]([exploracion_id] ASC);
GO

CREATE NONCLUSTERED INDEX [IX_odontograma_pieza]
    ON [dbo].[odontograma]([pieza_dental_id] ASC);
GO

CREATE NONCLUSTERED INDEX [idx_cita_paciente_fecha]
    ON [dbo].[cita]([paciente_id] ASC, [fecha_hora_inicio] ASC);
GO

CREATE UNIQUE NONCLUSTERED INDEX [UX_OdontologoLiquidacion_Odontologo]
    ON [dbo].[OdontologoLiquidacion]([OdontologoId] ASC) WHERE ([Estado]=(1));
GO

CREATE NONCLUSTERED INDEX [IX_exploracion_paciente]
    ON [dbo].[exploracion_clinica]([paciente_id] ASC);
GO

CREATE NONCLUSTERED INDEX [IX_tratamiento_sugerido_odontograma]
    ON [dbo].[odontograma_tratamiento_sugerido]([odontograma_id] ASC);
GO

CREATE UNIQUE NONCLUSTERED INDEX [UX_LiquidacionCaja_SedeFecha]
    ON [dbo].[LiquidacionCaja]([SedeId] ASC, [Fecha] ASC);
GO

CREATE NONCLUSTERED INDEX [IX_receta_odontologo]
    ON [dbo].[receta]([odontologo_id] ASC);
GO

CREATE NONCLUSTERED INDEX [idx_cita_fecha_inicio]
    ON [dbo].[cita]([fecha_hora_inicio] ASC);
GO

CREATE NONCLUSTERED INDEX [IX_exploracion_fecha]
    ON [dbo].[exploracion_clinica]([fecha] DESC);
GO

CREATE NONCLUSTERED INDEX [IX_LiquidacionDetalle_Liquidacion]
    ON [dbo].[LiquidacionDetalle]([LiquidacionId] ASC);
GO

CREATE NONCLUSTERED INDEX [idx_pago_fecha]
    ON [dbo].[pago]([fecha_pago] ASC);
GO

CREATE UNIQUE NONCLUSTERED INDEX [UX_password_reset_tokens_Token]
    ON [dbo].[password_reset_tokens]([Token] ASC);
GO

CREATE NONCLUSTERED INDEX [IX_password_reset_tokens_UsuarioId]
    ON [dbo].[password_reset_tokens]([UsuarioId] ASC);
GO

CREATE TYPE [dbo].[HallazgoTableType] AS TABLE (
    [hallazgo_id]   INT NOT NULL,
    [superficie_id] INT NULL);
GO

CREATE TYPE [dbo].[tt_pac_med_actual] AS TABLE (
    [medicamento_id] INT           NOT NULL,
    [dosis]          VARCHAR (255) NULL,
    [frecuencia]     VARCHAR (255) NULL,
    [estado]         BIT           DEFAULT ((1)) NOT NULL);
GO

CREATE TYPE [dbo].[TipoTablaEspecialidad] AS TABLE (
    [especialidad_id] INT NULL);
GO

CREATE TYPE [dbo].[tt_pac_alergia_med] AS TABLE (
    [medicamento_id]     INT  NOT NULL,
    [reaccion_observada] TEXT NULL,
    [estado]             BIT  DEFAULT ((1)) NOT NULL);
GO

CREATE TYPE [dbo].[TipoTablaSede] AS TABLE (
    [sede_id] INT NULL);
GO

CREATE TYPE [dbo].[SuperficieAfectadaTableType] AS TABLE (
    [pieza_dental_id]      INT NOT NULL,
    [superficie_dental_id] INT NOT NULL);
GO

CREATE TYPE [dbo].[tt_pac_preferencia] AS TABLE (
    [preferencia_id] INT           NOT NULL,
    [nota]           VARCHAR (255) NULL,
    [estado]         BIT           DEFAULT ((1)) NOT NULL);
GO

CREATE TYPE [dbo].[tt_paciente_padecimiento] AS TABLE (
    [padecimiento_id] INT  NOT NULL,
    [observacion]     TEXT NULL,
    [estado]          BIT  DEFAULT ((1)) NOT NULL);
GO

CREATE TYPE [dbo].[InfeccionTableType] AS TABLE (
    [pieza_dental_id]   INT NOT NULL,
    [tipo_infeccion_id] INT NOT NULL);
GO

CREATE TYPE [dbo].[TVP_PermisoId] AS TABLE (
    [PermisosID] INT NOT NULL,
    PRIMARY KEY CLUSTERED ([PermisosID] ASC));
GO

CREATE TYPE [dbo].[TratamientoSugeridoTableType] AS TABLE (
    [pieza_dental_id]         INT           NOT NULL,
    [tratamiento_catalogo_id] INT           NOT NULL,
    [prioridad]               INT           DEFAULT ((1)) NOT NULL,
    [notas]                   VARCHAR (MAX) NULL);
GO

CREATE TYPE [dbo].[tt_paciente_seguro] AS TABLE (
    [aseguradora_id] INT           NOT NULL,
    [numero_poliza]  VARCHAR (255) NOT NULL,
    [titular_poliza] VARCHAR (255) NOT NULL,
    [estado]         BIT           DEFAULT ((1)) NOT NULL);
GO

EXECUTE sp_addextendedproperty @name = N'MS_Description', @value = N'Describe los problemas hepaticos o renales si es que los tiene', @level0type = N'SCHEMA', @level0name = N'dbo', @level1type = N'TABLE', @level1name = N'antecedente_medico', @level2type = N'COLUMN', @level2name = N'problemas_hepaticos_renales';
GO

EXECUTE sp_addextendedproperty @name = N'MS_Description', @value = N'Describe los problemas que tiene con osteoporosis si es que los tiene', @level0type = N'SCHEMA', @level0name = N'dbo', @level1type = N'TABLE', @level1name = N'antecedente_medico', @level2type = N'COLUMN', @level2name = N'osteoporosis';
GO

EXECUTE sp_addextendedproperty @name = N'MS_Description', @value = N'describe alteraciones sanguineas si es que las tiene', @level0type = N'SCHEMA', @level0name = N'dbo', @level1type = N'TABLE', @level1name = N'antecedente_medico', @level2type = N'COLUMN', @level2name = N'alteraciones_sanguineas';
GO

EXECUTE sp_addextendedproperty @name = N'MS_Description', @value = N'Describe', @level0type = N'SCHEMA', @level0name = N'dbo', @level1type = N'TABLE', @level1name = N'antecedente_medico', @level2type = N'COLUMN', @level2name = N'artitis_reumatismo';
GO

EXECUTE sp_addextendedproperty @name = N'MS_Description', @value = N'describe alteraciones hormonales si es que las tiene', @level0type = N'SCHEMA', @level0name = N'dbo', @level1type = N'TABLE', @level1name = N'antecedente_medico', @level2type = N'COLUMN', @level2name = N'alteraciones_hormonales';
GO

-- Foreign keys al final: las tablas no vienen en orden topologico.
ALTER TABLE [dbo].[LiquidacionDetalle] ADD CONSTRAINT [FK_LiquidacionDetalle_Liquidacion] FOREIGN KEY ([LiquidacionId]) REFERENCES [dbo].[LiquidacionCaja] ([Id]);
GO
ALTER TABLE [dbo].[LiquidacionDetalle] ADD CONSTRAINT [FK_LiquidacionDetalle_MetodoPago] FOREIGN KEY ([MetodoPagoId]) REFERENCES [dbo].[metodo_pago] ([id]);
GO
ALTER TABLE [dbo].[LiquidacionDetalle] ADD CONSTRAINT [FK_LiquidacionDetalle_Odontologo] FOREIGN KEY ([OdontologoId]) REFERENCES [dbo].[odontologo] ([id]);
GO
ALTER TABLE [dbo].[odontologo_sede] ADD CONSTRAINT [fk_odontosede_odontologo] FOREIGN KEY ([odontologo_id]) REFERENCES [dbo].[odontologo] ([id]);
GO
ALTER TABLE [dbo].[odontologo_sede] ADD CONSTRAINT [fk_odontosede_sede] FOREIGN KEY ([sede_id]) REFERENCES [dbo].[sede] ([id]);
GO
ALTER TABLE [dbo].[usuario] ADD CONSTRAINT [fk_usuario_rol] FOREIGN KEY ([rol_id]) REFERENCES [dbo].[rol] ([id]);
GO
ALTER TABLE [dbo].[plan_tratamiento] ADD CONSTRAINT [FK_Plan_Estatus] FOREIGN KEY ([estatus_plan_id]) REFERENCES [dbo].[cat_estatus_plan] ([id]);
GO
ALTER TABLE [dbo].[plan_tratamiento] ADD CONSTRAINT [FK_Plan_Usuario] FOREIGN KEY ([usuario_creador_id]) REFERENCES [dbo].[usuario] ([id]);
GO
ALTER TABLE [dbo].[plan_detalle] ADD CONSTRAINT [FK_Detalle_Autoriza] FOREIGN KEY ([usuario_autorizo_id]) REFERENCES [dbo].[usuario] ([id]);
GO
ALTER TABLE [dbo].[plan_detalle] ADD CONSTRAINT [FK_Detalle_Catalogo] FOREIGN KEY ([tratamiento_catalogo_id]) REFERENCES [dbo].[tratamiento_catalogo] ([id]);
GO
ALTER TABLE [dbo].[plan_detalle] ADD CONSTRAINT [FK_Detalle_Estatus] FOREIGN KEY ([estatus_detalle_id]) REFERENCES [dbo].[cat_estatus_detalle] ([id]);
GO
ALTER TABLE [dbo].[plan_detalle] ADD CONSTRAINT [FK_Detalle_Medico] FOREIGN KEY ([medico_asignado_id]) REFERENCES [dbo].[usuario] ([id]);
GO
ALTER TABLE [dbo].[plan_detalle] ADD CONSTRAINT [FK_Detalle_Plan] FOREIGN KEY ([plan_tratamiento_id]) REFERENCES [dbo].[plan_tratamiento] ([id]);
GO
ALTER TABLE [dbo].[recordatorio_log] ADD CONSTRAINT [FK_recordatorio_log_cita] FOREIGN KEY ([cita_id]) REFERENCES [dbo].[cita] ([id]) ON DELETE CASCADE;
GO
ALTER TABLE [dbo].[sugerencia_tratamiento_matriz] ADD CONSTRAINT [FK_stm_nivel_caries] FOREIGN KEY ([nivel_caries_id]) REFERENCES [dbo].[nivel_caries] ([id]);
GO
ALTER TABLE [dbo].[sugerencia_tratamiento_matriz] ADD CONSTRAINT [FK_stm_vitalidad] FOREIGN KEY ([vitalidad_dental_id]) REFERENCES [dbo].[vitalidad_dental] ([id]);
GO
ALTER TABLE [dbo].[paciente_seguro] ADD CONSTRAINT [fk_pacienteseguro_aseguradora] FOREIGN KEY ([aseguradora_id]) REFERENCES [dbo].[aseguradora] ([id]);
GO
ALTER TABLE [dbo].[paciente_seguro] ADD CONSTRAINT [fk_pacienteseguro_paciente] FOREIGN KEY ([paciente_id]) REFERENCES [dbo].[paciente] ([id]);
GO
ALTER TABLE [dbo].[odontologo_especialidad] ADD CONSTRAINT [fk_odontoespe_especialidad] FOREIGN KEY ([especialidad_id]) REFERENCES [dbo].[especialidad] ([id]);
GO
ALTER TABLE [dbo].[odontologo_especialidad] ADD CONSTRAINT [fk_odontoespe_odontologo] FOREIGN KEY ([odontologo_id]) REFERENCES [dbo].[odontologo] ([id]);
GO
ALTER TABLE [dbo].[odontograma_infeccion] ADD CONSTRAINT [FK_odi_odontograma] FOREIGN KEY ([odontograma_id]) REFERENCES [dbo].[odontograma] ([id]);
GO
ALTER TABLE [dbo].[odontograma_infeccion] ADD CONSTRAINT [FK_odi_tipo_infeccion] FOREIGN KEY ([tipo_infeccion_id]) REFERENCES [dbo].[tipo_infeccion] ([id]);
GO
ALTER TABLE [dbo].[odontograma] ADD CONSTRAINT [FK_odontograma_exploracion] FOREIGN KEY ([exploracion_id]) REFERENCES [dbo].[exploracion_clinica] ([id]);
GO
ALTER TABLE [dbo].[odontograma] ADD CONSTRAINT [FK_odontograma_pieza] FOREIGN KEY ([pieza_dental_id]) REFERENCES [dbo].[pieza_dental] ([id]);
GO
ALTER TABLE [dbo].[odontograma] ADD CONSTRAINT [FK_odontograma_usuario_creado] FOREIGN KEY ([creado_por_usuario_id]) REFERENCES [dbo].[usuario] ([id]);
GO
ALTER TABLE [dbo].[odontograma] ADD CONSTRAINT [FK_odontograma_usuario_modificado] FOREIGN KEY ([modificado_por_usuario_id]) REFERENCES [dbo].[usuario] ([id]);
GO
ALTER TABLE [dbo].[radiografia] ADD CONSTRAINT [FK_radiografia_exploracion] FOREIGN KEY ([exploracion_id]) REFERENCES [dbo].[exploracion_clinica] ([id]);
GO
ALTER TABLE [dbo].[pago_aplicacion] ADD CONSTRAINT [fk_pagoapl_pago] FOREIGN KEY ([pago_id]) REFERENCES [dbo].[pago] ([id]);
GO
ALTER TABLE [dbo].[historial_clinico] ADD CONSTRAINT [fk_historial_cita] FOREIGN KEY ([cita_id]) REFERENCES [dbo].[cita] ([id]);
GO
ALTER TABLE [dbo].[historial_clinico] ADD CONSTRAINT [fk_historial_odontologo] FOREIGN KEY ([odontologo_id]) REFERENCES [dbo].[odontologo] ([id]);
GO
ALTER TABLE [dbo].[historial_clinico] ADD CONSTRAINT [fk_historial_paciente] FOREIGN KEY ([paciente_id]) REFERENCES [dbo].[paciente] ([id]);
GO
ALTER TABLE [dbo].[nota_evolucion] ADD CONSTRAINT [FK_nota_evolucion_cita] FOREIGN KEY ([cita_id]) REFERENCES [dbo].[cita] ([id]);
GO
ALTER TABLE [dbo].[nota_evolucion] ADD CONSTRAINT [FK_nota_evolucion_odontologo] FOREIGN KEY ([odontologo_id]) REFERENCES [dbo].[odontologo] ([id]);
GO
ALTER TABLE [dbo].[nota_evolucion] ADD CONSTRAINT [FK_nota_evolucion_paciente] FOREIGN KEY ([paciente_id]) REFERENCES [dbo].[paciente] ([id]);
GO
ALTER TABLE [dbo].[OdontologoLiquidacion] ADD CONSTRAINT [FK_OdontologoLiquidacion_Odontologo] FOREIGN KEY ([OdontologoId]) REFERENCES [dbo].[odontologo] ([id]);
GO
ALTER TABLE [dbo].[OdontologoLiquidacion] ADD CONSTRAINT [FK_OdontologoLiquidacion_Referente] FOREIGN KEY ([ReferenteOdontologoId]) REFERENCES [dbo].[odontologo] ([id]);
GO
ALTER TABLE [dbo].[receta] ADD CONSTRAINT [FK_receta_cita] FOREIGN KEY ([cita_id]) REFERENCES [dbo].[cita] ([id]);
GO
ALTER TABLE [dbo].[receta] ADD CONSTRAINT [FK_receta_odontologo] FOREIGN KEY ([odontologo_id]) REFERENCES [dbo].[odontologo] ([id]);
GO
ALTER TABLE [dbo].[receta] ADD CONSTRAINT [FK_receta_paciente] FOREIGN KEY ([paciente_id]) REFERENCES [dbo].[paciente] ([id]);
GO
ALTER TABLE [dbo].[expediente_paciente] ADD CONSTRAINT [fk_expediente_paciente] FOREIGN KEY ([paciente_id]) REFERENCES [dbo].[paciente] ([id]);
GO
ALTER TABLE [dbo].[password_reset_tokens] ADD FOREIGN KEY ([UsuarioId]) REFERENCES [dbo].[usuario] ([id]) ON DELETE CASCADE;
GO
ALTER TABLE [dbo].[consultorio] ADD CONSTRAINT [fk_consultorio_sede] FOREIGN KEY ([sede_id]) REFERENCES [dbo].[sede] ([id]);
GO
ALTER TABLE [dbo].[historia_odontologica] ADD CONSTRAINT [FK_Historia_Paciente] FOREIGN KEY ([paciente_id]) REFERENCES [dbo].[paciente] ([id]);
GO
ALTER TABLE [dbo].[paciente_medicamento_actual] ADD CONSTRAINT [fk_pacientemed_medicamento] FOREIGN KEY ([medicamento_id]) REFERENCES [dbo].[medicamento_catalogo] ([id]);
GO
ALTER TABLE [dbo].[paciente_medicamento_actual] ADD CONSTRAINT [fk_pacientemed_paciente] FOREIGN KEY ([paciente_id]) REFERENCES [dbo].[paciente] ([id]);
GO
ALTER TABLE [dbo].[paciente_padecimiento] ADD CONSTRAINT [fk_pacientepad_paciente] FOREIGN KEY ([paciente_id]) REFERENCES [dbo].[paciente] ([id]);
GO
ALTER TABLE [dbo].[paciente_padecimiento] ADD CONSTRAINT [fk_pacientepad_padecimiento] FOREIGN KEY ([padecimiento_id]) REFERENCES [dbo].[padecimiento_catalogo] ([id]);
GO
ALTER TABLE [dbo].[paciente_facturacion] ADD CONSTRAINT [fk_pacientefact_paciente] FOREIGN KEY ([paciente_id]) REFERENCES [dbo].[paciente] ([id]);
GO
ALTER TABLE [dbo].[cierre_caja_detalle] ADD CONSTRAINT [FK_cierre_detalle_cierre] FOREIGN KEY ([cierre_id]) REFERENCES [dbo].[cierre_caja] ([id]) ON DELETE CASCADE;
GO
ALTER TABLE [dbo].[cierre_caja_detalle] ADD CONSTRAINT [FK_cierre_detalle_metodo] FOREIGN KEY ([metodo_pago_id]) REFERENCES [dbo].[metodo_pago] ([id]);
GO
ALTER TABLE [dbo].[odontograma_superficie] ADD CONSTRAINT [FK_ods_odontograma] FOREIGN KEY ([odontograma_id]) REFERENCES [dbo].[odontograma] ([id]);
GO
ALTER TABLE [dbo].[odontograma_superficie] ADD CONSTRAINT [FK_ods_superficie] FOREIGN KEY ([superficie_dental_id]) REFERENCES [dbo].[superficie_dental] ([id]);
GO
ALTER TABLE [dbo].[medicamento_catalogo] ADD CONSTRAINT [fk_medcat_grupo] FOREIGN KEY ([grupo_id]) REFERENCES [dbo].[medicamento_grupo] ([id]);
GO
ALTER TABLE [dbo].[paciente_alergia_medicamento] ADD CONSTRAINT [fk_pacientealergia_medicamento] FOREIGN KEY ([medicamento_id]) REFERENCES [dbo].[medicamento_catalogo] ([id]);
GO
ALTER TABLE [dbo].[paciente_alergia_medicamento] ADD CONSTRAINT [fk_pacientealergia_paciente] FOREIGN KEY ([paciente_id]) REFERENCES [dbo].[paciente] ([id]);
GO
ALTER TABLE [dbo].[odontograma_tratamiento_sugerido] ADD CONSTRAINT [FK_ots_odontograma] FOREIGN KEY ([odontograma_id]) REFERENCES [dbo].[odontograma] ([id]);
GO
ALTER TABLE [dbo].[cierre_caja] ADD CONSTRAINT [FK_cierre_caja_usuario] FOREIGN KEY ([usuario_id]) REFERENCES [dbo].[usuario] ([id]);
GO
ALTER TABLE [dbo].[material] ADD CONSTRAINT [FK_material_calidad] FOREIGN KEY ([calidad_id]) REFERENCES [dbo].[calidad] ([id]);
GO
ALTER TABLE [dbo].[exploracion_clinica] ADD CONSTRAINT [FK_exploracion_cita] FOREIGN KEY ([cita_id]) REFERENCES [dbo].[cita] ([id]);
GO
ALTER TABLE [dbo].[exploracion_clinica] ADD CONSTRAINT [FK_exploracion_paciente] FOREIGN KEY ([paciente_id]) REFERENCES [dbo].[paciente] ([id]);
GO
ALTER TABLE [dbo].[exploracion_clinica] ADD CONSTRAINT [FK_exploracion_tipo_mordida] FOREIGN KEY ([tipo_mordida_id]) REFERENCES [dbo].[tipo_mordida] ([id]);
GO
ALTER TABLE [dbo].[antecedente_medico] ADD CONSTRAINT [fk_antecedente_medico_paciente] FOREIGN KEY ([paciente_id]) REFERENCES [dbo].[paciente] ([id]);
GO
ALTER TABLE [dbo].[contacto_emergencia] ADD CONSTRAINT [fk_contacto_paciente] FOREIGN KEY ([paciente_id]) REFERENCES [dbo].[paciente] ([id]);
GO
ALTER TABLE [dbo].[agenda_bloqueo] ADD CONSTRAINT [FK_agenda_bloqueo_usuario] FOREIGN KEY ([creado_por_usuario_id]) REFERENCES [dbo].[usuario] ([id]);
GO
ALTER TABLE [dbo].[agenda_bloqueo] ADD CONSTRAINT [fk_bloqueo_consultorio] FOREIGN KEY ([consultorio_id]) REFERENCES [dbo].[consultorio] ([id]);
GO
ALTER TABLE [dbo].[agenda_bloqueo] ADD CONSTRAINT [fk_bloqueo_odontologo] FOREIGN KEY ([odontologo_id]) REFERENCES [dbo].[odontologo] ([id]);
GO
ALTER TABLE [dbo].[agenda_bloqueo] ADD CONSTRAINT [fk_bloqueo_sede] FOREIGN KEY ([sede_id]) REFERENCES [dbo].[sede] ([id]);
GO
ALTER TABLE [dbo].[receta_item] ADD CONSTRAINT [FK_receta_item_medicamento] FOREIGN KEY ([medicamento_id]) REFERENCES [dbo].[medicamento_catalogo] ([id]);
GO
ALTER TABLE [dbo].[receta_item] ADD CONSTRAINT [FK_receta_item_receta] FOREIGN KEY ([receta_id]) REFERENCES [dbo].[receta] ([id]) ON DELETE CASCADE;
GO
ALTER TABLE [dbo].[cita] ADD CONSTRAINT [fk_cita_consultorio] FOREIGN KEY ([consultorio_id]) REFERENCES [dbo].[consultorio] ([id]);
GO
ALTER TABLE [dbo].[cita] ADD CONSTRAINT [fk_cita_estado] FOREIGN KEY ([estado_id]) REFERENCES [dbo].[estado_cita] ([id]);
GO
ALTER TABLE [dbo].[cita] ADD CONSTRAINT [fk_cita_motivo] FOREIGN KEY ([motivo_id]) REFERENCES [dbo].[motivo_cita] ([id]);
GO
ALTER TABLE [dbo].[cita] ADD CONSTRAINT [fk_cita_odontologo] FOREIGN KEY ([odontologo_id]) REFERENCES [dbo].[odontologo] ([id]);
GO
ALTER TABLE [dbo].[cita] ADD CONSTRAINT [fk_cita_paciente] FOREIGN KEY ([paciente_id]) REFERENCES [dbo].[paciente] ([id]);
GO
ALTER TABLE [dbo].[cita] ADD CONSTRAINT [fk_cita_sede] FOREIGN KEY ([sede_id]) REFERENCES [dbo].[sede] ([id]);
GO
ALTER TABLE [dbo].[cita] ADD CONSTRAINT [fk_cita_usuario] FOREIGN KEY ([creada_por_usuario_id]) REFERENCES [dbo].[usuario] ([id]);
GO
ALTER TABLE [dbo].[audit_log] ADD CONSTRAINT [fk_audit_usuario] FOREIGN KEY ([usuario_id]) REFERENCES [dbo].[usuario] ([id]);
GO
ALTER TABLE [dbo].[odontograma_hallazgo] ADD CONSTRAINT [FK_oh_hallazgo] FOREIGN KEY ([hallazgo_id]) REFERENCES [dbo].[hallazgo_clinico_catalogo] ([id]);
GO
ALTER TABLE [dbo].[odontograma_hallazgo] ADD CONSTRAINT [FK_oh_odontograma] FOREIGN KEY ([odontograma_id]) REFERENCES [dbo].[odontograma] ([id]);
GO
ALTER TABLE [dbo].[odontograma_hallazgo] ADD CONSTRAINT [FK_oh_superficie] FOREIGN KEY ([superficie_id]) REFERENCES [dbo].[superficie_dental] ([id]);
GO
ALTER TABLE [dbo].[consentimiento] ADD CONSTRAINT [FK_consentimiento_cita] FOREIGN KEY ([cita_id]) REFERENCES [dbo].[cita] ([id]);
GO
ALTER TABLE [dbo].[consentimiento] ADD CONSTRAINT [FK_consentimiento_odontologo] FOREIGN KEY ([odontologo_id]) REFERENCES [dbo].[odontologo] ([id]);
GO
ALTER TABLE [dbo].[consentimiento] ADD CONSTRAINT [FK_consentimiento_paciente] FOREIGN KEY ([paciente_id]) REFERENCES [dbo].[paciente] ([id]);
GO
ALTER TABLE [dbo].[consentimiento] ADD CONSTRAINT [FK_consentimiento_tipo] FOREIGN KEY ([tipo_id]) REFERENCES [dbo].[consentimiento_tipo] ([id]);
GO
ALTER TABLE [dbo].[tratamiento_catalogo] ADD CONSTRAINT [FK_Tratamiento_Categoria] FOREIGN KEY ([categoria_id]) REFERENCES [dbo].[categoria_tratamiento] ([id]);
GO
ALTER TABLE [dbo].[acompanante] ADD CONSTRAINT [fk_acompanante_paciente] FOREIGN KEY ([paciente_id]) REFERENCES [dbo].[paciente] ([id]);
GO
ALTER TABLE [dbo].[pago] ADD CONSTRAINT [fk_pago_estado] FOREIGN KEY ([estado_pago_id]) REFERENCES [dbo].[estado_pago] ([id]);
GO
ALTER TABLE [dbo].[pago] ADD CONSTRAINT [fk_pago_metodo] FOREIGN KEY ([metodo_pago_id]) REFERENCES [dbo].[metodo_pago] ([id]);
GO
ALTER TABLE [dbo].[pago] ADD CONSTRAINT [fk_pago_paciente] FOREIGN KEY ([paciente_id]) REFERENCES [dbo].[paciente] ([id]);
GO
ALTER TABLE [dbo].[pago] ADD CONSTRAINT [fk_pago_usuario] FOREIGN KEY ([registrado_por_usuario_id]) REFERENCES [dbo].[usuario] ([id]);
GO
ALTER TABLE [dbo].[cita_confirmacion] ADD CONSTRAINT [fk_citaconf_canal] FOREIGN KEY ([canal_id]) REFERENCES [dbo].[canal_confirmacion] ([id]);
GO
ALTER TABLE [dbo].[cita_confirmacion] ADD CONSTRAINT [fk_citaconf_cita] FOREIGN KEY ([cita_id]) REFERENCES [dbo].[cita] ([id]);
GO
ALTER TABLE [dbo].[cita_confirmacion] ADD CONSTRAINT [fk_citaconf_resultado] FOREIGN KEY ([resultado_id]) REFERENCES [dbo].[resultado_confirmacion] ([id]);
GO
ALTER TABLE [dbo].[cita_confirmacion] ADD CONSTRAINT [fk_citaconf_usuario] FOREIGN KEY ([usuario_id]) REFERENCES [dbo].[usuario] ([id]);
GO
ALTER TABLE [dbo].[odontologo] ADD CONSTRAINT [fk_odontologo_usuario] FOREIGN KEY ([usuario_id]) REFERENCES [dbo].[usuario] ([id]);
GO
ALTER TABLE [dbo].[LiquidacionCaja] ADD CONSTRAINT [FK_LiquidacionCaja_Sede] FOREIGN KEY ([SedeId]) REFERENCES [dbo].[sede] ([id]);
GO
ALTER TABLE [dbo].[ia_feedback] ADD CONSTRAINT [FK_ia_feedback_radiografia] FOREIGN KEY ([radiografia_id]) REFERENCES [dbo].[radiografia] ([id]);
GO
ALTER TABLE [dbo].[ia_feedback] ADD CONSTRAINT [FK_ia_feedback_usuario] FOREIGN KEY ([usuario_id]) REFERENCES [dbo].[usuario] ([id]);
GO
ALTER TABLE [dbo].[paciente_preferencia] ADD CONSTRAINT [fk_pacientepref_paciente] FOREIGN KEY ([paciente_id]) REFERENCES [dbo].[paciente] ([id]);
GO
ALTER TABLE [dbo].[paciente_preferencia] ADD CONSTRAINT [fk_pacientepref_preferencia] FOREIGN KEY ([preferencia_id]) REFERENCES [dbo].[preferencia_catalogo] ([id]);
GO
ALTER TABLE [dbo].[paciente] ADD CONSTRAINT [fk_paciente_estadocivil] FOREIGN KEY ([estado_civil_id]) REFERENCES [dbo].[estado_civil] ([id]);
GO
ALTER TABLE [dbo].[paciente] ADD CONSTRAINT [fk_paciente_genero] FOREIGN KEY ([genero_id]) REFERENCES [dbo].[genero] ([id]);
GO
ALTER TABLE [dbo].[paciente] ADD CONSTRAINT [fk_paciente_origen] FOREIGN KEY ([origen_id]) REFERENCES [dbo].[origen_paciente] ([id]);
GO
ALTER TABLE [dbo].[paciente] ADD CONSTRAINT [fk_paciente_referido] FOREIGN KEY ([referido_por_paciente_id]) REFERENCES [dbo].[paciente] ([id]);
GO
ALTER TABLE [dbo].[paciente] ADD CONSTRAINT [FK_paciente_responsable] FOREIGN KEY ([responsable_paciente_id]) REFERENCES [dbo].[paciente] ([id]);
GO
ALTER TABLE [dbo].[paciente] ADD CONSTRAINT [FK_paciente_sede] FOREIGN KEY ([sede_id]) REFERENCES [dbo].[sede] ([id]);
GO
ALTER TABLE [dbo].[paciente] ADD CONSTRAINT [fk_paciente_tiposangre] FOREIGN KEY ([tipo_sangre_id]) REFERENCES [dbo].[tipo_sangre] ([id]);
GO
ALTER TABLE [dbo].[acompanante_material] ADD CONSTRAINT [FK_am_acompanante] FOREIGN KEY ([acompanante_id]) REFERENCES [dbo].[acompanante] ([id]);
GO
ALTER TABLE [dbo].[acompanante_material] ADD CONSTRAINT [FK_am_material_espera] FOREIGN KEY ([material_espera_id]) REFERENCES [dbo].[material_espera] ([id]);
GO
ALTER TABLE [dbo].[refresh_token] ADD CONSTRAINT [FK_refresh_token_usuario] FOREIGN KEY ([usuario_id]) REFERENCES [dbo].[usuario] ([id]);
GO
ALTER TABLE [dbo].[Roles_Permisos] ADD CONSTRAINT [FK_Roles_Permisos_Permisos] FOREIGN KEY ([PermisosID]) REFERENCES [dbo].[Permisos] ([Id]);
GO
ALTER TABLE [dbo].[Roles_Permisos] ADD CONSTRAINT [FK_Roles_Permisos_rol] FOREIGN KEY ([RolID]) REFERENCES [dbo].[rol] ([id]);
GO
