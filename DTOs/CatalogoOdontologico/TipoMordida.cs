namespace DTOs.CatalogoOdontologico;

public sealed class TipoMordida
{
    public int Id { get; set; }
    public string Nombre { get; set; } = string.Empty;
    public bool Estado { get; set; }
}