namespace DTOs.Antecedentes_Medicos;

public class AntecedenteMedicoRequest
{
    public int pacienteId { get; set; }

    public bool enfSistemicas { get; set; }
    public string? enfSistemicasDesc { get; set; }
    public string? medicamentosRegular { get; set; }
    public bool tratamientoBifosfonatos { get; set; }
    public string? tratamientoBifosfonatosDesc { get; set; }
    public bool alergias { get; set; }
    public string? alergiasDesc { get; set; }
    public bool? embarazada { get; set; }
    public int? embarazadaMeses { get; set; }
    public bool habitosFuma { get; set; }
    public bool habitosAlcohol { get; set; }
    public bool habitosUnas { get; set; }
    public bool habitosRechina { get; set; }
    public bool habitosSustancias { get; set; }
    public string? habitosOtroDesc { get; set; }
    public bool dolorCabeza { get; set; }
    public bool? dolorCabezaRegionFrontal { get; set; }
    public bool? dolorCabezaRegionTemporal { get; set; }
    public bool? dolorCabezaRegionOccipital { get; set; }
    public string? dolorCabezaFrecuencia { get; set; }
    public bool dolorOido { get; set; }
    public string? dolorOidoDesc { get; set; }
    public bool dolorCuello { get; set; }
    public string? dolorCuelloDesc { get; set; }

    // ==== DIABETES ====
    public bool diabetes { get; set; }
    public decimal? diabetesValorPreprandial { get; set; }  // Valor en ayunas (70-130 mg/dl normal)
    public decimal? diabetesValorPostprandial { get; set; } // Valor 1-2 hrs después de comer (<180 mg/dl normal)
    public string? diabetesObs { get; set; }

    // ==== PRESIÓN ARTERIAL ====
    public bool presionArterial { get; set; }
    public string? presionTipo { get; set; }  // "hipertension" o "hipotension"
    public string? presionRangoActual { get; set; }  // Ej: "120/80"
    public bool? presionControlado { get; set; }  // true = controlado, false = no controlado
    public string? presionControlDescripcion { get; set; }  // Cómo está controlado

    // ==== NUEVOS CAMPOS ====
    public string? cardiopatias { get; set; }
    public string? problemasHepaticosRenales { get; set; }
    public string? alteracionesSanguineas { get; set; }
    public string? alteracionesHormonales { get; set; }
    public string? osteoporosis { get; set; }
    public string? artitisReumatismo { get; set; }
    public string? gastritisReflujoDesc { get; set; }
    public string? problemasNerviososDesc { get; set; }
    public string? asmaProblemasRespiratoriosDesc { get; set; }
    public string? otrosPadecimientosDesc { get; set; }  // Cáncer, enfermedades autoinmunes, contagiosas, etc.
}

public class AntecedenteMedicoDto : AntecedenteMedicoRequest
{
    public int id { get; set; }
    public bool estado { get; set; }
}