CREATE OR ALTER PROCEDURE sp_crud_contacto_emergencia
    @opcion CHAR(1),
    @id INT = NULL,
    @paciente_id INT = NULL,
    @nombre VARCHAR(255) = NULL,
    @parentesco VARCHAR(255) = NULL,
    @telefono INT = NULL, 
    @estado BIT = 1 
AS
BEGIN
    SET NOCOUNT ON;

    BEGIN TRY

        IF @opcion = 'C'
        BEGIN
            --Valida datos requeridos
            IF @paciente_id IS NULL OR @nombre IS NULL OR @parentesco IS NULL OR @telefono IS NULL
            BEGIN
                SELECT 'Error: Faltan datos obligatorios (paciente_id, nombre, parentesco, telefono).' AS Mensaje, 400 AS Codigo;
                RETURN;
            END
            
            -- Valida que el paciente exista
            IF NOT EXISTS (SELECT 1 FROM dbo.paciente WHERE id = @paciente_id AND estado = 1)
            BEGIN
                SELECT 'Error: El paciente asociado no existe o está inactivo.' AS Mensaje, 404 AS Codigo;
                RETURN;
            END

            INSERT INTO dbo.contacto_emergencia (paciente_id, nombre, parentesco, telefono, estado)
            VALUES (@paciente_id, @nombre, @parentesco, @telefono, ISNULL(@estado, 1));
            
            DECLARE @nuevo_id INT = SCOPE_IDENTITY();
            SELECT 'Contacto de emergencia creado correctamente.' AS Mensaje, @nuevo_id AS id;
        END

        ELSE IF @opcion = 'R'
        BEGIN
            -- Si se proporciona @paciente_id, lista solo los contactos de ese paciente.
            -- Si @paciente_id es NULL, lista todos los contactos activos.
            SELECT
                ce.id,
                ce.paciente_id,
                ce.nombre,
                ce.parentesco,
                ce.telefono,
                ce.estado
            FROM dbo.contacto_emergencia ce
            WHERE ce.estado = 1
                AND (@paciente_id IS NULL OR ce.paciente_id = @paciente_id);
        END

        ELSE IF @opcion = 'I'
        BEGIN
            IF @id IS NULL
            BEGIN
                SELECT 'Error: ID de contacto es requerido para la opción I.' AS Mensaje, 400 AS Codigo;
                RETURN;
            END

            SELECT
                id, paciente_id, nombre, parentesco, telefono, estado
            FROM dbo.contacto_emergencia
            WHERE id = @id;
        END

        ELSE IF @opcion = 'U'
        BEGIN
            IF @id IS NULL
            BEGIN
                SELECT 'Error: ID de contacto es requerido para la actualización.' AS Mensaje, 400 AS Codigo;
                RETURN;
            END

            IF NOT EXISTS (SELECT 1 FROM dbo.contacto_emergencia WHERE id = @id)
            BEGIN
                SELECT 'Error: No existe un contacto de emergencia con ese ID.' AS Mensaje, 404 AS Codigo;
                RETURN;
            END

            UPDATE dbo.contacto_emergencia
            SET  
                paciente_id = ISNULL(@paciente_id, paciente_id),
                nombre = ISNULL(@nombre, nombre),
                parentesco = ISNULL(@parentesco, parentesco),
                telefono = ISNULL(@telefono, telefono),
                estado = ISNULL(@estado, estado) -- Lógica BIT
            WHERE id = @id;

            SELECT 'Contacto de emergencia actualizado correctamente.' AS Mensaje;
        END

        ELSE IF @opcion = 'D'
        BEGIN
            IF @id IS NULL
            BEGIN
                SELECT 'Error: ID de contacto es requerido para la desactivación.' AS Mensaje, 400 AS Codigo;
                RETURN;
            END
            
            IF NOT EXISTS (SELECT 1 FROM dbo.contacto_emergencia WHERE id = @id)
            BEGIN
                SELECT 'Error: No existe un contacto de emergencia con ese ID.' AS Mensaje, 404 AS Codigo;
                RETURN;
            END

            UPDATE dbo.contacto_emergencia SET estado = 0 WHERE id = @id; 

            SELECT 'Contacto de emergencia desactivado correctamente.' AS Mensaje;
        END

    END TRY
    BEGIN CATCH
        SELECT 'Error interno: ' + ERROR_MESSAGE() AS Mensaje, 500 AS Codigo;
    END CATCH
END
