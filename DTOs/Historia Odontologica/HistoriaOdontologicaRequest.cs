namespace DTOs.Historia_Odontologica;

public class HistoriaOdontologicaRequest
{
    public int pacienteId { get; set; }
    public string? experienciaAnterior { get; set; } // Buena, Mala, Regular

    // Motivos de Consulta
    public bool motivoEmergencia { get; set; }
    public bool motivoConsultaGeneral { get; set; }
    public bool motivoImplantes { get; set; }
    public bool motivoRehabilitacion { get; set; }
    public bool motivoOrtodoncia { get; set; }
    public bool motivoCirugia { get; set; }
    public bool motivoEstetica { get; set; }
    public bool motivoOperatoria { get; set; }
    public bool motivoEndodoncia { get; set; }
    public bool motivoPeriodoncia { get; set; }
    public bool motivoLaser { get; set; }

    // Preguntas Clínicas
    public bool? satisfechoApariencia { get; set; }
    public string? satisfechoAparienciaDesc { get; set; }
    public bool? presentaDolor { get; set; }
    public bool? sensibilidadFrioCalorDulce { get; set; }
    public bool? sangradoEncias { get; set; }
    public bool? malSaborAliento { get; set; }
    public bool? dientesFlojosMovilidad { get; set; }
    public bool? comidaAtrapada { get; set; }
    public bool? aprietaRechinaDientes { get; set; }
    public bool? respiraNariz { get; set; }

    // Higiene y Obs
    public int? cepilladoDiario { get; set; }
    public bool? usaHiloDental { get; set; }
    public string? observaciones { get; set; }
}

public class HistoriaOdontologicaDto : HistoriaOdontologicaRequest
{
    public int id { get; set; }
    public bool estado { get; set; }
}
