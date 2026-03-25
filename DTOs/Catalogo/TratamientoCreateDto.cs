namespace DTOs.Catalogo;

public sealed class TratamientoCreateDto
{
    public int CategoriaId { get; set; }
    public string Nombre { get; set; } = string.Empty;
    public string? Descripcion { get; set; }
    public decimal Precio { get; set; }
    public int UsuarioId { get; set; } // Auditoría creación
}