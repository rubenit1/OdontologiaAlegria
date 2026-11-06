CREATE OR ALTER PROCEDURE sp_crud_odontologo_sede
    @opcion CHAR(1),
    @odontologo_id INT = NULL,
    @sede_id INT = NULL, 
    @estado BIT = NULL 
AS
BEGIN
    SET NOCOUNT ON;

    BEGIN TRANSACTION
    BEGIN TRY
        
        IF @opcion = 'C'
        BEGIN
            IF @odontologo_id IS NULL OR @sede_id IS NULL
            BEGIN
                SELECT 'Error: Los ID de odontólogo y sede son obligatorios para crear la relación.' AS Mensaje, 400 AS Codigo;
                ROLLBACK TRANSACTION; RETURN;
            END

            INSERT INTO dbo.odontologo_sede (odontologo_id, sede_id, estado)
            VALUES (@odontologo_id, @sede_id, ISNULL(@estado, 1));

            SELECT 'Odontólogo asignado a sede correctamente.' AS Mensaje, 200 AS Codigo;
        END


        ELSE IF @opcion = 'R'
        BEGIN

            IF @estado IS NULL AND @odontologo_id IS NULL AND @sede_id IS NULL
            BEGIN
                SET @estado = 1; 
            END

            SELECT
                os.odontologo_id, o.nombre AS nombre_odontologo,
                os.sede_id, s.nombre AS nombre_sede, 
                ISNULL(os.estado, 1) AS estado_registro, 
                CASE ISNULL(os.estado, 1) WHEN 1 THEN 'Activo/Vigente' ELSE 'Inactivo/Finalizado' END AS estado_descripcion
            FROM dbo.odontologo_sede os
            LEFT JOIN dbo.odontologo o ON os.odontologo_id = o.id
            LEFT JOIN dbo.sede s ON os.sede_id = s.id
            WHERE (@odontologo_id IS NULL OR os.odontologo_id = @odontologo_id)
                AND (@sede_id IS NULL OR os.sede_id = @sede_id)
                AND (@estado IS NULL OR os.estado = @estado);
        END

        ELSE IF @opcion = 'U'
        BEGIN
            IF @odontologo_id IS NULL OR @sede_id IS NULL OR @estado IS NULL
            BEGIN
                SELECT 'Error: Se requieren los ID de odontólogo, sede y el nuevo ESTADO para actualizar.' AS Mensaje, 400 AS Codigo;
                ROLLBACK TRANSACTION; RETURN;
            END

            IF NOT EXISTS (SELECT 1 FROM dbo.odontologo_sede WHERE odontologo_id = @odontologo_id AND sede_id = @sede_id)
            BEGIN
                SELECT 'Error: La relación Odontólogo-Sede no existe.' AS Mensaje, 404 AS Codigo;
                ROLLBACK TRANSACTION; RETURN;
            END

            UPDATE dbo.odontologo_sede
            SET  
                estado = @estado
            WHERE odontologo_id = @odontologo_id AND sede_id = @sede_id;

            SELECT 'Estado de asignación Odontólogo-Sede actualizado correctamente.' AS Mensaje, 204 AS Codigo;
        END

        ELSE IF @opcion = 'D'
        BEGIN
            IF @odontologo_id IS NULL OR @sede_id IS NULL
            BEGIN
                SELECT 'Error: Los ID de odontólogo y sede son obligatorios para anular la relación.' AS Mensaje, 400 AS Codigo;
                ROLLBACK TRANSACTION; RETURN;
            END

            UPDATE dbo.odontologo_sede
            SET estado = 0 
            WHERE odontologo_id = @odontologo_id AND sede_id = @sede_id AND ISNULL(estado, 1) = 1;

            IF @@ROWCOUNT = 0
            BEGIN
                IF EXISTS (SELECT 1 FROM dbo.odontologo_sede WHERE odontologo_id = @odontologo_id AND sede_id = @sede_id AND estado = 0)
                BEGIN
                    SELECT 'Advertencia: La asignación ya estaba inactiva.' AS Mensaje, 204 AS Codigo;
                END
                ELSE
                BEGIN
                    SELECT 'Error: La relación Odontólogo-Sede no existe.' AS Mensaje, 404 AS Codigo;
                    ROLLBACK TRANSACTION; RETURN;
                END
            END

            SELECT 'Relación marcada como eliminada lógicamente (Estado: 0).' AS Mensaje, 204 AS Codigo;
        END

        COMMIT TRANSACTION;
    END TRY
    BEGIN CATCH
        IF @@TRANCOUNT > 0
            ROLLBACK TRANSACTION;

        SELECT 'Error interno: ' + ERROR_MESSAGE() AS Mensaje, 500 AS Codigo;
    END CATCH
END
