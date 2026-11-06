CREATE OR ALTER PROCEDURE [dbo].[sp_crud_material_espera]
    @opcion CHAR(1),
    @id INT = NULL,
    @nombre VARCHAR(255) = NULL,
    @stock INT = NULL,
    @apto_para VARCHAR(255) = NULL,
    @estado BIT = NULL
AS
BEGIN
    SET NOCOUNT ON;

    BEGIN TRY
        IF @opcion = 'C'
        BEGIN
            -- Validar si el nombre del material ya existe
            IF EXISTS (SELECT 1 FROM material_espera WHERE nombre = @nombre)
            BEGIN
                SELECT 'Error: Ya existe un material de espera con ese nombre.' AS Mensaje, 500 AS Codigo;
                RETURN;
            END

            INSERT INTO material_espera (nombre, stock, apto_para, estado)
            VALUES (@nombre, @stock, @apto_para, ISNULL(@estado, 1));

            SELECT 'Material de espera creado correctamente.' AS Mensaje, 200 AS Codigo;
        END

        ELSE IF @opcion = 'R'
        BEGIN
            SELECT * FROM material_espera WHERE estado = 1;
        END

        ELSE IF @opcion = 'I'
        BEGIN
            SELECT * FROM material_espera WHERE id = @id;
        END

        ELSE IF @opcion = 'U'
        BEGIN
            IF NOT EXISTS (SELECT 1 FROM material_espera WHERE id = @id)
            BEGIN
                 SELECT 'Error: No existe un material de espera con ese ID.' AS Mensaje, 404 AS Codigo;
                 RETURN;
            END

            UPDATE material_espera
            SET  
                nombre = ISNULL(@nombre, nombre),
                stock = ISNULL(@stock, stock),
                apto_para = ISNULL(@apto_para, apto_para),
                estado = ISNULL(@estado, estado)
            WHERE id = @id;

            SELECT 'Material de espera actualizado correctamente.' AS Mensaje, 200 AS Codigo;
        END

        ELSE IF @opcion = 'D'
        BEGIN
            IF NOT EXISTS (SELECT 1 FROM material_espera WHERE id = @id)
            BEGIN
                 SELECT 'Error: No existe un material de espera con ese ID.' AS Mensaje, 404 AS Codigo;
                 RETURN;
            END
            
            IF EXISTS (SELECT 1 FROM material_espera WHERE id = @id AND estado = 0)
            BEGIN
                 SELECT 'Error: El material de espera ya se encuentra inactivo.' AS Mensaje, 409 AS Codigo;
                 RETURN;
            END

            UPDATE material_espera SET estado = 0 WHERE id = @id;
            SELECT 'Material de espera desactivado correctamente.' AS Mensaje, 200 AS Codigo;
        END

    END TRY
    BEGIN CATCH
        SELECT 'Error interno: ' + ERROR_MESSAGE() AS Mensaje, 500 AS Codigo;
    END CATCH
END
