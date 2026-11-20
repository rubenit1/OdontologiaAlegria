-- =====================================================================
-- VOLCADO DE CATÁLOGOS (SOLO LECTURA)  ·  decisión D1 del 2026-11-20
--
-- No modifica nada. Solo catálogos y conteos: NO saca datos de pacientes.
-- Sirve para diseñar el odontograma nuevo, el motor de diagnóstico, los
-- aranceles y la planificación sin adivinar qué hay en producción.
--
--   sqlcmd -S tcp:srv-bd1.database.windows.net,1433 -d DBOdontologia -U administrador -C \
--          -i db/deploy/06_volcado_catalogos_solo_lectura.sql -o volcado_catalogos.txt -W -s"|"
--
-- El resultado (volcado_catalogos.txt) se guarda en ~/dev/Odontologia/bitacora/.
-- =====================================================================
SET NOCOUNT ON;

PRINT '== 1. Hallazgos del odontograma y cuántas veces se usó cada uno';
SELECT h.id, h.nombre, h.categoria, h.estado,
       (SELECT COUNT(*) FROM dbo.odontograma_hallazgo oh WHERE oh.hallazgo_id = h.id) AS veces_usado,
       (SELECT COUNT(*) FROM dbo.odontograma_hallazgo oh WHERE oh.hallazgo_id = h.id AND oh.superficie_id IS NOT NULL) AS veces_con_superficie
FROM dbo.hallazgo_clinico_catalogo h
ORDER BY h.categoria, h.id;

PRINT '== 2. Superficies dentales';
SELECT s.id, s.nombre, s.estado,
       (SELECT COUNT(*) FROM dbo.odontograma_hallazgo oh WHERE oh.superficie_id = s.id) AS veces_usada
FROM dbo.superficie_dental s
ORDER BY s.id;

PRINT '== 3. Piezas dentales (¿están las temporales?)';
SELECT p.id, p.codigo_fdi, p.nombre, p.cuadrante, p.estado
FROM dbo.pieza_dental p
ORDER BY p.codigo_fdi;

PRINT '== 4. Odontogramas guardados (cuánto hay que seguir leyendo: decisión D2)';
SELECT
  (SELECT COUNT(*) FROM dbo.exploracion_clinica)                              AS exploraciones,
  (SELECT COUNT(*) FROM dbo.odontograma WHERE estado = 1)                     AS piezas_con_registro,
  (SELECT COUNT(*) FROM dbo.odontograma_hallazgo)                             AS hallazgos_guardados,
  (SELECT COUNT(*) FROM dbo.odontograma_tratamiento_sugerido WHERE estado = 1) AS tratamientos_sugeridos,
  (SELECT COUNT(*) FROM dbo.sugerencia_tratamiento_matriz)                    AS filas_matriz_sugerencia;

PRINT '== 5. Categorías de tratamiento';
SELECT c.id, c.nombre, c.activo,
       (SELECT COUNT(*) FROM dbo.tratamiento_catalogo t WHERE t.categoria_id = c.id AND t.activo = 1) AS tratamientos_activos
FROM dbo.categoria_tratamiento c
ORDER BY c.nombre;

PRINT '== 6. Tratamientos (nombre exacto, precio, comisión y uso en presupuestos)';
SELECT t.id, c.nombre AS categoria, t.nombre, t.precio, t.activo,
       t.TipoComision, t.BaseHonorario, t.MontoDoctor, t.MontoClinica,
       (SELECT COUNT(*) FROM dbo.plan_detalle d WHERE d.tratamiento_catalogo_id = t.id AND d.activo = 1) AS lineas_en_planes
FROM dbo.tratamiento_catalogo t
LEFT JOIN dbo.categoria_tratamiento c ON c.id = t.categoria_id
ORDER BY c.nombre, t.nombre;

PRINT '== 7. Tratamientos con nombre repetido (riesgo al sembrar por nombre)';
SELECT t.nombre, COUNT(*) AS veces
FROM dbo.tratamiento_catalogo t
GROUP BY t.nombre
HAVING COUNT(*) > 1
ORDER BY veces DESC, t.nombre;

PRINT '== 8. Materiales, procedimientos y lista_precio (¿existe la tabla?)';
SELECT m.id, m.nombre, m.estado, m.calidad_id FROM dbo.material m ORDER BY m.nombre;
SELECT p.id, p.nombre, p.estado FROM dbo.procedimiento p ORDER BY p.nombre;
SELECT CASE WHEN OBJECT_ID('dbo.lista_precio') IS NULL THEN 'NO existe' ELSE 'SI existe' END AS tabla_lista_precio;
IF OBJECT_ID('dbo.lista_precio') IS NOT NULL
    EXEC('SELECT id, procedimiento_id, material_id, nombre_opcion, monto, estado FROM dbo.lista_precio ORDER BY procedimiento_id, monto');

PRINT '== 9. Roles (nombre exacto: de esto depende quién puede recetar o cobrar)';
SELECT r.id, r.nombre, r.estado,
       (SELECT COUNT(*) FROM dbo.usuario u WHERE u.rol_id = r.id) AS usuarios
FROM dbo.rol r
ORDER BY r.nombre;

PRINT '== 10. Tipos de mordida y uso';
SELECT m.id, m.nombre, m.estado,
       (SELECT COUNT(*) FROM dbo.exploracion_clinica e WHERE e.tipo_mordida_id = m.id) AS veces_usado
FROM dbo.tipo_mordida m
ORDER BY m.id;

PRINT '== 11. Especialidades y cuántos odontólogos las tienen';
SELECT e.id, e.nombre, e.estado,
       (SELECT COUNT(*) FROM dbo.odontologo_especialidad oe WHERE oe.especialidad_id = e.id) AS odontologos
FROM dbo.especialidad e
ORDER BY e.nombre;

PRINT '== 12. Estados de plan y de línea';
SELECT id, nombre, descripcion, activo FROM dbo.cat_estatus_plan ORDER BY id;
SELECT id, nombre, activo FROM dbo.cat_estatus_detalle ORDER BY id;

PRINT '== 13. Planes por estado (decisión D5: reusar "Aprobado" como plan escogido)';
SELECT ep.id AS estatus_plan_id, ep.nombre, COUNT(p.id) AS planes
FROM dbo.cat_estatus_plan ep
LEFT JOIN dbo.plan_tratamiento p ON p.estatus_plan_id = ep.id AND p.activo = 1
GROUP BY ep.id, ep.nombre
ORDER BY ep.id;

PRINT '== 14. Líneas por estado, con y sin pagos (decisión D4: separar "Realizado" de "pagado")';
SELECT ed.id AS estatus_detalle_id, ed.nombre,
       COUNT(d.id) AS lineas,
       COUNT(pg.plan_detalle_id) AS lineas_con_pago
FROM dbo.cat_estatus_detalle ed
LEFT JOIN dbo.plan_detalle d ON d.estatus_detalle_id = ed.id AND d.activo = 1
LEFT JOIN (SELECT DISTINCT pa.plan_detalle_id FROM dbo.pago_aplicacion pa) pg ON pg.plan_detalle_id = d.id
GROUP BY ed.id, ed.nombre
ORDER BY ed.id;

PRINT '== 15. Exploración: uso de los campos que el diseño nuevo reemplaza';
SELECT
  SUM(CASE WHEN requiere_escaneo = 1 THEN 1 ELSE 0 END)                    AS con_escaneo,
  SUM(CASE WHEN RequiereRadiografiasComplementarias = 1 THEN 1 ELSE 0 END) AS con_radiografias,
  SUM(CASE WHEN requiere_ateneo = 1 THEN 1 ELSE 0 END)                     AS con_ateneo,
  SUM(CASE WHEN RequiereOdontologiaGeneral = 1 THEN 1 ELSE 0 END)          AS con_odontologia_general,
  SUM(CASE WHEN requiere_rehabilitacion = 1 THEN 1 ELSE 0 END)             AS con_rehabilitacion,
  SUM(CASE WHEN requiere_ortodoncia = 1 THEN 1 ELSE 0 END)                 AS con_ortodoncia
FROM dbo.exploracion_clinica;

PRINT '== 16. Versión de Flyway aplicada';
IF OBJECT_ID('dbo.flyway_schema_history') IS NOT NULL
    EXEC('SELECT TOP 5 installed_rank, version, description, success, installed_on FROM dbo.flyway_schema_history WHERE version IS NOT NULL ORDER BY installed_rank DESC');
