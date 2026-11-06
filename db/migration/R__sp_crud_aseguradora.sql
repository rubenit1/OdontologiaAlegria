CREATE OR ALTER PROCEDURE [dbo].[sp_crud_aseguradora]
    @opcion CHAR(1),
    @id INT = NULL,
    @nombre NVARCHAR(100) = NULL,
	@estado BIT = NULL
AS
BEGIN
    SET NOCOUNT ON;

    BEGIN TRY
        -- Opcion 'C' (Create)
        IF @opcion = 'C'
        BEGIN
            IF EXISTS (SELECT 1 FROM aseguradora WHERE nombre = @nombre)
            BEGIN
                SELECT 'Error: Ya existe una aseguradora con ese nombre.' AS Mensaje, 500 AS Codigo;
                RETURN;
            END

            INSERT INTO aseguradora (nombre, estado)
            VALUES (@nombre, ISNULL(@estado, 1));

            SELECT 'Aseguradora creada correctamente.' AS Mensaje, 200 AS Codigo;
        END

        -- Opcion 'R' (Read All - por defecto, solo activos)
        ELSE IF @opcion = 'R'
        BEGIN
            SELECT * FROM aseguradora WHERE estado = 1;
        END

        -- Opcion 'I' (Read Individual)
        ELSE IF @opcion = 'I'
        BEGIN
            SELECT * FROM aseguradora WHERE id = @id;
        END

        -- Opcion 'U' (Update)
        ELSE IF @opcion = 'U'
        BEGIN
            IF NOT EXISTS (SELECT 1 FROM aseguradora WHERE id = @id)
            BEGIN
                 SELECT 'Error: No existe una aseguradora con ese ID.' AS Mensaje, 404 AS Codigo;
                 RETURN;
            END

            UPDATE aseguradora
            SET  
                nombre = ISNULL(@nombre, nombre),
				estado = ISNULL(@estado, estado)
            WHERE id = @id;

            SELECT 'Aseguradora actualizada correctamente.' AS Mensaje, 200 AS Codigo;
        END

        -- Opcion 'D' (Delete Logico)
        ELSE IF @opcion = 'D'
        BEGIN
            IF NOT EXISTS (SELECT 1 FROM aseguradora WHERE id = @id)
            BEGIN
                 SELECT 'Error: No existe una aseguradora con ese ID.' AS Mensaje, 404 AS Codigo;
                 RETURN;
            END
			
			--Validacion por si ya se encuentra desactivada 
            IF EXISTS (SELECT 1 FROM aseguradora WHERE id = @id AND estado = 0)
            BEGIN
                 SELECT 'Error: La aseguradora ya se encuentra inactiva.' AS Mensaje, 409 AS Codigo; -- 409 Conflict
                 RETURN;
            END

            UPDATE aseguradora SET estado = 0 WHERE id = @id;
            SELECT 'Aseguradora desactivada correctamente.' AS Mensaje, 200 AS Codigo;
        END

    END TRY
    BEGIN CATCH
        SELECT 'Error interno: ' + ERROR_MESSAGE() AS Mensaje, 500 AS Codigo;
    END CATCH
END
