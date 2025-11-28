namespace DTOs.Catalogo;

public sealed class CategoriaCreateDto
{
    public string Nombre { get; set; } = string.Empty;
    public string? Descripcion { get; set; }
}