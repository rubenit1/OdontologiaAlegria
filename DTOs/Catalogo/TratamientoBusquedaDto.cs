namespace DTOs.Catalogo;

public sealed class TratamientoBusquedaDto
{
    public int Id { get; set; }
    public string Nombre { get; set; } = string.Empty;
    public string CategoriaNombre { get; set; } = string.Empty;
    public decimal Precio1 { get; set; }
}