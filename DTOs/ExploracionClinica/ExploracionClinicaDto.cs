namespace DTOs.ExploracionClinica;

public sealed class ExploracionClinicaDto
{
    public int Id { get; set; }
    public int CitaId { get; set; }
    public int PacienteId { get; set; }
    public string PacienteNombre { get; set; } = string.Empty;
    public DateTime Fecha { get; set; }
    public DateTime FechaCita { get; set; }

    // Evaluación extraoral
    public string? PalpacionTemporalesMaseteros { get; set; }
    public string? PalpacionAtm { get; set; }
    public string? PalpacionCervicales { get; set; }

    // Evaluación intraoral
    public string? GuiaCaninaDerecha { get; set; }
    public string? GuiaCaninaIzquierda { get; set; }
    public string? GuiaAnterior { get; set; }
    public int? TipoMordidaId { get; set; }
    public string? TipoMordidaNombre { get; set; }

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

    public int CreadoPorUsuarioId { get; set; }
    public string CreadoPorUsuarioNombre { get; set; } = string.Empty;
    public DateTime FechaCreacion { get; set; }
    public bool Estado { get; set; }
}