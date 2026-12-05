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

    // Dolores asociados a la evaluación extraoral
    public bool DolorCabeza { get; set; }
    public string? DolorCabezaObs { get; set; }
    public bool DolorOidos { get; set; }
    public string? DolorOidosObs { get; set; }
    public bool DolorCuello { get; set; }
    public string? DolorCuelloObs { get; set; }
    public string? NotasExtraoral { get; set; }

    // Evaluación intraoral
    public string? GuiaCaninaDerecha { get; set; }
    public string? GuiaCaninaIzquierda { get; set; }
    public string? GuiaAnterior { get; set; }
    public int? TipoMordidaId { get; set; }
    public string? TipoMordidaNombre { get; set; }

    // Observaciones tejidos
    public bool TejidosBlandosHallazgo { get; set; }
    public string? TejidosBlandosObs { get; set; }
    public bool EnciasHallazgo { get; set; }
    public string? EnciasObs { get; set; }
    public bool LenguaHallazgo { get; set; }
    public string? LenguaObs { get; set; }
    public bool PaladarHallazgo { get; set; }
    public string? PaladarObs { get; set; }
    public bool PisoBocaHallazgo { get; set; }
    public string? PisoBocaObs { get; set; }

    // Clasificación
    public bool RequiereEscaneo { get; set; }
    public bool RequiereRehabilitacion { get; set; }
    public bool RequiereOrtodoncia { get; set; }
    public bool RequiereAteneo { get; set; }
    public bool RequiereRadiografiasComplementarias { get; set; }
    public bool RequiereOdontologiaGeneral { get; set; }
    public string? NotasPlan { get; set; }
    public string? EstudiosComplementarios { get; set; }

    // P19 (V10)
    public List<int> MordidaIds { get; set; } = new();
    public string? MordidaNotas { get; set; }
    public List<ExploracionEstudioDto> Estudios { get; set; } = new();
    public bool RequiereRmr { get; set; }
    public bool RequiereCirugiaMaxilofacial { get; set; }
    public bool RequiereArmonizacionOrofacial { get; set; }
    public string? EspecialidadesNotas { get; set; }

    public int CreadoPorUsuarioId { get; set; }
    public string CreadoPorUsuarioNombre { get; set; } = string.Empty;
    public DateTime FechaCreacion { get; set; }
    public bool Estado { get; set; }
}