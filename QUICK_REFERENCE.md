# 🚀 Quick Reference - ExploracionClinica Endpoints

## Nuevos Endpoints Disponibles

### 1️⃣ Obtener Historial por Paciente
```
GET /api/exploracionclinica/paciente/{pacienteId}
```

**Ejemplo:**
```typescript
const response = await fetch(
  `${API_URL}/api/exploracionclinica/paciente/5`,
  {
    headers: { 'Authorization': `Bearer ${token}` }
  }
);
const exploraciones = await response.json();
// Retorna: Array de exploraciones
```

---

### 2️⃣ Verificar Exploración por Cita
```
GET /api/exploracionclinica/cita/{citaId}
```

**Ejemplo:**
```typescript
const response = await fetch(
  `${API_URL}/api/exploracionclinica/cita/10`,
  {
    headers: { 'Authorization': `Bearer ${token}` }
  }
);

if (response.status === 404) {
  // No existe - seguro crear nueva
  crearNuevaExploracion();
} else {
  // Ya existe - mostrar o editar
  const exploracion = await response.json();
  editarExploracion(exploracion);
}
```

---

## ⚠️ IMPORTANTE: Nomenclatura

### ✅ USAR (PascalCase):
```json
{
  "citaId": 10,
  "pacienteId": 5,
  "tipoMordidaId": 1,
  "palpacionAtm": "Normal",
  "requiereEscaneo": false
}
```

### ❌ NO USAR:
```json
{
  "cita_id": 10,        // ❌ snake_case
  "paciente_Id": 5,     // ❌ mixto
  "Cita_Id": 10         // ❌ Pascal_Snake
}
```

---

## 🔐 Autenticación

**Siempre incluir:**
```typescript
headers: {
  'Authorization': `Bearer ${token}`,
  'Content-Type': 'application/json'
}
```

**NO enviar:**
- `creadoPorUsuarioId` - Se establece automáticamente desde el token

---

## 📋 Flujo Recomendado

### Al crear nueva exploración:
```typescript
// 1. Verificar si ya existe
const existe = await verificarExploracion(citaId);

// 2. Si existe, preguntar al usuario
if (existe) {
  if (confirm('Ya existe. ¿Editar?')) {
    editarExploracion(existe.id);
  }
  return;
}

// 3. Si no existe, crear nueva
crearNuevaExploracion(citaId, pacienteId);
```

---

## 🎯 Respuestas HTTP

| Código | Significado | Acción |
|--------|-------------|--------|
| 200 | Éxito | Procesar datos |
| 404 | No encontrado | Crear nuevo o mostrar mensaje |
| 401 | No autorizado | Redirigir a login |
| 400 | Datos inválidos | Mostrar errores de validación |

---

## 📦 Estructura de Respuesta

```typescript
interface ExploracionClinicaDto {
  id: number;
  citaId: number;
  pacienteId: number;
  pacienteNombre: string;
  fecha: string;              // ISO 8601
  fechaCita: string;          // ISO 8601
  
  // Evaluación extraoral
  palpacionTemporalesMaseteros?: string;
  palpacionAtm?: string;
  palpacionCervicales?: string;
  
  // Evaluación intraoral
  guiaCaninaDerecha?: string;
  guiaCaninaIzquierda?: string;
  guiaAnterior?: string;
  tipoMordidaId?: number;
  tipoMordidaNombre?: string;
  
  // Observaciones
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
  
  // Auditoría
  creadoPorUsuarioId: number;
  fechaCreacion: string;      // ISO 8601
  estado: boolean;
}
```

---

## 🛠️ Funciones de Utilidad

### Verificar Exploración Existente
```typescript
async function verificarExploracion(citaId: number) {
  try {
    const response = await fetch(
      `${API_URL}/api/exploracionclinica/cita/${citaId}`,
      { headers: { 'Authorization': `Bearer ${token}` } }
    );
    
    return response.status === 200 
      ? await response.json() 
      : null;
  } catch (error) {
    console.error('Error:', error);
    return null;
  }
}
```

### Cargar Historial
```typescript
async function cargarHistorial(pacienteId: number) {
  const response = await fetch(
    `${API_URL}/api/exploracionclinica/paciente/${pacienteId}`,
    { headers: { 'Authorization': `Bearer ${token}` } }
  );
  
  if (!response.ok) throw new Error('Error al cargar historial');
  return await response.json();
}
```

### Crear Exploración
```typescript
async function crearExploracion(datos: any) {
  // Mapear a PascalCase
  const payload = {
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
  
  return await response.json();
}
```

---

## 📄 Documentación Completa

Ver `EXPLORACION_CLINICA_ENDPOINTS.md` para:
- Ejemplos detallados
- Manejo de errores
- Casos de uso completos
- Troubleshooting

---

**Última actualización**: 2024-02-11
