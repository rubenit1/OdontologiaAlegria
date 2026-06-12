-- ============================================================
-- 029 — Pacientes menores de edad + responsable/tutor
--  · Relaja la validación de creación del SP: solo nombre,
--    apellido y género son obligatorios (emergencias/menores
--    pueden entrar sin DPI, fecha de nacimiento ni dirección).
--  · direccion pasa a nullable.
--  · Nuevas columnas en paciente para menor + responsable:
--      es_menor, responsable_paciente_id (FK a paciente),
--      responsable_nombre, responsable_dpi, responsable_telefono,
--      responsable_parentesco.
--  · sp_crud_paciente: nuevos parámetros en C/U y columnas en R.
-- ============================================================

BEGIN TRANSACTION;

-- 1. direccion opcional
ALTER TABLE dbo.paciente ALTER COLUMN direccion VARCHAR(255) NULL;

-- 2. Columnas de menor / responsable
ALTER TABLE dbo.paciente ADD
    es_menor                BIT          NOT NULL DEFAULT 0,
    responsable_paciente_id INT          NULL,
    responsable_nombre      VARCHAR(255) NULL,
    responsable_dpi         VARCHAR(20)  NULL,
    responsable_telefono    VARCHAR(20)  NULL,
    responsable_parentesco  VARCHAR(50)  NULL;

COMMIT;
GO

-- FK del responsable hacia otro paciente (cuando el tutor ya es paciente)
ALTER TABLE dbo.paciente WITH NOCHECK
    ADD CONSTRAINT FK_paciente_responsable
    FOREIGN KEY (responsable_paciente_id) REFERENCES dbo.paciente(id);
GO

-- 3. SP actualizado
CREATE OR ALTER PROCEDURE [dbo].[sp_crud_paciente]
    @opcion CHAR(1),
    @id INT = NULL,
    @nombre VARCHAR(255) = NULL,
    @apellido VARCHAR(255) = NULL,
    @fecha_nacimiento DATE = NULL,
    @genero_id INT = NULL,
    @estado_civil_id INT = NULL,
    @dpi VARCHAR(20) = NULL,
    @nit VARCHAR(20) = NULL,
    @direccion VARCHAR(255) = NULL,
    @email VARCHAR(255) = NULL,
    @telefono INT = NULL,
    @telefono_secundario VARCHAR(20) = NULL,
    @telefono_terciario VARCHAR(20) = NULL,
    @tipo_sangre_id INT = NULL,
    @origen_id INT = NULL,
    @referido_por_paciente_id INT = NULL,
    @sede_id INT = NULL,
    @estado BIT = NULL,
    @instagram VARCHAR(255) = NULL,
    @tiktok VARCHAR(255) = NULL,
    @facebook VARCHAR(255) = NULL,
    @Nombre2 VARCHAR(50) = NULL,
    @Apellido2 VARCHAR(50) = NULL,
    @tiene_hijos BIT = NULL,
    -- NUEVOS: menor / responsable
    @es_menor BIT = NULL,
    @responsable_paciente_id INT = NULL,
    @responsable_nombre VARCHAR(255) = NULL,
    @responsable_dpi VARCHAR(20) = NULL,
    @responsable_telefono VARCHAR(20) = NULL,
    @responsable_parentesco VARCHAR(50) = NULL
AS
BEGIN
    SET NOCOUNT ON;

    IF @opcion = 'C'
    BEGIN
        -- Solo nombre, apellido y género son obligatorios.
        -- DPI / fecha de nacimiento / dirección son opcionales (emergencias, menores, antiguos).
        IF @nombre IS NULL OR @apellido IS NULL OR @genero_id IS NULL
        BEGIN
            SELECT 'Error: Faltan datos obligatorios (nombre, apellido, género).' AS Mensaje, 400 AS Codigo;
            RETURN;
        END

        INSERT INTO dbo.paciente (
            nombre, apellido, fecha_nacimiento, genero_id, estado_civil_id, dpi, nit, direccion, email,
            tipo_sangre_id, origen_id, referido_por_paciente_id, sede_id, fecha_registro, estado,
            telefono, telefono_secundario, telefono_terciario,
            instagram, tiktok, facebook, Nombre2, Apellido2, tiene_hijos,
            es_menor, responsable_paciente_id, responsable_nombre, responsable_dpi, responsable_telefono, responsable_parentesco
        )
        VALUES (
            @nombre, @apellido, @fecha_nacimiento, @genero_id, @estado_civil_id, @dpi, @nit, @direccion, @email,
            @tipo_sangre_id, @origen_id, @referido_por_paciente_id, @sede_id, GETDATE(), ISNULL(@estado, 1),
            @telefono, @telefono_secundario, @telefono_terciario,
            @instagram, @tiktok, @facebook, @Nombre2, @Apellido2, ISNULL(@tiene_hijos, 0),
            ISNULL(@es_menor, 0), @responsable_paciente_id, @responsable_nombre, @responsable_dpi, @responsable_telefono, @responsable_parentesco
        );

        DECLARE @nuevo_id INT = SCOPE_IDENTITY();

        SELECT
            p.id, p.nombre, p.Nombre2 AS SegundoNombre, p.apellido, p.Apellido2 AS SegundoApellido,
            p.fecha_nacimiento AS FechaNacimiento, p.dpi, p.nit,
            p.direccion, p.email,
            p.telefono, p.telefono_secundario AS TelefonoSecundario, p.telefono_terciario AS TelefonoTerciario,
            p.fecha_registro AS FechaRegistro, p.estado,
            p.instagram, p.tiktok, p.facebook, p.tiene_hijos AS TieneHijos,
            p.genero_id AS GeneroId, g.nombre AS GeneroNombre,
            p.estado_civil_id AS EstadoCivilId, ec.nombre AS EstadoCivilNombre,
            p.tipo_sangre_id AS TipoSangreId, ts.nombre AS TipoSangreNombre,
            p.origen_id AS OrigenId, op.nombre AS OrigenNombre,
            p.referido_por_paciente_id AS ReferidoPorPacienteId,
            p.sede_id AS SedeId, s.nombre AS SedeNombre,
            p.es_menor AS EsMenor,
            p.responsable_paciente_id AS ResponsablePacienteId,
            COALESCE(rp.nombre + ' ' + rp.apellido, p.responsable_nombre) AS ResponsableNombre,
            p.responsable_dpi AS ResponsableDpi,
            COALESCE(p.responsable_telefono, CAST(rp.telefono AS VARCHAR(20))) AS ResponsableTelefono,
            p.responsable_parentesco AS ResponsableParentesco
        FROM dbo.paciente p
        LEFT JOIN dbo.genero g ON p.genero_id = g.id
        LEFT JOIN dbo.estado_civil ec ON p.estado_civil_id = ec.id
        LEFT JOIN dbo.tipo_sangre ts ON p.tipo_sangre_id = ts.id
        LEFT JOIN dbo.origen_paciente op ON p.origen_id = op.id
        LEFT JOIN dbo.sede s ON p.sede_id = s.id
        LEFT JOIN dbo.paciente rp ON p.responsable_paciente_id = rp.id
        WHERE p.id = @nuevo_id;
    END

    ELSE IF @opcion = 'R'
    BEGIN
        SELECT
            p.id, p.nombre, p.Nombre2 AS SegundoNombre, p.apellido, p.Apellido2 AS SegundoApellido,
            p.fecha_nacimiento AS FechaNacimiento, p.dpi, p.nit,
            p.direccion, p.email,
            p.telefono, p.telefono_secundario AS TelefonoSecundario, p.telefono_terciario AS TelefonoTerciario,
            p.fecha_registro AS FechaRegistro, p.estado,
            p.instagram, p.tiktok, p.facebook, p.tiene_hijos AS TieneHijos,
            p.genero_id AS GeneroId, g.nombre AS GeneroNombre,
            p.estado_civil_id AS EstadoCivilId, ec.nombre AS EstadoCivilNombre,
            p.tipo_sangre_id AS TipoSangreId, ts.nombre AS TipoSangreNombre,
            p.origen_id AS OrigenId, op.nombre AS OrigenNombre,
            p.referido_por_paciente_id AS ReferidoPorPacienteId,
            p.sede_id AS SedeId, s.nombre AS SedeNombre,
            p.es_menor AS EsMenor,
            p.responsable_paciente_id AS ResponsablePacienteId,
            COALESCE(rp.nombre + ' ' + rp.apellido, p.responsable_nombre) AS ResponsableNombre,
            p.responsable_dpi AS ResponsableDpi,
            COALESCE(p.responsable_telefono, CAST(rp.telefono AS VARCHAR(20))) AS ResponsableTelefono,
            p.responsable_parentesco AS ResponsableParentesco
        FROM dbo.paciente p
        LEFT JOIN dbo.genero g ON p.genero_id = g.id
        LEFT JOIN dbo.estado_civil ec ON p.estado_civil_id = ec.id
        LEFT JOIN dbo.tipo_sangre ts ON p.tipo_sangre_id = ts.id
        LEFT JOIN dbo.origen_paciente op ON p.origen_id = op.id
        LEFT JOIN dbo.sede s ON p.sede_id = s.id
        LEFT JOIN dbo.paciente rp ON p.responsable_paciente_id = rp.id
        WHERE (@id IS NULL OR p.id = @id)
          AND (@estado IS NULL OR p.estado = @estado);
    END

    ELSE IF @opcion = 'U'
    BEGIN
        IF @id IS NULL
        BEGIN
            SELECT 'Error: El ID del paciente es obligatorio para actualizar.' AS Mensaje, 400 AS Codigo;
            RETURN;
        END

        UPDATE dbo.paciente
        SET
            nombre = ISNULL(@nombre, nombre),
            apellido = ISNULL(@apellido, apellido),
            fecha_nacimiento = ISNULL(@fecha_nacimiento, fecha_nacimiento),
            genero_id = ISNULL(@genero_id, genero_id),
            estado_civil_id = ISNULL(@estado_civil_id, estado_civil_id),
            dpi = ISNULL(@dpi, dpi),
            nit = ISNULL(@nit, nit),
            direccion = ISNULL(@direccion, direccion),
            email = ISNULL(@email, email),
            tipo_sangre_id = ISNULL(@tipo_sangre_id, tipo_sangre_id),
            origen_id = ISNULL(@origen_id, origen_id),
            referido_por_paciente_id = ISNULL(@referido_por_paciente_id, referido_por_paciente_id),
            sede_id = @sede_id,
            estado = ISNULL(@estado, estado),
            telefono = ISNULL(@telefono, telefono),
            telefono_secundario = ISNULL(@telefono_secundario, telefono_secundario),
            telefono_terciario = ISNULL(@telefono_terciario, telefono_terciario),
            instagram = ISNULL(@instagram, instagram),
            tiktok = ISNULL(@tiktok, tiktok),
            facebook = ISNULL(@facebook, facebook),
            Nombre2 = ISNULL(@Nombre2, Nombre2),
            Apellido2 = ISNULL(@Apellido2, Apellido2),
            tiene_hijos = ISNULL(@tiene_hijos, tiene_hijos),
            -- Menor/responsable: asignación directa para permitir activar/desactivar
            es_menor = ISNULL(@es_menor, es_menor),
            responsable_paciente_id = @responsable_paciente_id,
            responsable_nombre = @responsable_nombre,
            responsable_dpi = @responsable_dpi,
            responsable_telefono = @responsable_telefono,
            responsable_parentesco = @responsable_parentesco
        WHERE id = @id;

        SELECT 'Paciente actualizado correctamente.' AS Mensaje, 204 AS Codigo;
    END

    ELSE IF @opcion = 'D'
    BEGIN
        IF @id IS NULL
        BEGIN
            SELECT 'Error: El ID del paciente es obligatorio para eliminar.' AS Mensaje, 400 AS Codigo;
            RETURN;
        END

        UPDATE dbo.paciente SET estado = 0 WHERE id = @id;
        SELECT 'Paciente eliminado lógicamente.' AS Mensaje, 204 AS Codigo;
    END
END
GO
-- ROLLBACK;
