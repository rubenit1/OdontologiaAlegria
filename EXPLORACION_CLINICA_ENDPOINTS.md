# Nuevos Endpoints de ExploracionClinica - Documentación

## Resumen
Se han agregado dos nuevos endpoints al controlador `ExploracionClinicaController` para optimizar la carga del historial y prevenir registros duplicados en el módulo de odontología.

## Endpoints Implementados

### 1. Obtener Historial por Paciente
**Ruta:** `GET /api/exploracionclinica/paciente/{pacienteId}`

**Descripción:** Devuelve una lista de todas las exploraciones clínicas realizadas a un paciente específico.

**Parámetros:**
- `pacienteId` (int, requerido): ID del paciente

**Respuesta Exitosa (200 OK):**
```json
[
  {
    "id": 1,
    "citaId": 10,
    "pacienteId": 5,
    "pacienteNombre": "Juan Pérez García",
    "fecha": "2024-02-10T00:00:00",
    "fechaCita": "2024-02-10T10:00:00",
    "palpacionTemporalesMaseteros": "Normal",
    "palpacionAtm": "Sin dolor",
    "palpacionCervicales": "Normal",
    "guiaCaninaDerecha": "Adecuada",
    "guiaCaninaIzquierda": "Adecuada",
    "guiaAnterior": "Normal",
    "tipoMordidaId": 1,
    "tipoMordidaNombre": "Clase I",
    "tejidosBlandosHallazgo": "Normal",
    "tejidosBlandosObs": null,
    "enciasHallazgo": "Sanas",
    "enciasObs": null,
    "lenguaHallazgo": "Normal",
    "lenguaObs": null,
    "paladarHallazgo": "Normal",
    "paladarObs": null,
    "pisoBocaHallazgo": "Normal",
    "pisoBocaObs": null,
    "requiereEscaneo": false,
    "requiereRehabilitacion": false,
    "requiereOrtodoncia": false,
    "requiereAteneo": false,
    "estudiosComplementarios": null,
    "creadoPorUsuarioId": 1,
    "fechaCreacion": "2024-02-10T10:30:00",
    "estado": true
  }
]
```

**Ejemplo de uso (JavaScript/TypeScript):**
```typescript
async function cargarHistorialPaciente(pacienteId: number) {
  try {
    const response = await fetch(
      `${API_URL}/api/exploracionclinica/paciente/${pacienteId}`,
      {
        headers: {
          'Authorization': `Bearer ${token}`,
          'Content-Type': 'application/json'
        }
      }
    );
    
    if (!response.ok) {
      throw new Error('Error al cargar historial');
    }
    
    const exploraciones = await response.json();
    return exploraciones;
  } catch (error) {
    console.error('Error:', error);
    throw error;
  }
}
```

---

### 2. Obtener Exploración por Cita (Filtro de Seguridad)
**Ruta:** `GET /api/exploracionclinica/cita/{citaId}`

**Descripción:** Devuelve la exploración clínica asociada a una cita específica. Este endpoint es crucial para prevenir la creación de exploraciones duplicadas.

**Parámetros:**
- `citaId` (int, requerido): ID de la cita

**Respuesta Exitosa (200 OK):**
```json
{
  "id": 1,
  "citaId": 10,
  "pacienteId": 5,
  "pacienteNombre": "Juan Pérez García",
  "fecha": "2024-02-10T00:00:00",
  "fechaCita": "2024-02-10T10:00:00",
  "palpacionTemporalesMaseteros": "Normal",
  "palpacionAtm": "Sin dolor",
  "palpacionCervicales": "Normal",
  "guiaCaninaDerecha": "Adecuada",
  "guiaCaninaIzquierda": "Adecuada",
  "guiaAnterior": "Normal",
  "tipoMordidaId": 1,
  "tipoMordidaNombre": "Clase I",
  "tejidosBlandosHallazgo": "Normal",
  "tejidosBlandosObs": null,
  "enciasHallazgo": "Sanas",
  "enciasObs": null,
  "lenguaHallazgo": "Normal",
  "lenguaObs": null,
  "paladarHallazgo": "Normal",
  "paladarObs": null,
  "pisoBocaHallazgo": "Normal",
  "pisoBocaObs": null,
  "requiereEscaneo": false,
  "requiereRehabilitacion": false,
  "requiereOrtodoncia": false,
  "requiereAteneo": false,
  "estudiosComplementarios": null,
  "creadoPorUsuarioId": 1,
  "fechaCreacion": "2024-02-10T10:30:00",
  "estado": true
}
```

**Respuesta cuando no existe (404 Not Found):**
```json
{
  "mensaje": "No existe una exploración clínica para esta cita."
}
```

**Ejemplo de uso (JavaScript/TypeScript):**
```typescript
async function verificarExploracionExistente(citaId: number) {
  try {
    const response = await fetch(
      `${API_URL}/api/exploracionclinica/cita/${citaId}`,
      {
        headers: {
          'Authorization': `Bearer ${token}`,
          'Content-Type': 'application/json'
        }
      }
    );
    
    if (response.status === 404) {
      // No existe exploración para esta cita - seguro crear una nueva
      return null;
    }
    
    if (!response.ok) {
      throw new Error('Error al verificar exploración');
    }
    
    // Ya existe una exploración para esta cita
    const exploracion = await response.json();
    return exploracion;
  } catch (error) {
    console.error('Error:', error);
    throw error;
  }
}

// Uso antes de crear una nueva exploración
async function crearExploracion(citaId: number, datos: any) {
  // Primero verificar si ya existe
  const existente = await verificarExploracionExistente(citaId);
  
  if (existente) {
    alert('Ya existe una exploración clínica activa para esta cita.');
    // Opcionalmente, redirigir a editar la existente
    return existente;
  }
  
  // Si no existe, proceder a crear
  const response = await fetch(
    `${API_URL}/api/exploracionclinica`,
    {
      method: 'POST',
      headers: {
        'Authorization': `Bearer ${token}`,
        'Content-Type': 'application/json'
      },
      body: JSON.stringify(datos)
    }
  );
  
  return await response.json();
}
```

---

## Formato de Datos (DTOs)

### Convención de Nombres
**IMPORTANTE:** El backend utiliza **PascalCase** para todas las propiedades de los DTOs.

### ExploracionClinicaCreateDto (POST)
```typescript
interface ExploracionClinicaCreateDto {
  citaId: number;              // ID de la cita (requerido)
  pacienteId: number;          // ID del paciente (requerido)
  
  // Evaluación extraoral
  palpacionTemporalesMaseteros?: string;
  palpacionAtm?: string;
  palpacionCervicales?: string;
  
  // Evaluación intraoral
  guiaCaninaDerecha?: string;
  guiaCaninaIzquierda?: string;
  guiaAnterior?: string;
  tipoMordidaId?: number;
  
  // Observaciones tejidos
  tejidosBlandosHallazgo?: string;
  tejidosBlandosObs?: string;
  enciasHallazgo?: string;
  enciasObs?: string;
  lenguaHallazgo?: string;
  lenguaObs?: string;
  paladarHallazgo?: string;
  paladarObs?: string;
  pisoBocaHallazgo?: string;
  pisoBocaObs?: string;
  
  // Clasificación
  requiereEscaneo: boolean;
  requiereRehabilitacion: boolean;
  requiereOrtodoncia: boolean;
  requiereAteneo: boolean;
  estudiosComplementarios?: string;
  
  // NOTA: creadoPorUsuarioId se establece automáticamente desde el token JWT
  // No es necesario enviarlo desde el frontend
}
```

### Mapeo Frontend → Backend
Si tu frontend usa camelCase, debes mapear las propiedades:

```typescript
function mapearParaBackend(datos: any) {
  return {
    CitaId: datos.citaId,
    PacienteId: datos.pacienteId,
    PalpacionTemporalesMaseteros: datos.palpacionTemporalesMaseteros,
    PalpacionAtm: datos.palpacionAtm,
    PalpacionCervicales: datos.palpacionCervicales,
    GuiaCaninaDerecha: datos.guiaCaninaDerecha,
    GuiaCaninaIzquierda: datos.guiaCaninaIzquierda,
    GuiaAnterior: datos.guiaAnterior,
    TipoMordidaId: datos.tipoMordidaId,
    TejidosBlandosHallazgo: datos.tejidosBlandosHallazgo,
    TejidosBlandosObs: datos.tejidosBlandosObs,
    EnciasHallazgo: datos.enciasHallazgo,
    EnciasObs: datos.enciasObs,
    LenguaHallazgo: datos.lenguaHallazgo,
    LenguaObs: datos.lenguaObs,
    PaladarHallazgo: datos.paladarHallazgo,
    PaladarObs: datos.paladarObs,
    PisoBocaHallazgo: datos.pisoBocaHallazgo,
    PisoBocaObs: datos.pisoBocaObs,
    RequiereEscaneo: datos.requiereEscaneo,
    RequiereRehabilitacion: datos.requiereRehabilitacion,
    RequiereOrtodoncia: datos.requiereOrtodoncia,
    RequiereAteneo: datos.requiereAteneo,
    EstudiosComplementarios: datos.estudiosComplementarios
  };
}
```

---

## Instalación y Configuración

### 1. Ejecutar los Stored Procedures
Ejecuta el archivo `ExploracionClinica_NewEndpoints.sql` en tu base de datos SQL Server:

```sql
-- Opción 1: Desde SQL Server Management Studio (SSMS)
-- Abre el archivo y ejecuta (F5)

-- Opción 2: Desde línea de comandos
sqlcmd -S tu_servidor -d BD_Odontologia -i ExploracionClinica_NewEndpoints.sql
```

### 2. Verificar la Instalación
Los stored procedures creados son:
- `dbo.sp_listar_exploraciones_por_paciente`
- `dbo.sp_obtener_exploracion_por_cita`

### 3. Compilar y Ejecutar el Backend
```bash
dotnet build
dotnet run
```

---

## Seguridad

### Autenticación
Todos los endpoints requieren autenticación JWT. Asegúrate de incluir el token en el header:

```typescript
headers: {
  'Authorization': `Bearer ${token}`,
  'Content-Type': 'application/json'
}
```

### Usuario de Auditoría
El campo `creadoPorUsuarioId` se establece automáticamente desde el token JWT en el backend. **No envíes este campo desde el frontend**, ya que será ignorado por seguridad.

---

## Manejo de Errores

### Códigos de Estado HTTP
- **200 OK**: Operación exitosa
- **201 Created**: Recurso creado exitosamente
- **400 Bad Request**: Datos inválidos
- **401 Unauthorized**: Token JWT inválido o ausente
- **404 Not Found**: Recurso no encontrado
- **500 Internal Server Error**: Error del servidor

### Ejemplo de Manejo de Errores
```typescript
async function manejarExploracion(citaId: number) {
  try {
    const response = await fetch(
      `${API_URL}/api/exploracionclinica/cita/${citaId}`,
      {
        headers: {
          'Authorization': `Bearer ${token}`,
          'Content-Type': 'application/json'
        }
      }
    );
    
    if (response.status === 404) {
      console.log('No existe exploración - se puede crear una nueva');
      return null;
    }
    
    if (response.status === 401) {
      console.error('Token inválido - redirigir a login');
      // Redirigir a login
      return;
    }
    
    if (!response.ok) {
      const error = await response.json();
      console.error('Error:', error.mensaje);
      throw new Error(error.mensaje);
    }
    
    return await response.json();
  } catch (error) {
    console.error('Error de red:', error);
    throw error;
  }
}
```

---

## Flujo Recomendado para el Frontend

### Escenario 1: Cargar Historial de Paciente
```typescript
// En el componente de pacientes
async function verHistorialExploraciones(pacienteId: number) {
  const exploraciones = await cargarHistorialPaciente(pacienteId);
  
  if (exploraciones.length === 0) {
    mostrarMensaje('Este paciente no tiene exploraciones clínicas registradas.');
  } else {
    mostrarListaExploraciones(exploraciones);
  }
}
```

### Escenario 2: Crear Nueva Exploración (con validación)
```typescript
async function iniciarNuevaExploracion(citaId: number, pacienteId: number) {
  // 1. Verificar si ya existe una exploración para esta cita
  const existente = await verificarExploracionExistente(citaId);
  
  if (existente) {
    // 2a. Si existe, preguntar al usuario qué hacer
    const continuar = confirm(
      'Ya existe una exploración clínica para esta cita. ¿Deseas editarla?'
    );
    
    if (continuar) {
      // Redirigir a editar la exploración existente
      navegarAEditar(existente.id);
    }
    return;
  }
  
  // 2b. Si no existe, mostrar formulario para crear nueva
  mostrarFormularioNuevaExploracion(citaId, pacienteId);
}
```

### Escenario 3: Guardar Exploración
```typescript
async function guardarExploracion(datos: any) {
  // Mapear datos a PascalCase
  const payload = mapearParaBackend(datos);
  
  try {
    const response = await fetch(
      `${API_URL}/api/exploracionclinica`,
      {
        method: 'POST',
        headers: {
          'Authorization': `Bearer ${token}`,
          'Content-Type': 'application/json'
        },
        body: JSON.stringify(payload)
      }
    );
    
    if (!response.ok) {
      const error = await response.json();
      throw new Error(error.mensaje);
    }
    
    const resultado = await response.json();
    mostrarMensaje('Exploración clínica guardada exitosamente');
    return resultado;
  } catch (error) {
    console.error('Error al guardar:', error);
    mostrarError(error.message);
  }
}
```

---

## Notas Adicionales

### Formato de Respuesta
- Las listas se devuelven directamente como arrays JSON (sin envoltorios `$values`)
- Las fechas están en formato ISO 8601
- Los valores booleanos son `true`/`false` (no 0/1)

### Optimización
- Los endpoints están optimizados para devolver solo exploraciones activas (`estado = 1`)
- Las listas están ordenadas por fecha descendente (más recientes primero)
- Se incluyen JOINs optimizados para minimizar consultas adicionales

### Compatibilidad
- Compatible con .NET 6.0+
- SQL Server 2016+
- Requiere autenticación JWT configurada

---

## Soporte y Contacto

Para preguntas o problemas con estos endpoints, contacta al equipo de desarrollo.

**Fecha de creación:** 2024-02-11  
**Versión:** 1.0
