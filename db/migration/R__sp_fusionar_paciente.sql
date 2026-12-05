-- ============================================================
-- 030 — SP de fusión de expedientes de paciente
--  sp_fusionar_paciente(@conservar, @absorber): reapunta TODAS
--  las FK del paciente @absorber hacia @conservar, copia datos
--  faltantes al conservado, y borra el absorbido. Todo en una
--  transacción. Maneja tablas 1-a-muchos, 1-a-1 y compuestas.
-- ============================================================

CREATE OR ALTER PROCEDURE [dbo].[sp_fusionar_paciente]
    @conservar INT,
    @absorber  INT
AS
BEGIN
    SET NOCOUNT ON;

    IF @conservar IS NULL OR @absorber IS NULL OR @conservar = @absorber
    BEGIN SELECT 'Error: IDs inválidos (deben ser distintos).' AS Mensaje, 400 AS Codigo; RETURN; END
    IF NOT EXISTS (SELECT 1 FROM dbo.paciente WHERE id = @conservar)
    BEGIN SELECT 'Error: El paciente a conservar no existe.' AS Mensaje, 404 AS Codigo; RETURN; END
    IF NOT EXISTS (SELECT 1 FROM dbo.paciente WHERE id = @absorber)
    BEGIN SELECT 'Error: El paciente a absorber no existe.' AS Mensaje, 404 AS Codigo; RETURN; END

    BEGIN TRY
        BEGIN TRANSACTION;

        -- ── 1-a-muchos: reapuntar todo al conservado ──
        UPDATE dbo.cita                  SET paciente_id = @conservar WHERE paciente_id = @absorber;
        UPDATE dbo.exploracion_clinica   SET paciente_id = @conservar WHERE paciente_id = @absorber;
        UPDATE dbo.pago                  SET paciente_id = @conservar WHERE paciente_id = @absorber;
        UPDATE dbo.receta                SET paciente_id = @conservar WHERE paciente_id = @absorber;
        UPDATE dbo.nota_evolucion        SET paciente_id = @conservar WHERE paciente_id = @absorber;
        UPDATE dbo.consentimiento        SET paciente_id = @conservar WHERE paciente_id = @absorber;
        UPDATE dbo.historia_odontologica SET paciente_id = @conservar WHERE paciente_id = @absorber;
        UPDATE dbo.historial_clinico     SET paciente_id = @conservar WHERE paciente_id = @absorber;
        UPDATE dbo.paciente_seguro       SET paciente_id = @conservar WHERE paciente_id = @absorber;
        UPDATE dbo.acompanante           SET paciente_id = @conservar WHERE paciente_id = @absorber;
        UPDATE dbo.contacto_emergencia   SET paciente_id = @conservar WHERE paciente_id = @absorber;
        UPDATE dbo.paciente_facturacion  SET paciente_id = @conservar WHERE paciente_id = @absorber;
        UPDATE dbo.PacienteNotaPersonal  SET PacienteId  = @conservar WHERE PacienteId  = @absorber;   -- P20

        -- ── 1-a-1 puras (unique paciente_id): si el conservado ya tiene, descartar la del absorbido ──
        DELETE FROM dbo.antecedente_medico WHERE paciente_id = @absorber
            AND EXISTS (SELECT 1 FROM dbo.antecedente_medico WHERE paciente_id = @conservar);
        UPDATE dbo.antecedente_medico SET paciente_id = @conservar WHERE paciente_id = @absorber;

        DELETE FROM dbo.expediente_paciente WHERE paciente_id = @absorber
            AND EXISTS (SELECT 1 FROM dbo.expediente_paciente WHERE paciente_id = @conservar);
        UPDATE dbo.expediente_paciente SET paciente_id = @conservar WHERE paciente_id = @absorber;

        -- ── compuestas (unique paciente_id + 2da col): descartar conflictivas, reapuntar el resto ──
        DELETE FROM dbo.paciente_preferencia WHERE paciente_id = @absorber
            AND preferencia_id IN (SELECT preferencia_id FROM dbo.paciente_preferencia WHERE paciente_id = @conservar);
        UPDATE dbo.paciente_preferencia SET paciente_id = @conservar WHERE paciente_id = @absorber;

        DELETE FROM dbo.paciente_padecimiento WHERE paciente_id = @absorber
            AND padecimiento_id IN (SELECT padecimiento_id FROM dbo.paciente_padecimiento WHERE paciente_id = @conservar);
        UPDATE dbo.paciente_padecimiento SET paciente_id = @conservar WHERE paciente_id = @absorber;

        DELETE FROM dbo.paciente_alergia_medicamento WHERE paciente_id = @absorber
            AND medicamento_id IN (SELECT medicamento_id FROM dbo.paciente_alergia_medicamento WHERE paciente_id = @conservar);
        UPDATE dbo.paciente_alergia_medicamento SET paciente_id = @conservar WHERE paciente_id = @absorber;

        DELETE FROM dbo.paciente_medicamento_actual WHERE paciente_id = @absorber
            AND medicamento_id IN (SELECT medicamento_id FROM dbo.paciente_medicamento_actual WHERE paciente_id = @conservar);
        UPDATE dbo.paciente_medicamento_actual SET paciente_id = @conservar WHERE paciente_id = @absorber;

        -- ── self-refs (otros pacientes que apuntaban al absorbido) ──
        UPDATE dbo.paciente SET referido_por_paciente_id = @conservar WHERE referido_por_paciente_id = @absorber;
        UPDATE dbo.paciente SET responsable_paciente_id  = @conservar WHERE responsable_paciente_id  = @absorber;

        -- ── copiar al conservado los datos que tenga vacíos y el absorbido sí tenga ──
        UPDATE c SET
            dpi              = COALESCE(NULLIF(LTRIM(RTRIM(c.dpi)),''), a.dpi),
            fecha_nacimiento = COALESCE(c.fecha_nacimiento, a.fecha_nacimiento),
            email            = COALESCE(NULLIF(LTRIM(RTRIM(c.email)),''), a.email),
            direccion        = COALESCE(NULLIF(LTRIM(RTRIM(c.direccion)),''), a.direccion),
            nit              = COALESCE(NULLIF(LTRIM(RTRIM(c.nit)),''), a.nit),
            telefono         = COALESCE(c.telefono, a.telefono)
        FROM dbo.paciente c, dbo.paciente a
        WHERE c.id = @conservar AND a.id = @absorber;

        -- ── eliminar el expediente absorbido ──
        DELETE FROM dbo.paciente WHERE id = @absorber;

        COMMIT;
        SELECT 'Expedientes fusionados correctamente.' AS Mensaje, 200 AS Codigo;
    END TRY
    BEGIN CATCH
        IF @@TRANCOUNT > 0 ROLLBACK;
        SELECT 'Error al fusionar: ' + ERROR_MESSAGE() AS Mensaje, 500 AS Codigo;
    END CATCH
END
