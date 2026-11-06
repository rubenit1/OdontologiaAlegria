CREATE OR ALTER PROCEDURE [dbo].[sp_crud_paciente_completo]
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
    @telefono VARCHAR(50) = NULL, 
    @tipo_sangre_id INT = NULL,
    @origen_id INT = NULL,
    @referido_por_paciente_id INT = NULL,
    @sede_id INT = NULL,
    @estado BIT = 1,
    
    -- Parametros para las tablas detalles (TVPs)
    @tvp_padecimientos dbo.tt_paciente_padecimiento READONLY,
    @tvp_seguros dbo.tt_paciente_seguro READONLY,
    @tvp_medicamento_actual dbo.tt_pac_med_actual READONLY,
    @tvp_alergia_medicamento dbo.tt_pac_alergia_med READONLY,
    @tvp_preferencia dbo.tt_pac_preferencia READONLY
AS
BEGIN
    SET NOCOUNT ON;

    DECLARE @nuevo_paciente_id INT;

    BEGIN TRY

        IF @opcion = 'C'
        BEGIN
            BEGIN TRANSACTION;

            -- 1. Validaciones DPI duplicado
            IF EXISTS (SELECT 1 FROM dbo.paciente WHERE dpi = @dpi)
            BEGIN
                SELECT 'Error: Ya existe un paciente con este DPI.' AS Mensaje, 500 AS Codigo;
                ROLLBACK TRANSACTION;
                RETURN;
            END

            -- 2. Inserción en la tabla paciente
            INSERT INTO dbo.paciente (
                nombre, apellido, fecha_nacimiento, genero_id, estado_civil_id, 
                dpi, nit, direccion, email, tipo_sangre_id, origen_id, 
                referido_por_paciente_id, sede_id, fecha_registro, estado,
                telefono 
            )
            VALUES (
                @nombre, @apellido, @fecha_nacimiento, @genero_id, @estado_civil_id, 
                @dpi, @nit, @direccion, @email, @tipo_sangre_id, @origen_id, 
                @referido_por_paciente_id, @sede_id, GETDATE(), ISNULL(@estado, 1),
                @telefono 
            );
            
            SET @nuevo_paciente_id = SCOPE_IDENTITY();

            -- ********** Inserción en tablas de detalle (TVPs) - ACTUALIZADO **********

            -- Padecimientos (AGREGADO 'estado')
            INSERT INTO dbo.paciente_padecimiento (paciente_id, padecimiento_id, observacion, estado)
            SELECT @nuevo_paciente_id, tp.padecimiento_id, tp.observacion, ISNULL(tp.estado, 1) FROM @tvp_padecimientos tp WHERE EXISTS (SELECT 1 FROM @tvp_padecimientos);

            -- Seguros (Ya era correcto, se mantiene)
            INSERT INTO dbo.paciente_seguro (paciente_id, aseguradora_id, numero_poliza, titular_poliza, estado)
            SELECT @nuevo_paciente_id, ts.aseguradora_id, ts.numero_poliza, ts.titular_poliza, ts.estado FROM @tvp_seguros ts WHERE EXISTS (SELECT 1 FROM @tvp_seguros);

            -- Medicamento Actual (AGREGADO 'estado')
            INSERT INTO dbo.paciente_medicamento_actual (paciente_id, medicamento_id, dosis, frecuencia, estado)
            SELECT @nuevo_paciente_id, tm.medicamento_id, tm.dosis, tm.frecuencia, ISNULL(tm.estado, 1) FROM @tvp_medicamento_actual tm WHERE EXISTS (SELECT 1 FROM @tvp_medicamento_actual);

            -- Alergias a Medicamentos (AGREGADO 'estado')
            INSERT INTO dbo.paciente_alergia_medicamento (paciente_id, medicamento_id, reaccion_observada, estado)
            SELECT @nuevo_paciente_id, ta.medicamento_id, ta.reaccion_observada, ISNULL(ta.estado, 1) FROM @tvp_alergia_medicamento ta WHERE EXISTS (SELECT 1 FROM @tvp_alergia_medicamento);

            -- Preferencias (AGREGADO 'estado')
            INSERT INTO dbo.paciente_preferencia (paciente_id, preferencia_id, nota, estado)
            SELECT @nuevo_paciente_id, tp.preferencia_id, tp.nota, ISNULL(tp.estado, 1) FROM @tvp_preferencia tp WHERE EXISTS (SELECT 1 FROM @tvp_preferencia);

            -- Confirmar la transacción
            COMMIT TRANSACTION;
            
            SELECT 'Paciente y sus 5 tablas de detalle creados correctamente.' AS Mensaje, @nuevo_paciente_id AS id;
        END

        ELSE IF @opcion = 'R'
        BEGIN
            SELECT 
                p.id, p.nombre, p.apellido, p.dpi, p.email, p.fecha_registro,
                p.telefono, -- LECTURA: Campo telefono
                g.nombre AS genero_nombre, ec.nombre AS estado_civil_nombre,
                ts.nombre AS tipo_sangre_nombre, s.nombre AS sede_nombre 
            FROM dbo.paciente p
            LEFT JOIN dbo.genero g ON p.genero_id = g.id
            LEFT JOIN dbo.estado_civil ec ON p.estado_civil_id = ec.id
            LEFT JOIN dbo.tipo_sangre ts ON p.tipo_sangre_id = ts.id
            LEFT JOIN dbo.sede s ON p.sede_id = s.id 
            WHERE p.estado = 1;
        END

        ELSE IF @opcion = 'I'
        BEGIN
            SELECT 
                p.id, p.nombre, p.apellido, p.fecha_nacimiento, p.dpi, p.nit, p.direccion, p.email,
                p.fecha_registro, p.estado,
                p.telefono,
                p.genero_id, g.nombre AS genero_nombre, p.estado_civil_id, ec.nombre AS estado_civil_nombre,
                p.tipo_sangre_id, ts.nombre AS tipo_sangre_nombre, p.origen_id, op.nombre AS origen_nombre,
                p.referido_por_paciente_id, p.sede_id, s.nombre AS sede_nombre 
            FROM dbo.paciente p
            LEFT JOIN dbo.genero g ON p.genero_id = g.id
            LEFT JOIN dbo.estado_civil ec ON p.estado_civil_id = ec.id
            LEFT JOIN dbo.tipo_sangre ts ON p.tipo_sangre_id = ts.id
            LEFT JOIN dbo.origen_paciente op ON p.origen_id = op.id
            LEFT JOIN dbo.sede s ON p.sede_id = s.id 
            WHERE p.id = @id;
        END

        ELSE IF @opcion = 'U'
        BEGIN
            IF NOT EXISTS (SELECT 1 FROM dbo.paciente WHERE id = @id)
            BEGIN
                 SELECT 'Error: No existe un paciente con ese ID.' AS Mensaje, 404 AS Codigo;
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
                nit = @nit,
                direccion = ISNULL(@direccion, direccion),
                email = @email,
                tipo_sangre_id = ISNULL(@tipo_sangre_id, tipo_sangre_id),
                origen_id = ISNULL(@origen_id, origen_id),
                referido_por_paciente_id = @referido_por_paciente_id,
                sede_id = ISNULL(@sede_id, sede_id),
                estado = ISNULL(@estado, estado),
                telefono = ISNULL(@telefono, telefono) -- ACTUALIZACIÓN: Campo telefono
            WHERE id = @id;

            SELECT 'Paciente actualizado correctamente.' AS Mensaje;
        END

        ELSE IF @opcion = 'D'
        BEGIN
            IF NOT EXISTS (SELECT 1 FROM dbo.paciente WHERE id = @id)
            BEGIN
                 SELECT 'Error: No existe un paciente con ese ID.' AS Mensaje, 404 AS Codigo;
                 RETURN;
            END
            
            IF EXISTS (SELECT 1 FROM dbo.paciente WHERE id = @id AND estado = 0)
            BEGIN
                 SELECT 'Error: El paciente ya se encuentra inactivo.' AS Mensaje, 409 AS Codigo;
                 RETURN;
            END

            UPDATE dbo.paciente SET estado = 0 WHERE id = @id;

            SELECT 'Paciente desactivado correctamente.' AS Mensaje;
        END

    END TRY
    BEGIN CATCH
        IF @@TRANCOUNT > 0
            ROLLBACK TRANSACTION;
            
        SELECT 'Error interno: ' + ERROR_MESSAGE() AS Mensaje, 500 AS Codigo;
    END CATCH
END


--TABLAS TIPO
-- Si existe, eliminar el tipo de tabla primero
--IF TYPE_ID(N'dbo.tt_paciente_padecimiento') IS NOT NULL
--    DROP TYPE dbo.tt_paciente_padecimiento;
--GO

--CREATE TYPE dbo.tt_paciente_padecimiento AS TABLE
--(
--    padecimiento_id INT NOT NULL,
--    observacion TEXT NULL,
--    estado BIT NOT NULL DEFAULT 1 -- ¡CAMBIO AGREGADO!
--);
--GO

---- Si existe, eliminar el tipo de tabla primero
--IF TYPE_ID(N'dbo.tt_pac_med_actual') IS NOT NULL
--    DROP TYPE dbo.tt_pac_med_actual;
--GO

--CREATE TYPE dbo.tt_pac_med_actual AS TABLE
--(
--    medicamento_id INT NOT NULL,
--    dosis VARCHAR(255) NULL,
--    frecuencia VARCHAR(255) NULL,
--    estado BIT NOT NULL DEFAULT 1 -- ¡CAMBIO AGREGADO!
--);
--GO

---- Si existe, eliminar el tipo de tabla primero
--IF TYPE_ID(N'dbo.tt_pac_alergia_med') IS NOT NULL
--    DROP TYPE dbo.tt_pac_alergia_med;
--GO

--CREATE TYPE dbo.tt_pac_alergia_med AS TABLE
--(
--    medicamento_id INT NOT NULL,
--    reaccion_observada TEXT NULL,
--    estado BIT NOT NULL DEFAULT 1 -- ¡CAMBIO AGREGADO!
--);
--GO

---- Si existe, eliminar el tipo de tabla primero
--IF TYPE_ID(N'dbo.tt_pac_preferencia') IS NOT NULL
--    DROP TYPE dbo.tt_pac_preferencia;
--GO

--CREATE TYPE dbo.tt_pac_preferencia AS TABLE
--(
--    preferencia_id INT NOT NULL,
--    nota VARCHAR(255) NULL,
--    estado BIT NOT NULL DEFAULT 1 -- ¡CAMBIO AGREGADO!
--);
--GO

---- Si existe, eliminar el tipo de tabla primero
--IF TYPE_ID(N'dbo.tt_paciente_seguro') IS NOT NULL
--    DROP TYPE dbo.tt_paciente_seguro;
--GO

--CREATE TYPE dbo.tt_paciente_seguro AS TABLE
--(
--    aseguradora_id INT NOT NULL,
--    numero_poliza VARCHAR(255) NOT NULL,
--    titular_poliza VARCHAR(255) NOT NULL,
--    estado BIT NOT NULL DEFAULT 1 -- Se mantiene el campo estado
--);
--GO
