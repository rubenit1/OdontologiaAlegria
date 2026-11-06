CREATE OR ALTER PROCEDURE [dbo].[sp_crud_paciente_seguro]
    @opcion CHAR(1),
    @id INT = NULL,
    @paciente_id INT = NULL,
    @aseguradora_id INT = NULL,
    @numero_poliza VARCHAR(255) = NULL,
    @titular_poliza VARCHAR(255) = NULL,
    @estado BIT = 1
AS
BEGIN
    SET NOCOUNT ON;

    BEGIN TRY

        IF @opcion = 'C'
        BEGIN
            -- Validar datos requeridos
            IF @paciente_id IS NULL OR @aseguradora_id IS NULL OR @numero_poliza IS NULL OR @titular_poliza IS NULL
            BEGIN
                SELECT 'Error: Faltan datos obligatorios para crear el seguro.' AS Mensaje, 400 AS Codigo;
                RETURN;
            END
            
            -- Validar que el paciente y la aseguradora existan 
            IF NOT EXISTS (SELECT 1 FROM dbo.paciente WHERE id = @paciente_id)
            BEGIN
                SELECT 'Error: El paciente asociado no existe.' AS Mensaje, 404 AS Codigo;
                RETURN;
            END

            IF NOT EXISTS (SELECT 1 FROM dbo.aseguradora WHERE id = @aseguradora_id)
            BEGIN
                SELECT 'Error: La aseguradora no existe.' AS Mensaje, 404 AS Codigo;
                RETURN;
            END

            INSERT INTO dbo.paciente_seguro (paciente_id, aseguradora_id, numero_poliza, titular_poliza, estado)
            VALUES (@paciente_id, @aseguradora_id, @numero_poliza, @titular_poliza, ISNULL(@estado, 1));
            
            DECLARE @nuevo_id INT = SCOPE_IDENTITY();
            SELECT 'Seguro de paciente creado correctamente.' AS Mensaje, 201 AS Codigo;
        END

        ELSE IF @opcion = 'R'
        BEGIN
            SELECT
                ps.id,
                ps.paciente_id,
                ps.aseguradora_id,
                a.nombre AS aseguradora_nombre, 
                ps.numero_poliza,
                ps.titular_poliza,
                ps.estado
            FROM dbo.paciente_seguro ps
            -- JOIN para que muestre asegurtadro valida
            INNER JOIN dbo.aseguradora a ON ps.aseguradora_id = a.id 
            WHERE ps.estado = 1
                AND (@paciente_id IS NULL OR ps.paciente_id = @paciente_id);
        END

        ELSE IF @opcion = 'I'
        BEGIN
            IF @id IS NULL
            BEGIN
                SELECT 'Error: ID de seguro es requerido para la opción I.' AS Mensaje, 400 AS Codigo;
                RETURN;
            END

            SELECT
                ps.id,
                ps.paciente_id,
                ps.aseguradora_id,
                a.nombre AS aseguradora_nombre,
                ps.numero_poliza,
                ps.titular_poliza,
                ps.estado
            FROM dbo.paciente_seguro ps
            INNER JOIN dbo.aseguradora a ON ps.aseguradora_id = a.id
            WHERE ps.id = @id;
        END

        ELSE IF @opcion = 'U'
        BEGIN
            IF @id IS NULL
            BEGIN
                SELECT 'Error: ID de seguro es requerido para la actualización.' AS Mensaje, 400 AS Codigo;
                RETURN;
            END

            IF NOT EXISTS (SELECT 1 FROM dbo.paciente_seguro WHERE id = @id)
            BEGIN
                SELECT 'Error: No existe un registro de seguro con ese ID.' AS Mensaje, 404 AS Codigo;
                RETURN;
            END

            -- Validar la aseguradora 
            IF @aseguradora_id IS NOT NULL AND NOT EXISTS (SELECT 1 FROM dbo.aseguradora WHERE id = @aseguradora_id)
            BEGIN
                SELECT 'Error: La nueva aseguradora no existe.' AS Mensaje, 404 AS Codigo;
                RETURN;
            END

            UPDATE dbo.paciente_seguro
            SET  
                paciente_id = ISNULL(@paciente_id, paciente_id),
                aseguradora_id = ISNULL(@aseguradora_id, aseguradora_id),
                numero_poliza = ISNULL(@numero_poliza, numero_poliza),
                titular_poliza = ISNULL(@titular_poliza, titular_poliza),
                estado = ISNULL(@estado, estado)
            WHERE id = @id;

            SELECT 'Seguro de paciente actualizado correctamente.' AS Mensaje, 204 AS Codigo;
        END

        ELSE IF @opcion = 'D'
        BEGIN
            IF @id IS NULL
            BEGIN
                SELECT 'Error: ID de seguro es requerido para la desactivación.' AS Mensaje, 400 AS Codigo;
                RETURN;
            END
            
            IF NOT EXISTS (SELECT 1 FROM dbo.paciente_seguro WHERE id = @id)
            BEGIN
                SELECT 'Error: No existe un registro de seguro con ese ID.' AS Mensaje, 404 AS Codigo;
                RETURN;
            END

            UPDATE dbo.paciente_seguro SET estado = 0 WHERE id = @id;

            SELECT 'Seguro de paciente desactivado correctamente.' AS Mensaje, 204 AS Codigo;
        END

    END TRY
    BEGIN CATCH
        SELECT 'Error interno: ' + ERROR_MESSAGE() AS Mensaje, 500 AS Codigo;
    END CATCH
END
