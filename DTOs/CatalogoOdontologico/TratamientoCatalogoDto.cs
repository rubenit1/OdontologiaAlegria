namespace DTOs.CatalogoOdontologico;

public sealed class TratamientoCatalogoDto
{
    public int Id { get; set; }
    public string Nombre { get; set; } = string.Empty;
    public string? Descripcion { get; set; }
    public bool AplicaPiezaEspecifica { get; set; }
    public bool Estado { get; set; }
}