namespace DTOs.CatalogoOdontologico;

public sealed class TipoRadiografia
{
    public int Id { get; set; }
    public string Nombre { get; set; } = string.Empty;
    public bool Estado { get; set; }
}