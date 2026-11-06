-- ⚠️  ROTO EN PRODUCCIÓN — NO es una migración de Flyway (por eso vive fuera de db/migration).
--
-- Este SP referencia las columnas 'categoria' y 'contenido', que NO existen en
-- dbo.whatsapp_plantilla. Las columnas reales son: id, clave, nombre, estado,
-- usuario_creacion, fecha_creacion, usuario_modifico, fecha_modifico,
-- twilio_template_identifier.
--
-- En Azure existe (se creó antes de que la tabla cambiara) pero falla en runtime
-- con «Invalid column name». El módulo WhatsApp está pausado, por eso nadie lo notó.
--
-- Al corregirlo: mover el archivo a db/migration/ como R__sp_crud_whatsapp_plantilla.sql
-- y aplicarlo con flyway migrate.

CREATE OR ALTER PROCEDURE [dbo].[sp_crud_whatsapp_plantilla]
    @opcion char(1),
    @id int = null,
    @clave varchar(50) = null,
    @nombre varchar(120) = null,
    @contenido nvarchar(1500) = null,
    @variables varchar(400) = null,
    @categoria varchar(50) = null,
    @estado bit = null,
    @usuario varchar(60) = null
as
begin
    set nocount on;

    if @opcion = 'C' -- create
    begin
        insert into whatsapp_plantilla (clave, nombre, contenido, variables, categoria, estado, usuario_creacion, fecha_creacion)
        values (@clave, @nombre, @contenido, @variables, @categoria, isnull(@estado,1), @usuario, sysutcdatetime());
        select scope_identity() as id;
        return;
    end

    if @opcion = 'U' -- update
    begin
        update whatsapp_plantilla
           set nombre = isnull(@nombre, nombre),
               contenido = isnull(@contenido, contenido),
               variables = isnull(@variables, variables),
               categoria = isnull(@categoria, categoria),
               estado = isnull(@estado, estado),
               usuario_modifico = @usuario,
               fecha_modifico = sysutcdatetime()
         where id = @id or clave = @clave;
        select 1 as ok;
        return;
    end

    if @opcion = 'D' -- desactivar
    begin
        update whatsapp_plantilla
           set estado = 0,
               usuario_modifico = @usuario,
               fecha_modifico = sysutcdatetime()
         where id = @id or clave = @clave;
        select 1 as ok;
        return;
    end

    if @opcion = 'G' -- get by clave
    begin
        select top 1 * from whatsapp_plantilla
         where clave = @clave and estado = 1;
        return;
    end

    if @opcion = 'L' -- listar activos
    begin
        select * from whatsapp_plantilla
         where estado = 1
         order by categoria, nombre;
        return;
    end
end;
