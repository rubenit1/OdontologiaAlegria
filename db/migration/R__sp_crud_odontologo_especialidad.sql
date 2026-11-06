CREATE OR ALTER PROCEDURE [dbo].[sp_crud_odontologo_especialidad]
    @opcion CHAR(1),
    @odontologo_id INT = NULL, 
    @especialidad_id INT = NULL, 
    @estado BIT = NULL 
AS
BEGIN
    SET NOCOUNT ON;

    BEGIN TRANSACTION
    BEGIN TRY
        
        IF @opcion = 'C'
        BEGIN
            IF @odontologo_id IS NULL OR @especialidad_id IS NULL
            BEGIN
                SELECT 'Error: Los ID de odontólogo y especialidad son obligatorios para crear la relación.' AS Mensaje, 400 AS Codigo;
                ROLLBACK TRANSACTION; RETURN;
            END
            
            INSERT INTO dbo.odontologo_especialidad (odontologo_id, especialidad_id, estado)
            VALUES (@odontologo_id, @especialidad_id, ISNULL(@estado, 1));

            SELECT 'Especialidad asignada correctamente.' AS Mensaje, 200 AS Codigo;
        END

        ELSE IF @opcion = 'R'
        BEGIN

            IF @estado IS NULL AND @odontologo_id IS NULL AND @especialidad_id IS NULL
            BEGIN
                SET @estado = 1; 
            END

            SELECT
                oe.odontologo_id, o.nombre AS nombre_odontologo, 
                oe.especialidad_id, e.nombre AS nombre_especialidad, 
                ISNULL(oe.estado, 1) AS estado_registro, 
                CASE ISNULL(oe.estado, 1) WHEN 1 THEN 'Activo/Vigente' ELSE 'Inactivo/Revocado' END AS estado_descripcion
            FROM dbo.odontologo_especialidad oe
            LEFT JOIN dbo.odontologo o ON oe.odontologo_id = o.id
            LEFT JOIN dbo.especialidad_catalogo e ON oe.especialidad_id = e.id
            WHERE (@odontologo_id IS NULL OR oe.odontologo_id = @odontologo_id)
                AND (@especialidad_id IS NULL OR oe.especialidad_id = @especialidad_id)
                AND (@estado IS NULL OR oe.estado = @estado);
        END

        ELSE IF @opcion = 'U'
        BEGIN
            IF @odontologo_id IS NULL OR @especialidad_id IS NULL OR @estado IS NULL
            BEGIN
                SELECT 'Error: Se requieren los ID de odontólogo, especialidad y el nuevo ESTADO para actualizar.' AS Mensaje, 400 AS Codigo;
                ROLLBACK TRANSACTION; RETURN;
            END

            IF NOT EXISTS (SELECT 1 FROM dbo.odontologo_especialidad WHERE odontologo_id = @odontologo_id AND especialidad_id = @especialidad_id)
            BEGIN
                SELECT 'Error: La relación Odontólogo-Especialidad no existe.' AS Mensaje, 404 AS Codigo;
                ROLLBACK TRANSACTION; RETURN;
            END

            UPDATE dbo.odontologo_especialidad
            SET  
                estado = @estado
            WHERE odontologo_id = @odontologo_id AND especialidad_id = @especialidad_id;

            SELECT 'Estado de la Especialidad actualizado correctamente.' AS Mensaje, 204 AS codigo;
        END

        ELSE IF @opcion = 'D'
        BEGIN
            IF @odontologo_id IS NULL OR @especialidad_id IS NULL
            BEGIN
                SELECT 'Error: Los ID de odontólogo y especialidad son obligatorios para anular la relación.' AS Mensaje, 400 AS Codigo;
                ROLLBACK TRANSACTION; RETURN;
            END

            UPDATE dbo.odontologo_especialidad
            SET estado = 0
            WHERE odontologo_id = @odontologo_id AND especialidad_id = @especialidad_id AND ISNULL(estado, 1) = 1;

            IF @@ROWCOUNT = 0
            BEGIN
                IF EXISTS (SELECT 1 FROM dbo.odontologo_especialidad WHERE odontologo_id = @odontologo_id AND especialidad_id = @especialidad_id AND estado = 0)
                BEGIN
                    SELECT 'Advertencia: La especialidad ya estaba inactiva.' AS Mensaje, 204 AS Codigo;
                END
                ELSE
                BEGIN
                    SELECT 'Error: La relación Odontólogo-Especialidad no existe.' AS Mensaje, 404 AS Codigo;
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
