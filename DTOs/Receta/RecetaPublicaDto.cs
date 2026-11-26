namespace DTOs.Receta;

// Verificación PÚBLICA (farmacias, sin sesión). Solo lo que la pantalla pública
// necesita: nada de datos de contacto, ids internos ni auditoría (P11c, S-052).
// Se llena campo por campo desde RecetaDto: un campo nuevo de RecetaDto nunca
// se filtra aquí sin que alguien lo agregue a propósito.
public class VerificacionPublicaDto
{
    public bool Encontrada { get; set; }
    public bool Verificable { get; set; }   // false = receta previa sin hash
    public bool Integra { get; set; }        // true = el contenido no fue alterado
    public bool Anulada { get; set; }
    public RecetaPublicaDto? Receta { get; set; }
}

public class RecetaPublicaDto
{
    public string PacienteNombre { get; set; } = "";
    public string OdontologoNombre { get; set; } = "";
    public string? OdontologoMatricula { get; set; }
    public DateTime Fecha { get; set; }
    public string? Diagnostico { get; set; }
    public string Estado { get; set; } = "";
    public List<RecetaItemPublicoDto> Items { get; set; } = new();
}

public class RecetaItemPublicoDto
{
    public string NombreMedicamento { get; set; } = "";
    public string Dosis { get; set; } = "";
    public string Frecuencia { get; set; } = "";
    public string Duracion { get; set; } = "";
    public string? Instrucciones { get; set; }
    public int Orden { get; set; }
}

// POST /api/receta/verificar-publico. Anulables a propósito: con Nullable activado,
// un string no anulable haría que [ApiController] respondiera su 400 estándar.
public class VerificarPublicoDto
{
    public string? Codigo { get; set; }
    public string? Dpi { get; set; }
}
