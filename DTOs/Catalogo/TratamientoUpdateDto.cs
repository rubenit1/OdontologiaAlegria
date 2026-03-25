namespace DTOs.Catalogo;

public sealed class TratamientoUpdateDto
{
    public int CategoriaId { get; set; }
    public string Nombre { get; set; } = string.Empty;
    public string? Descripcion { get; set; }
    public decimal Precio { get; set; }
    public int UsuarioId { get; set; } // Auditoría modificación
}