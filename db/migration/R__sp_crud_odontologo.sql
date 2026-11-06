CREATE OR ALTER PROCEDURE [dbo].[sp_crud_odontologo] 
    @opcion CHAR(1),
    @id INT = NULL,
    @usuario_id INT = NULL,
    @nombre VARCHAR(255) = NULL,
    @apellido VARCHAR(255) = NULL,
    @matricula VARCHAR(255) = NULL,
    @estado BIT = NULL,
    @especialidades AS dbo.TipoTablaEspecialidad READONLY,
    @sedes AS dbo.TipoTablaSede READONLY
AS
BEGIN
    SET NOCOUNT ON;

    BEGIN TRY

        IF @opcion = 'C'
        BEGIN
            -- Validacion usuario --
            IF EXISTS (SELECT 1 FROM odontologo WHERE usuario_id = @usuario_id)
            BEGIN
                SELECT 'Error: Este usuario ya está registrado como odontólogo.' AS Mensaje, 500 AS Codigo;
                RETURN;
            END
            IF EXISTS (SELECT 1 FROM odontologo WHERE matricula = @matricula)
            BEGIN
                SELECT 'Error: Ya existe un odontólogo con esa matrícula.' AS Mensaje, 500 AS Codigo;
                RETURN;
            END

            INSERT INTO odontologo (usuario_id, nombre, apellido, matricula, estado)
            VALUES (@usuario_id, @nombre, @apellido, @matricula, ISNULL(@estado, 1));
            DECLARE @nuevo_id INT = SCOPE_IDENTITY();

            -- Insert de las relaciones
            INSERT INTO odontologo_especialidad (odontologo_id, especialidad_id, estado)
            SELECT @nuevo_id, especialidad_id, 1 FROM @especialidades;

            INSERT INTO odontologo_sede (odontologo_id, sede_id, estado)
            SELECT @nuevo_id, sede_id, 1 FROM @sedes;

            SELECT 'Odontólogo creado correctamente.' AS Mensaje, @nuevo_id AS id;
        END

        --esta se concatena con las relaciones de las tablas.
        ELSE IF @opcion = 'R'
        BEGIN
            SELECT 
                o.id,
                o.usuario_id,   -- lo usa el presupuesto: plan_detalle.medico_asignado_id = usuario.id 
                o.nombre, 
                o.apellido, 
                o.matricula, 
                o.estado,
                -- Aca concatena tanto sedes como especialidad
                STUFF((
                    SELECT ', ' + e.nombre
                    FROM odontologo_especialidad oe
                    JOIN especialidad e ON oe.especialidad_id = e.id
                    WHERE oe.odontologo_id = o.id
                      AND oe.estado = 1
                      AND e.estado = 1
                    FOR XML PATH(''), TYPE
                ).value('.', 'NVARCHAR(MAX)'), 1, 2, '') AS Especialidades,
               
                STUFF((
                    SELECT ', ' + s.nombre
                    FROM odontologo_sede os
                    JOIN sede s ON os.sede_id = s.id
                    WHERE os.odontologo_id = o.id
                      AND os.estado = 1
                      AND s.estado = 1
                    FOR XML PATH(''), TYPE
                ).value('.', 'NVARCHAR(MAX)'), 1, 2, '') AS Sedes
            FROM odontologo o
            WHERE o.estado = 1;
        END

		-- se dividio en 3 bloques para la busqueda detalla de datos.
        ELSE IF @opcion = 'I'
        BEGIN
            -- Bloque 1 se detalla los datos del Odontólogo
            SELECT id, usuario_id, nombre, apellido, matricula, estado FROM odontologo WHERE id = @id;

            -- Bloque 2 son todas las especialidades que tenga el Odontologo.
            SELECT oe.especialidad_id, e.nombre AS especialidad_nombre
            FROM odontologo_especialidad oe
            JOIN especialidad e ON oe.especialidad_id = e.id
            WHERE oe.odontologo_id = @id AND oe.estado = 1 AND e.estado = 1;

            -- bloque 3 son todas las sedes que tenga el odontologo activas.
            SELECT os.sede_id, s.nombre AS sede_nombre, s.direccion
            FROM odontologo_sede os
            JOIN sede s ON os.sede_id = s.id
            WHERE os.odontologo_id = @id AND os.estado = 1 AND s.estado = 1;
        END

        ELSE IF @opcion = 'U'
        BEGIN
            IF NOT EXISTS (SELECT 1 FROM odontologo WHERE id = @id)
            BEGIN
                 SELECT 'Error: No existe un odontólogo con ese ID.' AS Mensaje, 404 AS Codigo;
                 RETURN;
            END

            UPDATE odontologo
            SET nombre = ISNULL(@nombre, nombre), apellido = ISNULL(@apellido, apellido),
                matricula = ISNULL(@matricula, matricula), estado = ISNULL(@estado, estado)
            WHERE id = @id;

            -- aca hace un revision si existe y sino existe realice el insert 
            MERGE odontologo_especialidad AS Target
            USING @especialidades AS Source
            ON (Target.odontologo_id = @id AND Target.especialidad_id = Source.especialidad_id)
            WHEN NOT MATCHED BY TARGET THEN
                INSERT (odontologo_id, especialidad_id, estado) 
                VALUES (@id, Source.especialidad_id, 1);

            --mismo caso hace la revision sino existe la integra.
            MERGE odontologo_sede AS Target
            USING @sedes AS Source
            ON (Target.odontologo_id = @id AND Target.sede_id = Source.sede_id)
            WHEN NOT MATCHED BY TARGET THEN
                INSERT (odontologo_id, sede_id, estado) 
                VALUES (@id, Source.sede_id, 1);

            SELECT 'Odontólogo actualizado correctamente. (Solo se agregaron nuevas relaciones)' AS Mensaje, 200 AS Codigo;
        END

        ELSE IF @opcion = 'D'
        BEGIN
            IF NOT EXISTS (SELECT 1 FROM odontologo WHERE id = @id)
            BEGIN
                 SELECT 'Error: No existe un odontólogo con ese ID.' AS Mensaje, 404 AS Codigo;
                 RETURN;
            END
            
            IF EXISTS (SELECT 1 FROM odontologo WHERE id = @id AND estado = 0)
            BEGIN
                 SELECT 'Error: El odontólogo ya se encuentra inactivo.' AS Mensaje, 409 AS Codigo;
                 RETURN;
            END

            -- aca desactiva de una vez todo.
            UPDATE odontologo SET estado = 0 WHERE id = @id;
            UPDATE odontologo_especialidad SET estado = 0 WHERE odontologo_id = @id;
            UPDATE odontologo_sede SET estado = 0 WHERE odontologo_id = @id;

            SELECT 'Odontólogo desactivado correctamente.' AS Mensaje, 200 AS Codigo;
        END

    END TRY
    BEGIN CATCH
        SELECT 'Error interno: ' + ERROR_MESSAGE() AS Mensaje, 500 AS Codigo;
    END CATCH
END



---Forma de probarlo

--DECLARE @especialidades AS dbo.TipoTablaEspecialidad;
--DECLARE @sedes AS dbo.TipoTablaSede;
--DECLARE @id_odontologo INT

--INSERT INTO @especialidades (especialidad_id) VALUES (1);
--INSERT INTO @sedes (sede_id) VALUES (1);

---- opcion 1 C
--EXEC sp_crud_odontologo
--    @opcion = 'C',
--    @usuario_id = 2, -- ahorita no jala porque no tenemos usuarios.
--    @nombre = 'Dr. Juan',
--    @apellido = 'Vargas',
--    @matricula = 'MP678',
--    @especialidades = @especialidades,
--    @sedes = @sedes;

----Guardar el ID para las siguientes pruebas
--SET @id_odontologo = (SELECT MAX(id) FROM odontologo WHERE matricula = 'MP678'); 
--SELECT 'ID Creado:', @id_odontologo AS OdontologoID;
--SELECT 'Relaciones Creadas:', * FROM odontologo_especialidad WHERE odontologo_id = @id_odontologo;
---- Resultado Esperado: 2 Especialidades (1, 2) y 2 Sedes (1, 3), todas con estado=1.

--opcion 2 R
--EXEC sp_crud_odontologo @opcion = 'R'

-- opcion 3 I
--EXEC sp_crud_odontologo @opcion = 'I', @id = @id_odontologo; 

-- opcion 4 U
-- debemos limpiar variables
--DELETE FROM @especialidades;
--DELETE FROM @sedes;

---- ASIGNAR NUEVOS DATOS (SOLO LO QUE QUEREMOS AGREGAR O REAFIRMAR)
---- Especialidades: Mantiene 1, Mantiene 2, AGREGA 3. (Solo enviamos 1, 2)
--INSERT INTO @especialidades (especialidad_id) VALUES (1), (2); 
---- Sedes: Mantiene 1, Mantiene 3, AGREGA 2. (Solo enviamos 1, 3, 2)
--INSERT INTO @sedes (sede_id) VALUES (1), (3), (2); 

---- EJECUTAR UPDATE
--EXEC sp_crud_odontologo
--    @opcion = 'U',
--    @id = @id_odontologo,
--    @nombre = 'Dr. Juan Daniel', -- Cambiamos el nombre para ver la actualización simple
--    @especialidades = @especialidades,
--    @sedes = @sedes;

---- VERIFICACIÓN FINAL DEL HISTORIAL:
--SELECT 'Especialidades - Historial:' AS Tabla, * FROM odontologo_especialidad WHERE odontologo_id = @id_odontologo; 
--SELECT 'Sedes - Historial:' AS Tabla, * FROM odontologo_sede WHERE odontologo_id = @id_odontologo;

--opcion 5 D
--EXEC sp_crud_odontologo
--    @opcion = 'D',
--    @id = @id_odontologo;
