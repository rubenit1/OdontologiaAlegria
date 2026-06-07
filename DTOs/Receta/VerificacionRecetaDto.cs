namespace DTOs.Receta;

public class VerificacionRecetaDto
{
    public bool Encontrada { get; set; }
    public bool Verificable { get; set; }   // false = receta previa sin hash
    public bool Integra { get; set; }        // true = el contenido no fue alterado
    public bool Anulada { get; set; }
    public RecetaDto? Receta { get; set; }
}
