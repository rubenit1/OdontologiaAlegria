namespace DTOs.Odontograma;

public sealed class HallazgoCatalogoDto
{
    public int Id { get; set; }
    public string Nombre { get; set; } = string.Empty;
    public string? Categoria { get; set; }
}

public sealed class SuperficieCatalogoDto
{
    public int Id { get; set; }
    public string Nombre { get; set; } = string.Empty;
}
