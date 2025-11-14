namespace DTOs.Odontograma;

public sealed class OdontogramaCompletoCreateDto
{
    public int ExploracionId { get; set; }
    public int CreadoPorUsuarioId { get; set; }

    // Los 32 dientes
    public List<OdontogramaCreateDto> Dientes { get; set; } = new();
}