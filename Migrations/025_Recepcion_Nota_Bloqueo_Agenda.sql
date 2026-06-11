BEGIN TRANSACTION;

-- Nota libre de recepción por cita (ej. "llegó con dolor", "trae rx de otro centro")
ALTER TABLE dbo.cita
    ADD nota_recepcion NVARCHAR(500) NULL;

COMMIT;
-- ROLLBACK;
GO

CREATE OR ALTER PROCEDURE dbo.sp_crud_agenda_bloqueo
    @accion            NVARCHAR(20),
    @id                INT           = NULL,
    @odontologo_id     INT           = NULL,
    @sede_id           INT           = NULL,
    @consultorio_id    INT           = NULL,
    @fecha_inicio      DATETIME      = NULL,
    @fecha_fin         DATETIME      = NULL,
    @motivo            NVARCHAR(255) = NULL,
    @creado_por_id     INT           = NULL,
    @fecha_desde       DATETIME      = NULL,
    @fecha_hasta       DATETIME      = NULL
AS
BEGIN
    SET NOCOUNT ON;

    IF @accion = 'LISTAR'
    BEGIN
        SELECT
            b.id,
            b.odontologo_id,
            ISNULL(o.nombre + ' ' + o.apellido, 'Sin asignar') AS odontologo_nombre,
            b.sede_id,
            ISNULL(s.nombre, '')  AS sede_nombre,
            b.consultorio_id,
            ISNULL(c.nombre, '')  AS consultorio_nombre,
            b.fecha_inicio,
            b.fecha_fin,
            ISNULL(b.motivo, '')  AS motivo,
            b.creado_por_usuario_id,
            b.estado_activo
        FROM dbo.agenda_bloqueo b
        LEFT JOIN dbo.odontologo  o ON o.id = b.odontologo_id
        LEFT JOIN dbo.sede        s ON s.id = b.sede_id
        LEFT JOIN dbo.consultorio c ON c.id = b.consultorio_id
        WHERE b.estado_activo = 1
          AND (@odontologo_id IS NULL OR b.odontologo_id = @odontologo_id)
          AND (@fecha_desde   IS NULL OR b.fecha_fin    >= @fecha_desde)
          AND (@fecha_hasta   IS NULL OR b.fecha_inicio <= @fecha_hasta)
        ORDER BY b.fecha_inicio;
    END

    ELSE IF @accion = 'CREAR'
    BEGIN
        INSERT INTO dbo.agenda_bloqueo
            (odontologo_id, sede_id, consultorio_id, fecha_inicio, fecha_fin,
             motivo, creado_por_usuario_id, estado_activo, fecha_modificacion)
        VALUES
            (@odontologo_id, @sede_id, @consultorio_id, @fecha_inicio, @fecha_fin,
             @motivo, @creado_por_id, 1, GETDATE());

        SELECT SCOPE_IDENTITY() AS id;
    END

    ELSE IF @accion = 'ELIMINAR'
    BEGIN
        UPDATE dbo.agenda_bloqueo
           SET estado_activo      = 0,
               fecha_modificacion = GETDATE()
         WHERE id = @id;
    END
END
GO
