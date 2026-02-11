# 📐 Arquitectura de los Nuevos Endpoints

## Diagrama de Flujo

```
┌─────────────────────────────────────────────────────────────────────┐
│                          FRONTEND (Angular/React)                    │
│                                                                      │
│  ┌──────────────────────┐         ┌──────────────────────┐         │
│  │  Módulo Pacientes    │         │  Módulo Exploración  │         │
│  │                      │         │      Clínica         │         │
│  │  [Ver Historial] ────┼────┐    │                      │         │
│  └──────────────────────┘    │    │  [Nueva Exploración] │         │
│                              │    │          │           │         │
│                              │    └──────────┼───────────┘         │
│                              │               │                     │
└──────────────────────────────┼───────────────┼─────────────────────┘
                               │               │
                               │               │ JWT Token
                               ▼               ▼
┌─────────────────────────────────────────────────────────────────────┐
│                      BACKEND (ASP.NET Core)                          │
│                                                                      │
│  ┌────────────────────────────────────────────────────────────────┐ │
│  │         ExploracionClinicaController.cs                        │ │
│  │                                                                │ │
│  │  ┌──────────────────────┐  ┌──────────────────────┐          │ │
│  │  │ GetByPaciente()      │  │ GetByCita()          │          │ │
│  │  │ /paciente/{id}       │  │ /cita/{id}           │          │ │
│  │  │                      │  │                      │          │ │
│  │  │ Returns: Array       │  │ Returns: Single/404  │          │ │
│  │  └──────────┬───────────┘  └──────────┬───────────┘          │ │
│  └─────────────┼──────────────────────────┼──────────────────────┘ │
│                │                          │                        │
│                ▼                          ▼                        │
│  ┌────────────────────────────────────────────────────────────────┐ │
│  │         ExploracionClinicaRepo.cs                              │ │
│  │                                                                │ │
│  │  ┌──────────────────────────────────────────────────────────┐ │ │
│  │  │ ListarPorPacienteAsync(pacienteId)                       │ │ │
│  │  │   ↓                                                      │ │ │
│  │  │ QueryAsync<ExploracionClinicaDto>                        │ │ │
│  │  └──────────────────────────────────────────────────────────┘ │ │
│  │                                                                │ │
│  │  ┌──────────────────────────────────────────────────────────┐ │ │
│  │  │ ObtenerPorCitaAsync(citaId)                              │ │ │
│  │  │   ↓                                                      │ │ │
│  │  │ QueryFirstOrDefaultAsync<ExploracionClinicaDto>          │ │ │
│  │  └──────────────────────────────────────────────────────────┘ │ │
│  └────────────────────────────┬───────────────────────────────────┘ │
└───────────────────────────────┼─────────────────────────────────────┘
                                │
                                │ Dapper (ADO.NET)
                                ▼
┌─────────────────────────────────────────────────────────────────────┐
│                    SQL SERVER (BD_Odontologia)                       │
│                                                                      │
│  ┌────────────────────────────────────────────────────────────────┐ │
│  │  sp_listar_exploraciones_por_paciente                          │ │
│  │                                                                │ │
│  │  INPUT:  @paciente_id INT                                     │ │
│  │  OUTPUT: Lista de ExploracionClinicaDto                       │ │
│  │                                                                │ │
│  │  SELECT ec.*, p.nombre, c.fecha_hora_inicio, tm.nombre        │ │
│  │  FROM exploracion_clinica ec                                  │ │
│  │  JOIN paciente p ON ec.paciente_id = p.id                     │ │
│  │  JOIN cita c ON ec.cita_id = c.id                             │ │
│  │  LEFT JOIN catalogo_tipo_mordida tm ON ec.tipo_mordida_id...  │ │
│  │  WHERE ec.paciente_id = @paciente_id AND ec.estado = 1        │ │
│  │  ORDER BY ec.fecha DESC                                       │ │
│  └────────────────────────────────────────────────────────────────┘ │
│                                                                      │
│  ┌────────────────────────────────────────────────────────────────┐ │
│  │  sp_obtener_exploracion_por_cita                               │ │
│  │                                                                │ │
│  │  INPUT:  @cita_id INT                                         │ │
│  │  OUTPUT: ExploracionClinicaDto (o NULL)                       │ │
│  │                                                                │ │
│  │  SELECT ec.*, p.nombre, c.fecha_hora_inicio, tm.nombre        │ │
│  │  FROM exploracion_clinica ec                                  │ │
│  │  JOIN paciente p ON ec.paciente_id = p.id                     │ │
│  │  JOIN cita c ON ec.cita_id = c.id                             │ │
│  │  LEFT JOIN catalogo_tipo_mordida tm ON ec.tipo_mordida_id...  │ │
│  │  WHERE ec.cita_id = @cita_id AND ec.estado = 1                │ │
│  └────────────────────────────────────────────────────────────────┘ │
│                                                                      │
│  ┌────────────────────────────────────────────────────────────────┐ │
│  │  Tablas Relacionadas:                                          │ │
│  │  • exploracion_clinica (principal)                             │ │
│  │  • paciente (JOIN para nombre)                                 │ │
│  │  • cita (JOIN para fecha)                                      │ │
│  │  • catalogo_tipo_mordida (LEFT JOIN para tipo mordida)         │ │
│  └────────────────────────────────────────────────────────────────┘ │
└─────────────────────────────────────────────────────────────────────┘
```

---

## Flujo de Datos - Caso de Uso 1: Ver Historial

```
1. Usuario hace clic en "Ver Historial" en módulo de pacientes
   │
   ├─→ Frontend: GET /api/exploracionclinica/paciente/5
   │   Headers: Authorization: Bearer {jwt_token}
   │
   ├─→ Controller: GetByPaciente(5)
   │   ├─ Valida JWT token
   │   └─ Llama a _repo.ListarPorPacienteAsync(5)
   │
   ├─→ Repository: ListarPorPacienteAsync(5)
   │   ├─ Crea SqlConnection
   │   ├─ Ejecuta sp_listar_exploraciones_por_paciente
   │   └─ Retorna IEnumerable<ExploracionClinicaDto>
   │
   ├─→ SQL Server: sp_listar_exploraciones_por_paciente
   │   ├─ SELECT con JOINs
   │   ├─ Filtra por paciente_id = 5 AND estado = 1
   │   ├─ Ordena por fecha DESC
   │   └─ Retorna resultados
   │
   └─→ Frontend recibe: Array de exploraciones
       └─ Muestra lista en UI
```

---

## Flujo de Datos - Caso de Uso 2: Prevenir Duplicados

```
1. Usuario intenta crear nueva exploración para cita_id = 10
   │
   ├─→ Frontend: GET /api/exploracionclinica/cita/10
   │   Headers: Authorization: Bearer {jwt_token}
   │
   ├─→ Controller: GetByCita(10)
   │   ├─ Valida JWT token
   │   └─ Llama a _repo.ObtenerPorCitaAsync(10)
   │
   ├─→ Repository: ObtenerPorCitaAsync(10)
   │   ├─ Crea SqlConnection
   │   ├─ Ejecuta sp_obtener_exploracion_por_cita
   │   └─ Retorna ExploracionClinicaDto? (nullable)
   │
   ├─→ SQL Server: sp_obtener_exploracion_por_cita
   │   ├─ SELECT con JOINs
   │   ├─ Filtra por cita_id = 10 AND estado = 1
   │   └─ Retorna 1 registro o NULL
   │
   └─→ Frontend recibe respuesta:
       │
       ├─ Si 200 OK: Ya existe exploración
       │   └─ Mostrar mensaje: "Ya existe exploración para esta cita"
       │   └─ Opción: Editar exploración existente
       │
       └─ Si 404 Not Found: No existe exploración
           └─ Seguro crear nueva exploración
           └─ Mostrar formulario de creación
```

---

## Seguridad - Flujo de Autenticación

```
┌─────────────────────────────────────────────────────────────────────┐
│                          AUTENTICACIÓN JWT                           │
└─────────────────────────────────────────────────────────────────────┘

1. Usuario inicia sesión
   │
   ├─→ POST /api/auth/login
   │   Body: { username, password }
   │
   └─→ Backend genera JWT token
       │
       ├─ Claims incluidos:
       │  • ClaimTypes.NameIdentifier = usuario_id
       │  • ClaimTypes.Role = rol_usuario
       │  • exp = fecha_expiracion
       │
       └─ Retorna: { token: "eyJhbGc..." }

2. Frontend guarda token en localStorage/sessionStorage

3. Cada request incluye token:
   │
   └─→ Headers: { Authorization: "Bearer eyJhbGc..." }

4. Controller valida token:
   │
   ├─→ [Authorize] attribute valida automáticamente
   │
   ├─→ GetUserIdFromToken() extrae usuario_id
   │   var usuarioIdStr = User.FindFirstValue(ClaimTypes.NameIdentifier);
   │
   └─→ Se usa para auditoría (creado_por_usuario_id)
```

---

## Mapeo de Datos - Nomenclatura

```
┌─────────────────────────────────────────────────────────────────────┐
│                      CONVENCIÓN DE NOMBRES                           │
└─────────────────────────────────────────────────────────────────────┘

FRONTEND (JavaScript/TypeScript)
  camelCase
  ├─ citaId
  ├─ pacienteId
  └─ tipoMordidaId
       │
       │ Mapeo necesario
       ▼
BACKEND (C# DTOs)
  PascalCase
  ├─ CitaId
  ├─ PacienteId
  └─ TipoMordidaId
       │
       │ Dapper mapea automáticamente
       ▼
SQL SERVER (Stored Procedures)
  snake_case
  ├─ @cita_id
  ├─ @paciente_id
  └─ @tipo_mordida_id
       │
       │ Columnas de tabla
       ▼
TABLAS (SQL Server)
  snake_case
  ├─ cita_id
  ├─ paciente_id
  └─ tipo_mordida_id
```

---

## Estructura de Archivos Modificados

```
AppOdontologia/
│
├── Controllers/
│   └── ExploracionClinicaController.cs  ✏️ MODIFICADO
│       ├── GetByPaciente()              ➕ NUEVO
│       └── GetByCita()                  ➕ NUEVO
│
├── Repositories/
│   └── ExploracionClinicaRepo.cs        ✏️ MODIFICADO
│       ├── ListarPorPacienteAsync()     ➕ NUEVO
│       └── ObtenerPorCitaAsync()        ➕ NUEVO
│
├── DTOs/
│   └── ExploracionClinica/
│       ├── ExploracionClinicaDto.cs     ✅ Sin cambios
│       └── ExploracionClinicaCreateDto.cs ✅ Sin cambios
│
├── ExploracionClinica_NewEndpoints.sql  📄 NUEVO
│   ├── sp_listar_exploraciones_por_paciente
│   └── sp_obtener_exploracion_por_cita
│
├── EXPLORACION_CLINICA_ENDPOINTS.md     📚 NUEVO
│   └── Documentación completa
│
├── RESUMEN_IMPLEMENTACION.md            📋 NUEVO
│   └── Resumen ejecutivo
│
├── QUICK_REFERENCE.md                   🚀 NUEVO
│   └── Referencia rápida
│
└── ARQUITECTURA.md                      📐 NUEVO (este archivo)
    └── Diagramas y flujos
```

---

## Endpoints Disponibles - Resumen

```
┌─────────────────────────────────────────────────────────────────────┐
│                    ENDPOINTS EXPLORACION CLINICA                     │
└─────────────────────────────────────────────────────────────────────┘

EXISTENTES:
  ✅ GET    /api/exploracionclinica/{id}
  ✅ GET    /api/exploracionclinica/{id}/completa
  ✅ POST   /api/exploracionclinica
  ✅ PUT    /api/exploracionclinica/{id}
  ✅ DELETE /api/exploracionclinica/{id}

NUEVOS:
  ➕ GET    /api/exploracionclinica/paciente/{pacienteId}
     └─ Retorna: Array de exploraciones del paciente

  ➕ GET    /api/exploracionclinica/cita/{citaId}
     └─ Retorna: Exploración de la cita (o 404)
```

---

## Performance y Optimización

```
┌─────────────────────────────────────────────────────────────────────┐
│                    OPTIMIZACIONES IMPLEMENTADAS                      │
└─────────────────────────────────────────────────────────────────────┘

1. ÍNDICES RECOMENDADOS (SQL Server):
   
   CREATE INDEX IX_ExploracionClinica_PacienteId 
   ON exploracion_clinica(paciente_id) 
   WHERE estado = 1;
   
   CREATE INDEX IX_ExploracionClinica_CitaId 
   ON exploracion_clinica(cita_id) 
   WHERE estado = 1;

2. STORED PROCEDURES:
   ✅ JOINs optimizados
   ✅ Filtro por estado = 1 (solo activos)
   ✅ Ordenamiento en base de datos
   ✅ Sin N+1 queries

3. DAPPER:
   ✅ Mapeo automático de propiedades
   ✅ Sin overhead de Entity Framework
   ✅ Queries compiladas

4. CONTROLLER:
   ✅ Async/await en todos los métodos
   ✅ Validación temprana (ModelState)
   ✅ Respuestas tipadas
```

---

**Fecha de creación**: 2024-02-11  
**Versión**: 1.0  
**Autor**: Sistema de Desarrollo
