-- Migración Liquidación Fase 1 — Stored Procedures (snake_case). Ejecutar en Azure SQL.

-- ============================================================
-- Config por doctor
-- ============================================================
CREATE OR ALTER PROCEDURE dbo.sp_crud_odontologo_liquidacion
    @opcion CHAR(1),                 -- C, R, U, D
    @id INT = NULL,
    @odontologo_id INT = NULL,
    @modelo VARCHAR(20) = NULL,
    @porcentaje_doctor DECIMAL(5,2) = NULL,
    @referente_odontologo_id INT = NULL,
    @porcentaje_referente DECIMAL(5,2) = NULL,
    @usuario_id INT = NULL
AS
BEGIN
    SET NOCOUNT ON;

    IF @opcion = 'R'
    BEGIN
        -- Lista TODOS los odontólogos activos con su config (si existe)
        SELECT o.id AS OdontologoId,
               o.nombre + ' ' + ISNULL(o.apellido,'') AS OdontologoNombre,
               c.Id AS ConfigId,
               ISNULL(c.Modelo,'ESTANDAR') AS Modelo,
               c.PorcentajeDoctor,
               c.ReferenteOdontologoId,
               r.nombre + ' ' + ISNULL(r.apellido,'') AS ReferenteNombre,
               c.PorcentajeReferente
        FROM dbo.odontologo o
        LEFT JOIN dbo.OdontologoLiquidacion c ON c.OdontologoId = o.id AND c.Estado = 1
        LEFT JOIN dbo.odontologo r ON r.id = c.ReferenteOdontologoId
        WHERE o.estado = 1
          AND (@odontologo_id IS NULL OR o.id = @odontologo_id)
        ORDER BY o.nombre;
        RETURN;
    END

    IF @opcion = 'C' OR @opcion = 'U'
    BEGIN
        IF @odontologo_id IS NULL OR @modelo IS NULL
        BEGIN SELECT 'Error: odontologo_id y modelo son obligatorios.' AS Mensaje, 400 AS Codigo; RETURN; END

        -- upsert por odontologo (1 config activa por doctor)
        IF EXISTS (SELECT 1 FROM dbo.OdontologoLiquidacion WHERE OdontologoId = @odontologo_id AND Estado = 1)
        BEGIN
            UPDATE dbo.OdontologoLiquidacion
               SET Modelo = @modelo,
                   PorcentajeDoctor = @porcentaje_doctor,
                   ReferenteOdontologoId = @referente_odontologo_id,
                   PorcentajeReferente = @porcentaje_referente,
                   FechaModificacion = GETDATE(),
                   ModificadoPorUsuarioId = @usuario_id
             WHERE OdontologoId = @odontologo_id AND Estado = 1;
            SELECT 'Configuración actualizada.' AS Mensaje, 200 AS Codigo;
        END
        ELSE
        BEGIN
            INSERT INTO dbo.OdontologoLiquidacion
                (OdontologoId, Modelo, PorcentajeDoctor, ReferenteOdontologoId, PorcentajeReferente, ModificadoPorUsuarioId)
            VALUES (@odontologo_id, @modelo, @porcentaje_doctor, @referente_odontologo_id, @porcentaje_referente, @usuario_id);
            SELECT 'Configuración creada.' AS Mensaje, 201 AS Codigo, SCOPE_IDENTITY() AS Id;
        END
        RETURN;
    END

    IF @opcion = 'D'
    BEGIN
        UPDATE dbo.OdontologoLiquidacion SET Estado = 0, FechaModificacion = GETDATE()
         WHERE OdontologoId = @odontologo_id AND Estado = 1;
        SELECT 'Configuración eliminada.' AS Mensaje, 204 AS Codigo;
        RETURN;
    END
END
