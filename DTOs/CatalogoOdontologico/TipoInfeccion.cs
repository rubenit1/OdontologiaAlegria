namespace DTOs.CatalogoOdontologico;

public sealed class TipoInfeccion
{
    public int Id { get; set; }
    public string Nombre { get; set; } = string.Empty;
    public bool Estado { get; set; }
}