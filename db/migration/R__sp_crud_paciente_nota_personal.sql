-- ============================================================
-- Notas personales del paciente (P20, S-025)
--  R: notas activas del paciente, de la más nueva a la más vieja.
--  C: crea una nota; el autor viene del token (lo pasa el controller).
--  D: borrado lógico; solo el autor o un administrador (@es_admin).
-- Quién puede usarlas (rol) lo decide el controller.
-- ============================================================
CREATE OR ALTER PROCEDURE dbo.sp_crud_paciente_nota_personal
    @opcion      CHAR(1),            -- C, R, D
    @id          INT            = NULL,
    @paciente_id INT            = NULL,
    @texto       NVARCHAR(1000) = NULL,
    @usuario_id  INT            = NULL,
    @es_admin    BIT            = 0
AS
BEGIN
    SET NOCOUNT ON;

    IF @opcion = 'R'
    BEGIN
        SELECT n.Id, n.PacienteId, n.Texto, n.CreadaPorUsuarioId,
               u.nombre_usuario AS CreadaPor, n.FechaCreacion
        FROM dbo.PacienteNotaPersonal n
        INNER JOIN dbo.usuario u ON u.id = n.CreadaPorUsuarioId
        WHERE n.PacienteId = @paciente_id AND n.Estado = 1
        ORDER BY n.FechaCreacion DESC, n.Id DESC;
        RETURN;
    END

    IF @opcion = 'C'
    BEGIN
        IF NOT EXISTS (SELECT 1 FROM dbo.paciente WHERE id = @paciente_id AND estado = 1)
        BEGIN SELECT 'Paciente no encontrado.' AS Mensaje, 404 AS Codigo; RETURN; END
        SET @texto = LTRIM(RTRIM(@texto));
        IF @texto IS NULL OR @texto = N''
        BEGIN SELECT 'Escriba la nota.' AS Mensaje, 400 AS Codigo; RETURN; END

        BEGIN TRY
            BEGIN TRANSACTION;
            INSERT INTO dbo.PacienteNotaPersonal (PacienteId, Texto, CreadaPorUsuarioId)
            VALUES (@paciente_id, @texto, @usuario_id);
            DECLARE @nuevo INT = SCOPE_IDENTITY();
            COMMIT TRANSACTION;
            SELECT 'Nota guardada.' AS Mensaje, 201 AS Codigo, @nuevo AS Id;
        END TRY
        BEGIN CATCH
            IF @@TRANCOUNT > 0 ROLLBACK TRANSACTION;
            SELECT 'Error al guardar la nota: ' + ERROR_MESSAGE() AS Mensaje, 500 AS Codigo;
        END CATCH
        RETURN;
    END

    IF @opcion = 'D'
    BEGIN
        DECLARE @autor INT;
        SELECT @autor = CreadaPorUsuarioId
        FROM dbo.PacienteNotaPersonal
        WHERE Id = @id AND PacienteId = @paciente_id AND Estado = 1;

        IF @autor IS NULL
        BEGIN SELECT 'Nota no encontrada.' AS Mensaje, 404 AS Codigo; RETURN; END
        IF @autor <> @usuario_id AND ISNULL(@es_admin, 0) = 0
        BEGIN SELECT 'Solo quien escribió la nota o un administrador puede borrarla.' AS Mensaje, 403 AS Codigo; RETURN; END

        BEGIN TRY
            BEGIN TRANSACTION;
            UPDATE dbo.PacienteNotaPersonal
               SET Estado = 0, BorradaPorUsuarioId = @usuario_id, FechaBorrado = GETDATE()
             WHERE Id = @id AND Estado = 1;
            COMMIT TRANSACTION;
            SELECT 'Nota borrada.' AS Mensaje, 200 AS Codigo, @id AS Id;
        END TRY
        BEGIN CATCH
            IF @@TRANCOUNT > 0 ROLLBACK TRANSACTION;
            SELECT 'Error al borrar la nota: ' + ERROR_MESSAGE() AS Mensaje, 500 AS Codigo;
        END CATCH
        RETURN;
    END

    SELECT 'Opción inválida.' AS Mensaje, 400 AS Codigo;
END
