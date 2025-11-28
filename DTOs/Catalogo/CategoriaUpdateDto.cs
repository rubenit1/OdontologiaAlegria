namespace DTOs.Catalogo;

public sealed class CategoriaUpdateDto
{
    public string Nombre { get; set; } = string.Empty;
    public string? Descripcion { get; set; }
    // El borrado lógico se maneja vía método Delete llamando a opción 'D'
}