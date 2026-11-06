-- R devuelve el odontólogo tratante de cada línea (base del reporte de honorarios).
-- C y U congelan en la línea la regla de comisión vigente (V4): la del tratamiento al
-- crear, y la del doctor al crear o al cambiar de doctor. Así lo cotizado no cambia
-- aunque después cambie el catálogo o el % del doctor.
CREATE OR ALTER PROCEDURE [dbo].[sp_crud_plan_detalle]
    @opcion CHAR(1),
    @id INT = NULL,
    @plan_tratamiento_id INT = NULL,
    @tratamiento_catalogo_id INT = NULL,
    @nivel_precio_seleccionado INT = NULL,
    @cantidad INT = NULL,
    @descuento_porcentaje DECIMAL(5,2) = NULL,
    @descuento_monto DECIMAL(18,2) = NULL,
    @motivo_descuento VARCHAR(255) = NULL,
    @usuario_autorizo_id INT = NULL,
    @estatus_detalle_id INT = NULL,
    @medico_asignado_id INT = NULL
AS
BEGIN
    SET NOCOUNT ON;
    DECLARE @precio_base DECIMAL(18,2);
    DECLARE @subtotal_calc DECIMAL(18,2);
    DECLARE @plan_padre_id INT;

    BEGIN TRY

        -- C: CREAR (AGREGAR ITEM AL PLAN)
        IF @opcion = 'C'
        BEGIN
            -- 1. Obtener precio del catalogo (Simplificado a un solo precio)
            SELECT @precio_base = precio
            FROM dbo.tratamiento_catalogo WHERE id = @tratamiento_catalogo_id;

            -- 2. Calcular Subtotal: (Precio - DescuentoMonto) * (1 - %Descuento) * Cantidad
            SET @subtotal_calc = (ISNULL(@precio_base, 0) - ISNULL(@descuento_monto,0)) * (1 - (ISNULL(@descuento_porcentaje,0)/100.0)) * ISNULL(@cantidad,1);

            -- 3. Insertar
            INSERT INTO dbo.plan_detalle (
                plan_tratamiento_id, tratamiento_catalogo_id, nivel_precio_seleccionado,
                precio_unitario_base, descuento_porcentaje, descuento_monto,
                motivo_descuento, usuario_autorizo_id, cantidad, subtotal_final,
                estatus_detalle_id, medico_asignado_id, activo
            )
            VALUES (
                @plan_tratamiento_id, @tratamiento_catalogo_id, 1,
                @precio_base, ISNULL(@descuento_porcentaje,0), ISNULL(@descuento_monto,0),
                @motivo_descuento, @usuario_autorizo_id, ISNULL(@cantidad,1), @subtotal_calc,
                ISNULL(@estatus_detalle_id, 1), @medico_asignado_id, 1
            );

            DECLARE @nuevo_id INT = SCOPE_IDENTITY();

            -- Congelar la regla de comisión del tratamiento, solo si ya está configurada
            -- (base para doctor o monto fijo). Si no, la línea queda en NULL y el reporte
            -- usa la regla vigente del catálogo como un todo (nunca mezclada).
            UPDATE d
               SET TipoComision  = t.TipoComision,
                   BaseHonorario = t.BaseHonorario,
                   MontoDoctor   = t.MontoDoctor,
                   MontoClinica  = t.MontoClinica
              FROM dbo.plan_detalle d
              INNER JOIN dbo.tratamiento_catalogo t ON t.id = d.tratamiento_catalogo_id
             WHERE d.id = @nuevo_id
               AND (t.BaseHonorario IS NOT NULL OR t.TipoComision = 'MONTO_FIJO');

            -- Congelar la regla de comisión del doctor de la línea
            UPDATE d
               SET ModeloComision        = c.Modelo,   -- NULL si el doctor no tiene config: el reporte usa la vigente
                   PorcentajeDoctor      = c.PorcentajeDoctor,
                   ReferenteOdontologoId = c.ReferenteOdontologoId,
                   PorcentajeReferente   = c.PorcentajeReferente
              FROM dbo.plan_detalle d
              LEFT JOIN dbo.odontologo o ON o.usuario_id = d.medico_asignado_id AND o.estado = 1
              LEFT JOIN dbo.OdontologoLiquidacion c ON c.OdontologoId = o.id AND c.Estado = 1
             WHERE d.id = @nuevo_id;   -- sin config deja todo en NULL (no un modelo a medias)

            -- 4. RECALCULAR CABECERA
            EXEC sp_recalcular_plan @plan_tratamiento_id;

            SELECT 'Item agregado correctamente.' AS Mensaje, 201 AS Codigo, @nuevo_id AS id;
        END

        -- R: LEER
        ELSE IF @opcion = 'R'
        BEGIN
            SELECT d.*,
                   t.nombre AS TratamientoNombre,
                   e.nombre AS EstatusNombre,
                   d.medico_asignado_id AS MedicoAsignadoId,
                   CASE WHEN o.id IS NULL THEN NULL
                        ELSE o.nombre + ' ' + ISNULL(o.apellido,'') END AS MedicoAsignadoNombre,
                   -- abonado a la línea (pagos confirmados): el cobro sugiere el saldo, no el subtotal
                   ISNULL((SELECT SUM(pa.monto_aplicado)
                           FROM dbo.pago_aplicacion pa
                           INNER JOIN dbo.pago pg ON pg.id = pa.pago_id
                           WHERE pa.plan_detalle_id = d.id AND pg.estado_pago_id = 1), 0) AS MontoPagado
            FROM dbo.plan_detalle d
            INNER JOIN dbo.tratamiento_catalogo t ON d.tratamiento_catalogo_id = t.id
            INNER JOIN dbo.cat_estatus_detalle e ON d.estatus_detalle_id = e.id
            LEFT  JOIN dbo.odontologo o ON o.usuario_id = d.medico_asignado_id
            WHERE d.plan_tratamiento_id = @plan_tratamiento_id AND d.activo = 1;
        END

        -- U: ACTUALIZAR
        ELSE IF @opcion = 'U'
        BEGIN
            IF NOT EXISTS (SELECT 1 FROM dbo.plan_detalle WHERE id = @id)
            BEGIN SELECT 'Error: No existe el detalle.' AS Mensaje, 404 AS Codigo; RETURN; END

            DECLARE @medico_anterior INT;
            SELECT @precio_base = precio_unitario_base, @plan_padre_id = plan_tratamiento_id,
                   @medico_anterior = medico_asignado_id
            FROM dbo.plan_detalle WHERE id = @id;

            UPDATE dbo.plan_detalle
            SET cantidad = ISNULL(@cantidad, cantidad),
                descuento_porcentaje = ISNULL(@descuento_porcentaje, descuento_porcentaje),
                descuento_monto = ISNULL(@descuento_monto, descuento_monto),
                estatus_detalle_id = ISNULL(@estatus_detalle_id, estatus_detalle_id),
                medico_asignado_id = ISNULL(@medico_asignado_id, medico_asignado_id),
                usuario_autorizo_id = ISNULL(@usuario_autorizo_id, usuario_autorizo_id)
            WHERE id = @id;

            UPDATE dbo.plan_detalle
            SET subtotal_final = (precio_unitario_base - descuento_monto) * (1 - (descuento_porcentaje/100.0)) * cantidad
            WHERE id = @id;

            -- Si cambió el doctor, la línea toma la regla del doctor nuevo
            IF @medico_asignado_id IS NOT NULL AND @medico_asignado_id <> ISNULL(@medico_anterior, -1)
            BEGIN
                -- Congelar la regla de comisión del doctor de la línea
                UPDATE d
                   SET ModeloComision        = c.Modelo,   -- NULL si el doctor no tiene config: el reporte usa la vigente
                       PorcentajeDoctor      = c.PorcentajeDoctor,
                       ReferenteOdontologoId = c.ReferenteOdontologoId,
                       PorcentajeReferente   = c.PorcentajeReferente
                  FROM dbo.plan_detalle d
                  LEFT JOIN dbo.odontologo o ON o.usuario_id = d.medico_asignado_id AND o.estado = 1
                  LEFT JOIN dbo.OdontologoLiquidacion c ON c.OdontologoId = o.id AND c.Estado = 1
                 WHERE d.id = @id;
            END

            EXEC sp_recalcular_plan @plan_padre_id;

            SELECT 'Detalle actualizado correctamente.' AS Mensaje, 200 AS Codigo;
        END

        -- D: ELIMINAR
        ELSE IF @opcion = 'D'
        BEGIN
             IF NOT EXISTS (SELECT 1 FROM dbo.plan_detalle WHERE id = @id)
            BEGIN SELECT 'Error: No existe el detalle.' AS Mensaje, 404 AS Codigo; RETURN; END

            SELECT @plan_padre_id = plan_tratamiento_id FROM dbo.plan_detalle WHERE id = @id;
            UPDATE dbo.plan_detalle SET activo = 0, fecha_borrado = GETDATE() WHERE id = @id;
            EXEC sp_recalcular_plan @plan_padre_id;
            SELECT 'Item eliminado correctamente.' AS Mensaje, 200 AS Codigo;
        END

    END TRY
    BEGIN CATCH
        SELECT 'Error interno: ' + ERROR_MESSAGE() AS Mensaje, 500 AS Codigo;
    END CATCH
END
