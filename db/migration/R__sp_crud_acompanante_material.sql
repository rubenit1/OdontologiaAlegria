CREATE OR ALTER PROCEDURE sp_crud_acompanante_material
    @opcion CHAR(1),
    @acompanante_id INT = NULL, 
    @material_espera_id INT = NULL, 
    @nota VARCHAR(MAX) = NULL,
    @estado BIT = NULL 
AS
BEGIN
    SET NOCOUNT ON;

    BEGIN TRANSACTION
    BEGIN TRY
        
        IF @opcion = 'C'
        BEGIN
            IF @acompanante_id IS NULL OR @material_espera_id IS NULL
            BEGIN
                SELECT 'Error: Los ID de acompañante y material de espera son obligatorios para crear la relación.' AS Mensaje, 400 AS Codigo;
                ROLLBACK TRANSACTION; RETURN;
            END
            
            INSERT INTO dbo.acompanante_material (acompanante_id, material_espera_id, nota, estado)
            VALUES (@acompanante_id, @material_espera_id, @nota, ISNULL(@estado, 1));

            SELECT 'Relación Acompañante-Material registrada correctamente.' AS Mensaje, 200 AS Codigo;
        END

        ELSE IF @opcion = 'R'
        BEGIN

            IF @estado IS NULL AND @acompanante_id IS NULL AND @material_espera_id IS NULL
            BEGIN
                SET @estado = 1; 
            END

            SELECT
                am.acompanante_id, a.nombre AS nombre_acompanante, 
                am.material_espera_id, me.nombre AS nombre_material, 
                am.nota,
                am.estado,
                CASE am.estado WHEN 1 THEN 'Activo' ELSE 'Inactivo/Borrado' END AS estado_descripcion
            FROM dbo.acompanante_material am
            LEFT JOIN dbo.acompanante a ON am.acompanante_id = a.id
            LEFT JOIN dbo.material_espera me ON am.material_espera_id = me.id
            WHERE (@acompanante_id IS NULL OR am.acompanante_id = @acompanante_id)
                AND (@material_espera_id IS NULL OR am.material_espera_id = @material_espera_id)
                AND (@estado IS NULL OR am.estado = @estado);
        END

        ELSE IF @opcion = 'U'
        BEGIN

            IF @acompanante_id IS NULL OR @material_espera_id IS NULL
            BEGIN
                SELECT 'Error: Los ID de acompañante y material son obligatorios para actualizar la relación.' AS Mensaje, 400 AS Codigo;
                ROLLBACK TRANSACTION; RETURN;
            END

            IF NOT EXISTS (SELECT 1 FROM dbo.acompanante_material WHERE acompanante_id = @acompanante_id AND material_espera_id = @material_espera_id)
            BEGIN
                SELECT 'Error: La relación Acompañante-Material no existe.' AS Mensaje, 404 AS Codigo;
                ROLLBACK TRANSACTION; RETURN;
            END

            UPDATE dbo.acompanante_material
            SET  
                nota = ISNULL(@nota, nota),
                estado = ISNULL(@estado, estado)
            WHERE acompanante_id = @acompanante_id AND material_espera_id = @material_espera_id;

            SELECT 'Relación Acompañante-Material actualizada correctamente.' AS Mensaje, 204 AS Codigo;
        END

        ELSE IF @opcion = 'D'
        BEGIN
            IF @acompanante_id IS NULL OR @material_espera_id IS NULL
            BEGIN
                SELECT 'Error: Los ID de acompañante y material son obligatorios para anular la relación.' AS Mensaje, 400 AS Codigo;
                ROLLBACK TRANSACTION; RETURN;
            END

            UPDATE dbo.acompanante_material
            SET estado = 0 
            WHERE acompanante_id = @acompanante_id AND material_espera_id = @material_espera_id AND estado = 1;

            IF @@ROWCOUNT = 0
            BEGIN
                IF EXISTS (SELECT 1 FROM dbo.acompanante_material WHERE acompanante_id = @acompanante_id AND material_espera_id = @material_espera_id AND estado = 0)
                BEGIN
                    SELECT 'Advertencia: La relación ya estaba inactiva.' AS Mensaje, 404 AS Codigo;
                END
                ELSE
                BEGIN
                    SELECT 'Error: La relación Acompañante-Material no existe.' AS Mensaje, 404 AS Codigo;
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
