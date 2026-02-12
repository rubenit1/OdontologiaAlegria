# 🏥 Implementación de Campos Detallados para Enfermedades Sistémicas

## 📋 Resumen de Cambios

Se ha implementado la funcionalidad para capturar información detallada sobre **Diabetes** y **Presión Arterial** cuando el paciente indica que padece enfermedades sistémicas.

---

## ✅ Cambios Realizados

### 1. **Base de Datos**

#### 📄 Migración: `006_Update_Antecedente_Medico_Fields.sql`

**Nuevos campos agregados a `antecedente_medico_paciente`:**

| Campo | Tipo | Descripción |
|-------|------|-------------|
| `diabetes_valor_preprandial` | DECIMAL(5,2) | Valor en ayunas (70-130 mg/dl normal, <100 mg/dl) |
| `diabetes_valor_postprandial` | DECIMAL(5,2) | Valor 1-2 hrs después de comer (<180 mg/dl normal, <130 mg/dl) |
| `presion_tipo` | VARCHAR(20) | "hipertension" o "hipotension" |
| `presion_rango_actual` | VARCHAR(20) | Ej: "120/80" |
| `presion_controlado` | BIT | TRUE = controlado, FALSE = no controlado |
| `presion_control_descripcion` | VARCHAR(500) | Descripción de cómo está controlado |

**Campos eliminados (obsoletos):**
- `diabetesPre`
- `diabetesPreMedicion`
- `diabetesPost`
- `diabetesPostMedicion`
- `presion_arterial_medicion`
- `presion_arterial_obs`

### 2. **Backend - DTOs**

#### 📄 Archivo: `DTOs/Antecedentes Medicos/AntecedenteMedicoRequest.cs`

```csharp
// ==== DIABETES ====
public bool diabetes { get; set; }
public decimal? diabetesValorPreprandial { get; set; }  // Valor en ayunas
public decimal? diabetesValorPostprandial { get; set; } // Valor postprandial
public string? diabetesObs { get; set; }

// ==== PRESIÓN ARTERIAL ====
public bool presionArterial { get; set; }
public string? presionTipo { get; set; }  // "hipertension" o "hipotension"
public string? presionRangoActual { get; set; }  // Ej: "120/80"
public bool? presionControlado { get; set; }  // true/false
public string? presionControlDescripcion { get; set; }  // Cómo está controlado
```

### 3. **Backend - Repositorio**

#### 📄 Archivo: `Repositories/IAntecedeneMedicoRepo.cs`

- ✅ Actualizado `CreateAsync` para incluir nuevos campos
- ✅ Actualizado `UpdateAsync` para incluir nuevos campos

---

## 🔧 Pasos para Aplicar los Cambios

### **Paso 1: Ejecutar la Migración SQL**

```bash
sqlcmd -S tu_servidor -d BD_Odontologia -i "Migrations/006_Update_Antecedente_Medico_Fields.sql"
```

O ejecuta manualmente desde SSMS:
1. Abre `Migrations/006_Update_Antecedente_Medico_Fields.sql`
2. Ejecútalo en tu base de datos

### **Paso 2: Actualizar el Stored Procedure**

⚠️ **IMPORTANTE**: Necesitas actualizar manualmente el stored procedure `sp_crud_antecedente_medico` para que use los nuevos campos.

Busca en tu base de datos el SP y reemplaza:
- `@diabetesPre` → `@diabetes_valor_preprandial`
- `@diabetesPreMedicion` → (eliminar)
- `@diabetesPost` → `@diabetes_valor_postprandial`
- `@diabetesPostMedicion` → (eliminar)
- `@diabetesObs` → `@diabetes_obs`
- `@presion_arterial_medicion` → `@presion_rango_actual`
- `@presion_arterial_obs` → `@presion_control_descripcion`

Y agregar:
- `@presion_tipo`
- `@presion_controlado`

### **Paso 3: Compilar y Reiniciar el Backend**

```bash
# Detén dotnet run (Ctrl+C)
dotnet build
dotnet run
```

---

## 🎨 Implementación en el Frontend

### **Estructura del Formulario**

```html
<!-- Pregunta principal -->
<div class="form-group">
  <label>¿Padece enfermedades sistémicas?</label>
  <input type="radio" name="enfSistemicas" value="true" /> Sí
  <input type="radio" name="enfSistemicas" value="false" /> No
</div>

<!-- Si selecciona SÍ, mostrar opciones -->
<div *ngIf="enfSistemicas === true">
  
  <!-- DIABETES -->
  <div class="form-group">
    <input type="checkbox" name="diabetes" [(ngModel)]="diabetes" />
    <label>Diabetes</label>
  </div>

  <div *ngIf="diabetes" class="diabetes-details">
    <div class="form-group">
      <label>Valor Preprandial (en ayunas)</label>
      <input type="number" step="0.01" name="diabetesValorPreprandial" 
             [(ngModel)]="diabetesValorPreprandial" />
      <small>Valor de referencia: 70-130 mg/dl, normal <100 mg/dl</small>
    </div>

    <div class="form-group">
      <label>Valor Postprandial (1-2 hrs después de comer)</label>
      <input type="number" step="0.01" name="diabetesValorPostprandial" 
             [(ngModel)]="diabetesValorPostprandial" />
      <small>Valor de referencia: <180 mg/dl, normal <130 mg/dl</small>
    </div>

    <div class="form-group">
      <label>Observaciones</label>
      <textarea name="diabetesObs" [(ngModel)]="diabetesObs"></textarea>
    </div>
  </div>

  <!-- PRESIÓN ARTERIAL -->
  <div class="form-group">
    <input type="checkbox" name="presionArterial" [(ngModel)]="presionArterial" />
    <label>Presión Arterial</label>
  </div>

  <div *ngIf="presionArterial" class="presion-details">
    <div class="form-group">
      <label>Tipo</label>
      <input type="radio" name="presionTipo" value="hipertension" 
             [(ngModel)]="presionTipo" /> Hipertensión
      <input type="radio" name="presionTipo" value="hipotension" 
             [(ngModel)]="presionTipo" /> Hipotensión
    </div>

    <div class="form-group">
      <label>Rango de presión actual</label>
      <input type="text" name="presionRangoActual" 
             placeholder="Ej: 120/80" [(ngModel)]="presionRangoActual" />
    </div>

    <div class="form-group">
      <label>Estado de control</label>
      <input type="radio" name="presionControlado" [value]="true" 
             [(ngModel)]="presionControlado" /> Controlado
      <input type="radio" name="presionControlado" [value]="false" 
             [(ngModel)]="presionControlado" /> No controlado
    </div>

    <div *ngIf="presionControlado === true" class="form-group">
      <label>Describa cómo está controlado</label>
      <textarea name="presionControlDescripcion" 
                [(ngModel)]="presionControlDescripcion"></textarea>
    </div>
  </div>

</div>
```

### **Ejemplo de Objeto TypeScript**

```typescript
export interface AntecedenteMedico {
  enfSistemicas: boolean;
  enfSistemicasDesc?: string;
  
  // Diabetes
  diabetes: boolean;
  diabetesValorPreprandial?: number;
  diabetesValorPostprandial?: number;
  diabetesObs?: string;
  
  // Presión Arterial
  presionArterial: boolean;
  presionTipo?: 'hipertension' | 'hipotension';
  presionRangoActual?: string;
  presionControlado?: boolean;
  presionControlDescripcion?: string;
  
  // Otros campos...
}
```

### **Ejemplo de Envío al Backend**

```typescript
const antecedentes: AntecedenteMedico = {
  pacienteId: 123,
  enfSistemicas: true,
  
  // Diabetes
  diabetes: true,
  diabetesValorPreprandial: 95.5,
  diabetesValorPostprandial: 140.2,
  diabetesObs: "Controlada con metformina",
  
  // Presión Arterial
  presionArterial: true,
  presionTipo: "hipertension",
  presionRangoActual: "140/90",
  presionControlado: true,
  presionControlDescripcion: "Controlada con Losartán 50mg diario",
  
  // ... otros campos
};

const response = await fetch(`${API_URL}/api/antecedente-medico`, {
  method: 'POST',
  headers: {
    'Content-Type': 'application/json',
    'Authorization': `Bearer ${token}`
  },
  body: JSON.stringify(antecedentes)
});
```

---

## 📊 Valores de Referencia

### **Diabetes**

| Medición | Valor Normal | Valor de Referencia |
|----------|--------------|---------------------|
| Preprandial (ayunas) | <100 mg/dl | 70-130 mg/dl |
| Postprandial (1-2 hrs) | <130 mg/dl | <180 mg/dl |

### **Presión Arterial**

| Categoría | Sistólica (mmHg) | Diastólica (mmHg) |
|-----------|------------------|-------------------|
| Normal | <120 | <80 |
| Elevada | 120-129 | <80 |
| Hipertensión Etapa 1 | 130-139 | 80-89 |
| Hipertensión Etapa 2 | ≥140 | ≥90 |
| Hipotensión | <90 | <60 |

---

## 🎯 Flujo de Usuario

1. Usuario marca "Sí" en "¿Padece enfermedades sistémicas?"
2. Se despliegan opciones de enfermedades comunes (Diabetes, Presión Arterial, etc.)
3. Si selecciona **Diabetes**:
   - Aparecen campos para valor preprandial y postprandial
   - Puede agregar observaciones
4. Si selecciona **Presión Arterial**:
   - Selecciona tipo (Hipertensión o Hipotensión)
   - Ingresa rango actual (ej: "120/80")
   - Indica si está controlado
   - Si está controlado, describe cómo

---

## 📝 Archivos Modificados

### Nuevos Archivos
- `Migrations/006_Update_Antecedente_Medico_Fields.sql`

### Archivos Modificados
- `DTOs/Antecedentes Medicos/AntecedenteMedicoRequest.cs`
- `Repositories/IAntecedeneMedicoRepo.cs`

### Pendiente
- Actualizar `sp_crud_antecedente_medico` (stored procedure)

---

## ⚠️ Notas Importantes

1. **Cambio de Tipo de Dato**: Los valores de diabetes ahora son `DECIMAL(5,2)` en lugar de `VARCHAR`, lo que permite validaciones numéricas y cálculos.

2. **Presión Arterial**: Se separó en campos específicos para mejor estructuración de datos.

3. **Compatibilidad**: Los campos antiguos serán eliminados. Asegúrate de migrar datos existentes si es necesario.

4. **Validaciones Frontend**: Implementa validaciones para:
   - Valores de diabetes dentro de rangos razonables (0-600 mg/dl)
   - Formato de presión arterial (###/###)
   - Campos requeridos cuando se selecciona una enfermedad

---

¡Implementación completada! 🎉
