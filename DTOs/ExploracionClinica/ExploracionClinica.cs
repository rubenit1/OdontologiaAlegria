namespace DTOs.ExploracionClinica;

public sealed class ExploracionClinica
{
    public int Id { get; set; }
    public int CitaId { get; set; }
    public int PacienteId { get; set; }
    public DateTime Fecha { get; set; }

    // Evaluación extraoral
    public string? PalpacionTemporalesMaseteros { get; set; }
    public string? PalpacionAtm { get; set; }
    public string? PalpacionCervicales { get; set; }

    // Evaluación intraoral
    public string? GuiaCaninaDerecha { get; set; }
    public string? GuiaCaninaIzquierda { get; set; }
    public string? GuiaAnterior { get; set; }
    public int? TipoMordidaId { get; set; }

    // Observaciones tejidos
    public string? TejidosBlandosHallazgo { get; set; }
    public string? TejidosBlandosObs { get; set; }
    public string? EnciasHallazgo { get; set; }
    public string? EnciasObs { get; set; }
    public string? LenguaHallazgo { get; set; }
    public string? LenguaObs { get; set; }
    public string? PaladarHallazgo { get; set; }
    public string? PaladarObs { get; set; }
    public string? PisoBocaHallazgo { get; set; }
    public string? PisoBocaObs { get; set; }

    // Clasificación
    public bool RequiereEscaneo { get; set; }
    public bool RequiereRehabilitacion { get; set; }
    public bool RequiereOrtodoncia { get; set; }
    public bool RequiereAteneo { get; set; }
    public string? EstudiosComplementarios { get; set; }

    // Auditoría
    public int CreadoPorUsuarioId { get; set; }
    public DateTime FechaCreacion { get; set; }
    public int? ModificadoPorUsuarioId { get; set; }
    public DateTime? FechaModificacion { get; set; }
    public bool Estado { get; set; }
}