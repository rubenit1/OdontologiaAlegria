CREATE OR ALTER PROCEDURE [dbo].[sp_crud_tratamiento]
    @opcion CHAR(1),
    @id INT = NULL,
    @procedimiento_id INT = NULL,
    @pieza_dental_id INT = NULL, 
    @estado BIT = NULL, 
    @notas VARCHAR(MAX) = NULL 
AS
BEGIN
    SET NOCOUNT ON;

    
    DECLARE @ESTADO_ACTIVO BIT = 1;
    DECLARE @ESTADO_INACTIVO BIT = 0;

    BEGIN TRANSACTION
    BEGIN TRY
        
        IF @opcion = 'C'
        BEGIN
            IF @procedimiento_id IS NULL 
            BEGIN
                SELECT 'Error: El ID del procedimiento es obligatorio.' AS Mensaje, 400 AS Codigo;
                ROLLBACK TRANSACTION; RETURN;
            END
            
            INSERT INTO dbo.tratamiento (procedimiento_id, pieza_dental_id, estado, notas)
            VALUES (@procedimiento_id, @pieza_dental_id, ISNULL(@estado, @ESTADO_ACTIVO), @notas);

            SELECT 'Tratamiento registrado correctamente.' AS Mensaje, 201 AS Codigo;
        END

        ELSE IF @opcion = 'R'
        BEGIN
            IF @estado IS NULL AND @id IS NULL AND @procedimiento_id IS NULL
            BEGIN
                SET @estado = @ESTADO_ACTIVO;
            END

            SELECT
                t.id, 
                t.procedimiento_id, pro.nombre AS nombre_procedimiento,
                t.pieza_dental_id, pz.nombre AS nombre_pieza,
                t.estado, 
                CASE t.estado WHEN 1 THEN 'Activo' ELSE 'Inactivo/Anulado' END AS estado_descripcion,
                t.notas
            FROM dbo.tratamiento t
            LEFT JOIN procedimiento pro ON t.procedimiento_id = pro.id 
            LEFT JOIN dbo.pieza_dental pz ON t.pieza_dental_id = pz.id
            WHERE (@id IS NULL OR t.id = @id)
                AND (@procedimiento_id IS NULL OR t.procedimiento_id = @procedimiento_id)
                AND (@estado IS NULL OR t.estado = @estado);
        END

        ELSE IF @opcion = 'U'
        BEGIN
            IF @id IS NULL 
            BEGIN
                SELECT 'Error: El ID del registro de tratamiento es obligatorio para actualizar.' AS Mensaje, 400 AS Codigo;
                ROLLBACK TRANSACTION; RETURN;
            END

            IF NOT EXISTS (SELECT 1 FROM dbo.tratamiento WHERE id = @id)
            BEGIN
                SELECT 'Error: El registro de tratamiento no existe.' AS Mensaje, 404 AS Codigo;
                ROLLBACK TRANSACTION; RETURN;
            END

            UPDATE dbo.tratamiento
            SET  
                procedimiento_id = ISNULL(@procedimiento_id, procedimiento_id),
                pieza_dental_id = ISNULL(@pieza_dental_id, pieza_dental_id),
                estado = ISNULL(@estado, estado),
                notas = ISNULL(@notas, notas)
            WHERE id = @id;

            SELECT 'Tratamiento actualizado correctamente.' AS Mensaje, 204 AS Codigo;
        END

        ELSE IF @opcion = 'D'
        BEGIN
            IF @id IS NULL 
            BEGIN
                SELECT 'Error: El ID del registro de tratamiento es obligatorio para anular.' AS Mensaje, 400 AS Codigo;
                ROLLBACK TRANSACTION; RETURN;
            END

            UPDATE dbo.tratamiento
            SET estado = @ESTADO_INACTIVO 
            WHERE id = @id AND estado = @ESTADO_ACTIVO; 

            IF @@ROWCOUNT = 0
            BEGIN

                IF EXISTS (SELECT 1 FROM dbo.tratamiento WHERE id = @id AND estado = @ESTADO_INACTIVO)
                BEGIN
                    SELECT 'Advertencia: El tratamiento ya estaba marcado como eliminado.' AS Mensaje, 400 AS Codigo;
                END
                ELSE
                BEGIN
                    SELECT 'Error: El registro de tratamiento con el ID especificado no existe.' AS Mensaje, 404 AS Codigo;
                    ROLLBACK TRANSACTION; RETURN;
                END
            END

            SELECT 'Tratamiento marcado como eliminado lógicamente (Estado: INACTIVO).' AS Mensaje, 204 AS Codigo;
        END

        COMMIT TRANSACTION;
    END TRY
    BEGIN CATCH
        IF @@TRANCOUNT > 0
            ROLLBACK TRANSACTION;

        SELECT 'Error interno: ' + ERROR_MESSAGE() AS Mensaje, 500 AS Codigo;
    END CATCH
END
