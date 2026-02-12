# 📞 Implementación de Múltiples Teléfonos para Pacientes

## 📋 Resumen de Cambios

Se ha implementado la funcionalidad para agregar **tres números de teléfono** a los pacientes:
1. **Teléfono Principal** (campo existente: `telefono`)
2. **Teléfono Secundario** (nuevo campo: `telefono_secundario`)
3. **Teléfono Terciario** (nuevo campo: `telefono_terciario`)

---

## ✅ Cambios Realizados

### 1. **Base de Datos**

#### 📄 Archivo: `Migrations/001_Add_Multiple_Phones_To_Paciente.sql`
- ✅ Agrega columnas `telefono_secundario` y `telefono_terciario` a la tabla `paciente`
- ✅ Ambas columnas son de tipo `VARCHAR(20)` y permiten valores `NULL`

#### 📄 Archivo: `Migrations/002_Update_SP_CRUD_Paciente_Multiple_Phones.sql`
- ✅ Actualiza el stored procedure `sp_crud_paciente` para soportar los nuevos campos
- ✅ Incluye los nuevos parámetros en las operaciones CREATE, READ y UPDATE

### 2. **Backend - DTOs**

#### 📄 Archivo: `DTOs/Paciente/PacienteDto.cs`
```csharp
public string? Telefono { get; set; }
public string? TelefonoSecundario { get; set; }  // NUEVO
public string? TelefonoTerciario { get; set; }   // NUEVO
```

#### 📄 Archivo: `DTOs/Paciente/PacienteCreateDto.cs`
```csharp
public int Telefono { get; set; }
public string? TelefonoSecundario { get; set; }  // NUEVO
public string? TelefonoTerciario { get; set; }   // NUEVO
```

#### 📄 Archivo: `DTOs/Paciente/PacienteUpdateDto.cs`
```csharp
public int Telefono { get; set; }
public string? TelefonoSecundario { get; set; }  // NUEVO
public string? TelefonoTerciario { get; set; }   // NUEVO
```

### 3. **Backend - Repositorio**

#### 📄 Archivo: `Repositories/PacienteRepo.cs`
- ✅ Actualizado método `CrearAsync` para incluir `telefono_secundario` y `telefono_terciario`
- ✅ Actualizado método `ActualizarAsync` para incluir `telefono_secundario` y `telefono_terciario`

---

## 🔧 Pasos para Aplicar los Cambios

### **Paso 1: Ejecutar las Migraciones SQL**

Ejecuta los siguientes archivos SQL en tu base de datos **en orden**:

```bash
# 1. Agregar las columnas a la tabla paciente
sqlcmd -S tu_servidor -d BD_Odontologia -i "Migrations/001_Add_Multiple_Phones_To_Paciente.sql"

# 2. Actualizar el stored procedure
sqlcmd -S tu_servidor -d BD_Odontologia -i "Migrations/002_Update_SP_CRUD_Paciente_Multiple_Phones.sql"
```

O ejecuta manualmente desde SQL Server Management Studio (SSMS):
1. Abre `Migrations/001_Add_Multiple_Phones_To_Paciente.sql` y ejecútalo
2. Abre `Migrations/002_Update_SP_CRUD_Paciente_Multiple_Phones.sql` y ejecútalo

### **Paso 2: Compilar el Backend**

```bash
dotnet build
```

### **Paso 3: Reiniciar la Aplicación**

Si `dotnet run` está corriendo, deténlo (Ctrl+C) y vuelve a iniciarlo:

```bash
dotnet run
```

---

## 📊 Estructura de la Base de Datos

### Tabla `paciente` - Nuevas Columnas

| Columna | Tipo | Nullable | Descripción |
|---------|------|----------|-------------|
| `telefono` | `INT` | ✅ | Teléfono principal (existente) |
| `telefono_secundario` | `VARCHAR(20)` | ✅ | Teléfono secundario (NUEVO) |
| `telefono_terciario` | `VARCHAR(20)` | ✅ | Teléfono terciario (NUEVO) |

---

## 🎯 Uso desde el Frontend

### Ejemplo de Creación de Paciente

```typescript
const nuevoPaciente = {
  nombre: "Juan",
  apellido: "Pérez",
  telefono: 12345678,              // Teléfono principal
  telefonoSecundario: "87654321",  // Teléfono secundario (opcional)
  telefonoTerciario: "55555555",   // Teléfono terciario (opcional)
  // ... otros campos
};

const response = await fetch(`${API_URL}/api/paciente`, {
  method: 'POST',
  headers: {
    'Content-Type': 'application/json',
    'Authorization': `Bearer ${token}`
  },
  body: JSON.stringify(nuevoPaciente)
});
```

### Ejemplo de Actualización de Paciente

```typescript
const actualizarPaciente = {
  nombre: "Juan",
  apellido: "Pérez",
  telefono: 12345678,
  telefonoSecundario: "99999999",  // Actualizar teléfono secundario
  telefonoTerciario: null,         // Eliminar teléfono terciario
  // ... otros campos
};

const response = await fetch(`${API_URL}/api/paciente/${pacienteId}`, {
  method: 'PUT',
  headers: {
    'Content-Type': 'application/json',
    'Authorization': `Bearer ${token}`
  },
  body: JSON.stringify(actualizarPaciente)
});
```

### Ejemplo de Lectura de Paciente

```typescript
const response = await fetch(`${API_URL}/api/paciente/${pacienteId}`, {
  headers: {
    'Authorization': `Bearer ${token}`
  }
});

const paciente = await response.json();
console.log(paciente.telefono);           // Teléfono principal
console.log(paciente.telefonoSecundario); // Teléfono secundario
console.log(paciente.telefonoTerciario);  // Teléfono terciario
```

---

## 🎨 Sugerencias para el Frontend

### Formulario de Paciente

Puedes agregar campos adicionales en tu formulario de paciente:

```html
<div class="form-group">
  <label>Teléfono Principal *</label>
  <input type="tel" name="telefono" required />
</div>

<div class="form-group">
  <label>Teléfono Secundario</label>
  <input type="tel" name="telefonoSecundario" />
</div>

<div class="form-group">
  <label>Teléfono Terciario</label>
  <input type="tel" name="telefonoTerciario" />
</div>
```

---

## ⚠️ Notas Importantes

1. **Teléfono Principal** sigue siendo de tipo `INT` en la base de datos (campo existente)
2. **Teléfonos Secundario y Terciario** son de tipo `VARCHAR(20)` para mayor flexibilidad
3. Todos los teléfonos son **opcionales** (nullable)
4. El stored procedure maneja correctamente valores `NULL` para los nuevos campos

---

## 🐛 Solución de Problemas

### Error: "Invalid column name 'telefono_secundario'"
**Solución:** Asegúrate de haber ejecutado el script `001_Add_Multiple_Phones_To_Paciente.sql`

### Error: "Could not find stored procedure 'sp_crud_paciente'"
**Solución:** Ejecuta el script `002_Update_SP_CRUD_Paciente_Multiple_Phones.sql`

### Error de compilación en el backend
**Solución:** Ejecuta `dotnet clean` y luego `dotnet build`

---

## ✨ Próximos Pasos Recomendados

1. **Actualizar el Frontend** para incluir los campos de teléfono secundario y terciario
2. **Validar los números de teléfono** en el frontend (formato, longitud, etc.)
3. **Agregar iconos** para distinguir visualmente los diferentes teléfonos
4. **Implementar click-to-call** si es necesario

---

## 📝 Archivos Modificados

### Nuevos Archivos
- `Migrations/001_Add_Multiple_Phones_To_Paciente.sql`
- `Migrations/002_Update_SP_CRUD_Paciente_Multiple_Phones.sql`

### Archivos Modificados
- `DTOs/Paciente/PacienteDto.cs`
- `DTOs/Paciente/PacienteCreateDto.cs`
- `DTOs/Paciente/PacienteUpdateDto.cs`
- `Repositories/PacienteRepo.cs`

---

¡Implementación completada! 🎉
