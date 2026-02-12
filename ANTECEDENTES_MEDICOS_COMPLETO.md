# 🏥 Implementación Completa de Antecedentes Médicos

## 📋 Resumen General

Se ha implementado un sistema completo de antecedentes médicos con campos detallados para:
- ✅ Enfermedades sistémicas (Diabetes, Presión Arterial, etc.)
- ✅ Dolor de cabeza con regiones específicas y frecuencia
- ✅ Otros padecimientos (cáncer, enfermedades autoinmunes, etc.)
- ✅ Alergias, embarazo, hábitos, y más

---

## 🔧 Orden de Ejecución de Scripts SQL

Ejecuta los scripts en este orden:

```bash
# 1. Estandarizar nombres de columnas (IMPORTANTE: ejecutar primero)
sqlcmd -S tu_servidor -d BD_Odontologia -i "Migrations/005_Estandarizar_Nombres_Columnas.sql"

# 2. Agregar columnas de diabetes y presión arterial
sqlcmd -S tu_servidor -d BD_Odontologia -i "Migrations/006_Update_Antecedente_Medico_Fields.sql"

# 3. Agregar columnas de dolor de cabeza y otros padecimientos
sqlcmd -S tu_servidor -d BD_Odontologia -i "Migrations/008_Add_Dolor_Cabeza_Otros_Fields.sql"

# 4. Actualizar el stored procedure completo
sqlcmd -S tu_servidor -d BD_Odontologia -i "Migrations/009_SP_CRUD_Antecedente_Medico_FINAL.sql"
```

---

## 📊 Estructura de Campos

### **1. Enfermedades Sistémicas**
| Campo | Tipo | Descripción |
|-------|------|-------------|
| `enf_sistemicas` | BIT | ¿Padece enfermedades sistémicas? (Sí/No) |
| `enf_sistemicas_desc` | NVARCHAR(1000) | Descripción general |

### **2. Diabetes**
| Campo | Tipo | Descripción |
|-------|------|-------------|
| `diabetes` | BIT | ¿Padece diabetes? |
| `diabetes_valor_preprandial` | DECIMAL(5,2) | Valor en ayunas (70-130 mg/dl) |
| `diabetes_valor_postprandial` | DECIMAL(5,2) | Valor 1-2 hrs después de comer (<180 mg/dl) |
| `diabetes_obs` | NVARCHAR(500) | Observaciones |

### **3. Presión Arterial**
| Campo | Tipo | Descripción |
|-------|------|-------------|
| `presion_arterial` | BIT | ¿Padece problemas de presión? |
| `presion_tipo` | VARCHAR(20) | "hipertension" o "hipotension" |
| `presion_rango_actual` | VARCHAR(20) | Ej: "120/80" |
| `presion_controlado` | BIT | ¿Está controlado? |
| `presion_control_descripcion` | VARCHAR(500) | Cómo está controlado |

### **4. Otros Padecimientos Sistémicos**
| Campo | Tipo | Descripción |
|-------|------|-------------|
| `cardiopatias` | VARCHAR(300) | Descripción específica |
| `problemas_hepaticos_renales` | VARCHAR(300) | Descripción del estado |
| `alteraciones_sanguineas` | VARCHAR(300) | Anemia, trombocitopenia, etc. |
| `alteraciones_hormonales` | VARCHAR(300) | Hiper/hipotiroidismo, etc. |
| `osteoporosis` | VARCHAR(300) | Tiempo de evolución |
| `artitis_reumatismo` | VARCHAR(300) | Tiempo de evolución |
| `gastritis_reflujo_desc` | VARCHAR(300) | Estado actual |
| `problemas_nerviosos_desc` | VARCHAR(300) | Ansiedad, convulsiones, etc. |
| `asma_problemas_respiratorios_desc` | VARCHAR(300) | Asma, sinusitis crónica, etc. |
| `otros_padecimientos_desc` | VARCHAR(500) | Cáncer, autoinmunes, contagiosas, etc. |

### **5. Alergias**
| Campo | Tipo | Descripción |
|-------|------|-------------|
| `alergias` | BIT | ¿Tiene alergias? |
| `alergias_desc` | NVARCHAR(1000) | Descripción de alergias |

### **6. Embarazo**
| Campo | Tipo | Descripción |
|-------|------|-------------|
| `embarazada` | BIT | ¿Está embarazada o cree estarlo? |
| `embarazada_meses` | INT | Meses de embarazo |

### **7. Hábitos**
| Campo | Tipo | Descripción |
|-------|------|-------------|
| `habitos_fuma` | BIT | Fuma |
| `habitos_alcohol` | BIT | Bebe alcohol |
| `habitos_unas` | BIT | Se come las uñas |
| `habitos_rechina` | BIT | Aprieta/rechina dientes (bruxismo) |
| `habitos_sustancias` | BIT | Sustancias recreativas |
| `habitos_otro_desc` | NVARCHAR(500) | Muerde cosas duras (otros) |

### **8. Dolor de Cabeza**
| Campo | Tipo | Descripción |
|-------|------|-------------|
| `dolor_cabeza` | BIT | ¿Padece dolores de cabeza? |
| `dolor_cabeza_region_frontal` | BIT | Región frontal |
| `dolor_cabeza_region_temporal` | BIT | Región lateral (temporal) |
| `dolor_cabeza_region_occipital` | BIT | Región posterior (occipital) |
| `dolor_cabeza_frecuencia` | VARCHAR(100) | Ej: "1 vez a la semana", "al mes", "cada 6 meses" |

### **9. Dolor de Oído**
| Campo | Tipo | Descripción |
|-------|------|-------------|
| `dolor_oido` | BIT | ¿Padece dolor de oído o síntomas? |
| `dolor_oido_desc` | NVARCHAR(500) | Zumbidos, pérdida de audición, oído tapado |

### **10. Dolor de Cuello**
| Campo | Tipo | Descripción |
|-------|------|-------------|
| `dolor_cuello` | BIT | ¿Padece dolores de cuello? |
| `dolor_cuello_desc` | NVARCHAR(500) | Descripción |

---

## 🎨 Ejemplo de Formulario Frontend

```html
<!-- ENFERMEDADES SISTÉMICAS -->
<div class="form-group">
  <label>¿Padece enfermedades sistémicas?</label>
  <input type="radio" name="enfSistemicas" [(ngModel)]="enfSistemicas" [value]="true" /> Sí
  <input type="radio" name="enfSistemicas" [(ngModel)]="enfSistemicas" [value]="false" /> No
</div>

<div *ngIf="enfSistemicas">
  
  <!-- DIABETES -->
  <div class="form-group">
    <input type="checkbox" [(ngModel)]="diabetes" /> Diabetes
  </div>
  <div *ngIf="diabetes" class="ml-4">
    <div class="form-group">
      <label>Valor Preprandial (en ayunas)</label>
      <input type="number" step="0.01" [(ngModel)]="diabetesValorPreprandial" />
      <small>Valor de referencia: 70-130 mg/dl, normal <100 mg/dl</small>
    </div>
    <div class="form-group">
      <label>Valor Postprandial (1-2 hrs después de comer)</label>
      <input type="number" step="0.01" [(ngModel)]="diabetesValorPostprandial" />
      <small>Valor de referencia: <180 mg/dl, normal <130 mg/dl</small>
    </div>
  </div>

  <!-- PRESIÓN ARTERIAL -->
  <div class="form-group">
    <input type="checkbox" [(ngModel)]="presionArterial" /> Presión Arterial
  </div>
  <div *ngIf="presionArterial" class="ml-4">
    <div class="form-group">
      <input type="radio" name="presionTipo" value="hipertension" [(ngModel)]="presionTipo" /> Hipertensión
      <input type="radio" name="presionTipo" value="hipotension" [(ngModel)]="presionTipo" /> Hipotensión
    </div>
    <div class="form-group">
      <label>Rango de presión actual</label>
      <input type="text" placeholder="Ej: 120/80" [(ngModel)]="presionRangoActual" />
    </div>
    <div class="form-group">
      <input type="radio" name="presionControlado" [value]="true" [(ngModel)]="presionControlado" /> Controlado
      <input type="radio" name="presionControlado" [value]="false" [(ngModel)]="presionControlado" /> No controlado
    </div>
    <div *ngIf="presionControlado" class="form-group">
      <label>Describa cómo está controlado</label>
      <textarea [(ngModel)]="presionControlDescripcion"></textarea>
    </div>
  </div>

  <!-- CARDIOPATÍAS -->
  <div class="form-group">
    <label>Cardiopatías (describa específicamente)</label>
    <textarea [(ngModel)]="cardiopatias"></textarea>
  </div>

  <!-- PROBLEMAS HEPÁTICOS O RENALES -->
  <div class="form-group">
    <label>Problemas hepáticos o renales (describa estado)</label>
    <textarea [(ngModel)]="problemasHepaticosRenales"></textarea>
  </div>

  <!-- ALTERACIONES SANGUÍNEAS -->
  <div class="form-group">
    <label>Alteraciones sanguíneas (anemia, trombocitopenia, leucopenia, etc.)</label>
    <textarea [(ngModel)]="alteracionesSanguineas"></textarea>
  </div>

  <!-- ALTERACIONES HORMONALES -->
  <div class="form-group">
    <label>Alteraciones Hormonales (ej. Hiper o hipotiroidismo)</label>
    <textarea [(ngModel)]="alteracionesHormonales"></textarea>
  </div>

  <!-- OSTEOPOROSIS -->
  <div class="form-group">
    <label>Osteoporosis (describa tiempo de evolución, etc.)</label>
    <textarea [(ngModel)]="osteoporosis"></textarea>
  </div>

  <!-- ARTRITIS O REUMATISMO -->
  <div class="form-group">
    <label>Artritis o reumatismo (describa tiempo de evolución, etc.)</label>
    <textarea [(ngModel)]="artitisReumatismo"></textarea>
  </div>

  <!-- GASTRITIS O REFLUJO -->
  <div class="form-group">
    <label>Gastritis o reflujo (describa estado actual)</label>
    <textarea [(ngModel)]="gastritisReflujoDesc"></textarea>
  </div>

  <!-- PROBLEMAS NERVIOSOS -->
  <div class="form-group">
    <label>Problemas nerviosos o neurológicos (Ansiedad, convulsiones, desmayos, etc.)</label>
    <textarea [(ngModel)]="problemasNerviososDesc"></textarea>
  </div>

  <!-- ASMA -->
  <div class="form-group">
    <label>Asma, problemas respiratorios o sinusitis crónica</label>
    <textarea [(ngModel)]="asmaProblemasRespiratoriosDesc"></textarea>
  </div>

  <!-- OTROS -->
  <div class="form-group">
    <label>Otro (cáncer, enfermedades autoinmunes, contagiosas, etc.)</label>
    <textarea [(ngModel)]="otrosPadecimientosDesc"></textarea>
  </div>

</div>

<!-- ALERGIAS -->
<div class="form-group">
  <label>¿Tiene alergias?</label>
  <input type="radio" name="alergias" [(ngModel)]="alergias" [value]="true" /> Sí
  <input type="radio" name="alergias" [(ngModel)]="alergias" [value]="false" /> No
</div>
<div *ngIf="alergias" class="form-group">
  <label>Describa las alergias</label>
  <textarea [(ngModel)]="alergiasDesc"></textarea>
</div>

<!-- EMBARAZO -->
<div class="form-group">
  <label>¿Está embarazada o cree estarlo?</label>
  <input type="radio" name="embarazada" [(ngModel)]="embarazada" [value]="true" /> Sí
  <input type="radio" name="embarazada" [(ngModel)]="embarazada" [value]="false" /> No
</div>
<div *ngIf="embarazada" class="form-group">
  <label>Meses de embarazo</label>
  <input type="number" [(ngModel)]="embarazadaMeses" />
</div>

<!-- HÁBITOS -->
<div class="form-group">
  <label>Hábitos (seleccione los que apliquen)</label>
  <div>
    <input type="checkbox" [(ngModel)]="habitosFuma" /> Fuma
  </div>
  <div>
    <input type="checkbox" [(ngModel)]="habitosAlcohol" /> Bebe alcohol
  </div>
  <div>
    <input type="checkbox" [(ngModel)]="habitosUnas" /> Se come las uñas
  </div>
  <div>
    <input type="checkbox" [(ngModel)]="habitosRechina" /> Aprieta/rechina dientes (bruxismo)
  </div>
  <div>
    <input type="checkbox" [(ngModel)]="habitosSustancias" /> Sustancias recreativas
  </div>
  <div class="form-group">
    <label>Otros (muerde cosas duras, etc.)</label>
    <textarea [(ngModel)]="habitosOtroDesc"></textarea>
  </div>
</div>

<!-- DOLOR DE CABEZA -->
<div class="form-group">
  <label>¿Padece dolores de cabeza?</label>
  <input type="radio" name="dolorCabeza" [(ngModel)]="dolorCabeza" [value]="true" /> Sí
  <input type="radio" name="dolorCabeza" [(ngModel)]="dolorCabeza" [value]="false" /> No
</div>
<div *ngIf="dolorCabeza">
  <div class="form-group">
    <label>Regiones (puede seleccionar varias)</label>
    <div>
      <input type="checkbox" [(ngModel)]="dolorCabezaRegionFrontal" /> Región frontal
    </div>
    <div>
      <input type="checkbox" [(ngModel)]="dolorCabezaRegionTemporal" /> Región lateral (temporal)
    </div>
    <div>
      <input type="checkbox" [(ngModel)]="dolorCabezaRegionOccipital" /> Región posterior (occipital)
    </div>
  </div>
  <div class="form-group">
    <label>Frecuencia</label>
    <input type="text" placeholder="Ej: 1 vez a la semana, al mes, cada 6 meses" 
           [(ngModel)]="dolorCabezaFrecuencia" />
  </div>
</div>

<!-- DOLOR DE OÍDO -->
<div class="form-group">
  <label>¿Padece dolor de oído o tiene algún síntoma en el área?</label>
  <input type="radio" name="dolorOido" [(ngModel)]="dolorOido" [value]="true" /> Sí
  <input type="radio" name="dolorOido" [(ngModel)]="dolorOido" [value]="false" /> No
</div>
<div *ngIf="dolorOido" class="form-group">
  <label>Describa (zumbidos, pérdida de audición, sensación de oído tapado)</label>
  <textarea [(ngModel)]="dolorOidoDesc"></textarea>
</div>

<!-- DOLOR DE CUELLO -->
<div class="form-group">
  <label>¿Padece dolores de cuello?</label>
  <input type="radio" name="dolorCuello" [(ngModel)]="dolorCuello" [value]="true" /> Sí
  <input type="radio" name="dolorCuello" [(ngModel)]="dolorCuello" [value]="false" /> No
</div>
<div *ngIf="dolorCuello" class="form-group">
  <label>Descripción</label>
  <textarea [(ngModel)]="dolorCuelloDesc"></textarea>
</div>
```

---

## 📝 Archivos Modificados

### Nuevos Archivos
- `Migrations/006_Update_Antecedente_Medico_Fields.sql`
- `Migrations/008_Add_Dolor_Cabeza_Otros_Fields.sql`
- `Migrations/009_SP_CRUD_Antecedente_Medico_FINAL.sql`

### Archivos Modificados
- `DTOs/Antecedentes Medicos/AntecedenteMedicoRequest.cs`
- `Repositories/IAntecedeneMedicoRepo.cs`

---

## ✅ Siguiente Paso

1. **Ejecuta los 3 scripts SQL en orden**
2. **Reinicia la aplicación** (`dotnet run`)
3. **Actualiza el frontend** con los campos del formulario

¡Implementación completada! 🎉
