# Migraciones de base de datos (Flyway)

Antes, los cambios de esquema se ejecutaban a mano contra Azure y no quedaba rastro
de qué se había aplicado. Ahora todo cambio de BD vive aquí y queda versionado.

## Estructura

```
db/
  flyway.conf                    Conexión y opciones (SIN contraseña)
  migration/
    V1__baseline_schema.sql      Esquema completo: tipos, tablas, FKs, índices, vistas
    R__sp_*.sql                  Un archivo por stored procedure (83)
  pending-fix/                   SPs rotos en producción, fuera del ciclo de Flyway
```

**Versionadas (`V*`)** — se aplican una sola vez, en orden. Todo cambio de esquema
(tablas, columnas, índices, FKs) va aquí.

**Repetibles (`R__`)** — Flyway las re-aplica sola cuando cambia el contenido del
archivo. Todos los stored procedures son repetibles y usan `CREATE OR ALTER`, así que
para modificar un SP se edita su archivo y se corre `migrate`. Nada de `V2`, `V3` por
cada cambio de SP.

## Requisitos

```bash
brew install flyway
export FLYWAY_PASSWORD='<password de administrador>'
```

La contraseña **nunca** va en `flyway.conf`. Sale de la variable de entorno, igual
que el resto de credenciales del proyecto.

## Uso

Todos los comandos se corren desde la raíz de `OdontologiaAlegria/`.

```bash
# Qué está aplicado y qué está pendiente
flyway -configFiles=db/flyway.conf info

# Aplicar lo pendiente
flyway -configFiles=db/flyway.conf migrate

# Verificar que nada aplicado cambió a espaldas de Flyway
flyway -configFiles=db/flyway.conf validate
```

## Primera vez contra Azure (una sola vez)

La BD de producción ya existía antes de Flyway, así que **no** hay que ejecutar V1
sobre ella — solo marcarla como que ya está en la versión 1:

```bash
flyway -configFiles=db/flyway.conf baseline   # crea flyway_schema_history, marca v1
flyway -configFiles=db/flyway.conf migrate    # aplica los 83 R__ (no-op: son los mismos SPs)
```

Después de eso, `info` debe mostrar todo en `Success`.

## Cómo hacer un cambio de esquema

1. Crear `db/migration/V2__descripcion_corta.sql` con `BEGIN TRANSACTION` / `COMMIT`
   y el `-- ROLLBACK;` comentado al final, como siempre.
2. Probarlo contra una BD local (ver abajo).
3. `flyway -configFiles=db/flyway.conf migrate` contra Azure.
4. Commitear el archivo junto con el código que lo necesita.

Para cambiar un SP: se edita su `R__sp_*.sql` y se corre `migrate`. Nada más.

## Probar contra una BD local antes de tocar Azure

```bash
docker run -d --name mssql-local --platform linux/amd64 \
  -e ACCEPT_EULA=Y -e MSSQL_SA_PASSWORD='TuPassword123!' -e MSSQL_PID=Developer \
  -p 14333:1433 mcr.microsoft.com/mssql/server:2022-latest

sqlcmd -S tcp:localhost,14333 -U sa -C -Q "CREATE DATABASE DBOdontologia;"

FLYWAY_PASSWORD='TuPassword123!' flyway -configFiles=db/flyway.conf \
  -url="jdbc:sqlserver://localhost:14333;databaseName=DBOdontologia;encrypt=true;trustServerCertificate=true" \
  -user=sa migrate
```

Esto reconstruye el esquema completo desde cero. Es la forma de comprobar que el
baseline sigue siendo válido.

## Cómo se generó el baseline

Extraído de Azure con SqlPackage (`dotnet tool install -g microsoft.sqlpackage`).

> La versión actual de SqlPackage pide un runtime .NET 8 más nuevo que el SDK que hay
> instalado. Si falla con «You must install or update .NET», instalar el runtime al lado
> y apuntarle: `./dotnet-install.sh --runtime dotnet --channel 8.0 --install-dir ~/.dotnet-runtime`
> y luego `export DOTNET_ROOT=~/.dotnet-runtime`.


```bash
sqlpackage /Action:Extract /TargetFile:schema.sql /p:ExtractTarget=File \
  /p:ExtractAllTableData=false /SourceServerName:srv-bd1.database.windows.net \
  /SourceDatabaseName:DBOdontologia /SourceUser:administrador /SourcePassword:"$PWD"
```

Con dos ajustes sobre la salida cruda:

- **Los FOREIGN KEY se sacaron de los `CREATE TABLE`** y se aplican al final como
  `ALTER TABLE ... ADD CONSTRAINT`. SqlPackage no emite las tablas en orden
  topológico, así que los FK inline apuntaban a tablas que aún no existían.
- **Los stored procedures se sacaron del V1** y se convirtieron en `R__` con
  `CREATE OR ALTER`.

Se excluyen los objetos de sistema de SSMS (`sp_*diagram*`, `fn_diagramobjects`,
`sysdiagrams`, `database_firewall_rules`): no son parte de la aplicación.

## Verificación del baseline

Reconstruido desde cero en SQL Server 2022 local, contra producción:

| Objeto | Azure | Reconstruido |
|---|---|---|
| Tablas | 92 | 92 |
| Stored procedures | 83 | 82 (*) |
| Vistas | 1 | 1 |
| Foreign keys | 112 | 112 |
| Tipos de tabla | 12 | 12 |
| Índices no clusterizados | 33 | 33 |

(*) `sp_crud_whatsapp_plantilla` está en `pending-fix/`: referencia columnas que no
existen en `whatsapp_plantilla`, así que no se puede crear en una BD limpia. En Azure
existe porque se creó antes de que la tabla cambiara, pero falla en runtime.

## Reglas

- `flyway clean` está deshabilitado en la config. Borra todos los objetos del esquema;
  nunca debe poder correr contra esta BD.
- Sigue vigente hacer backup de una tabla antes de un `ALTER`/`DROP` grande.
- Nunca editar un `V*` ya aplicado: `validate` va a fallar. Se corrige con un `V` nuevo.
