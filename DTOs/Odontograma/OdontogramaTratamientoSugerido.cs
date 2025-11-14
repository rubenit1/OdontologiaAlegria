namespace DTOs.Odontograma;

public sealed class OdontogramaTratamientoSugerido
{
    public int Id { get; set; }
    public int OdontogramaId { get; set; }
    public int TratamientoCatalogoId { get; set; }
    public int Prioridad { get; set; }
    public string? Notas { get; set; }
    public bool Estado { get; set; }
}