namespace DTOs.CatalogoOdontologico;

/// <summary>Catálogo de estudios complementarios (P19, V10). Sin precio: eso lo decide P8d.</summary>
public sealed class EstudioComplementarioDto
{
    public int Id { get; set; }
    public string Nombre { get; set; } = string.Empty;
    public int Orden { get; set; }
    public bool PermiteCantidad { get; set; }
}
