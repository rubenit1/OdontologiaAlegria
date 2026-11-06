-- Catálogo de ajustes de comisión (V4). Soft delete con Estado = 0.
CREATE OR ALTER PROCEDURE dbo.sp_crud_ajuste_comision
    @opcion CHAR(1),                 -- C, R, U, D
    @id INT = NULL,
    @nombre VARCHAR(100) = NULL,
    @aplicacion VARCHAR(20) = NULL,  -- BASE | DOCTOR
    @descripcion VARCHAR(255) = NULL,
    @solo_activos BIT = 1
AS
BEGIN
    SET NOCOUNT ON;

    IF @opcion = 'R'
    BEGIN
        SELECT Id, Nombre, Aplicacion, Descripcion, Estado
        FROM dbo.AjusteComision
        WHERE (@solo_activos = 0 OR Estado = 1)
          AND (@id IS NULL OR Id = @id)
        ORDER BY Nombre;
        RETURN;
    END

    IF @opcion IN ('C','U')
    BEGIN
        SET @nombre = LTRIM(RTRIM(@nombre));   -- el índice único compara el nombre ya recortado
        IF NULLIF(LTRIM(RTRIM(@nombre)), '') IS NULL OR @aplicacion NOT IN ('BASE','DOCTOR')
        BEGIN SELECT 'nombre y aplicacion (BASE o DOCTOR) son obligatorios.' AS Mensaje, 400 AS Codigo; RETURN; END

        IF EXISTS (SELECT 1 FROM dbo.AjusteComision
                   WHERE Nombre = @nombre AND Estado = 1 AND (@id IS NULL OR Id <> @id))
        BEGIN SELECT 'Ya existe un ajuste con ese nombre.' AS Mensaje, 409 AS Codigo; RETURN; END

        IF @opcion = 'C'
        BEGIN
            INSERT INTO dbo.AjusteComision (Nombre, Aplicacion, Descripcion)
            VALUES (LTRIM(RTRIM(@nombre)), @aplicacion, @descripcion);
            SELECT 'Ajuste creado.' AS Mensaje, 201 AS Codigo, CAST(SCOPE_IDENTITY() AS INT) AS Id;
            RETURN;
        END

        IF NOT EXISTS (SELECT 1 FROM dbo.AjusteComision WHERE Id = @id AND Estado = 1)
        BEGIN SELECT 'El ajuste no existe.' AS Mensaje, 404 AS Codigo; RETURN; END

        UPDATE dbo.AjusteComision
           SET Nombre = LTRIM(RTRIM(@nombre)), Aplicacion = @aplicacion, Descripcion = @descripcion
         WHERE Id = @id;
        SELECT 'Ajuste actualizado.' AS Mensaje, 200 AS Codigo;
        RETURN;
    END

    IF @opcion = 'D'
    BEGIN
        IF NOT EXISTS (SELECT 1 FROM dbo.AjusteComision WHERE Id = @id AND Estado = 1)
        BEGIN SELECT 'El ajuste no existe.' AS Mensaje, 404 AS Codigo; RETURN; END

        UPDATE dbo.AjusteComision SET Estado = 0 WHERE Id = @id;
        SELECT 'Ajuste desactivado.' AS Mensaje, 200 AS Codigo;
        RETURN;
    END

    SELECT 'Opción no válida.' AS Mensaje, 400 AS Codigo;
END
