namespace DTOs.HistoriaOdontologica;

public class HistoriaOdontologicaPacienteRequest
{
    public int pacienteId { get; set; }

    public DateTime? fechaVisitaOdontologo { get; set; }
    public string? experienciaOdontologicaAnt { get; set; }
    public bool? satisfechoCondientes { get; set; }
    public string? satisfechoCondientesDesc { get; set; }
    public bool? dolorMolestia { get; set; }
    public bool? sensibilidadDental { get; set; }
    public bool? sangranEncias { get; set; }
    public bool? malAliento { get; set; }
    public bool? cirugiaOral { get; set; }
    public bool? dienteFlojo { get; set; }
    public string? dienteFlojoDesc { get; set; }
    public bool? comidaEnDientes { get; set; }
    public bool? rechinanDientes { get; set; }
    public bool? respiraPorBoca { get; set; }
    public string? frecuenciaLavadoDientes { get; set; }
    public string? observaciones { get; set; }
    public string? motivoConsulta { get; set; }
}

public class HistoriaOdontologicaPacienteDto : HistoriaOdontologicaPacienteRequest
{
    public int id { get; set; }
}