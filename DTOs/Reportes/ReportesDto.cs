namespace DTOs.Reportes;

public class CitasMesDto
{
    public int Anio { get; set; }
    public int Mes { get; set; }
    public int Total { get; set; }
    public int Finalizadas { get; set; }
    public int Canceladas { get; set; }
    public int Pendientes { get; set; }
}

public class CancelacionOdontologoDto
{
    public int OdontologoId { get; set; }
    public string OdontologoNombre { get; set; } = "";
    public int TotalCitas { get; set; }
    public int Canceladas { get; set; }
    public decimal TasaCancelacion { get; set; }
}

public class MotivoFrecuenteDto
{
    public string Motivo { get; set; } = "";
    public int Total { get; set; }
}

public class PacientesNuevosMesDto
{
    public int Anio { get; set; }
    public int Mes { get; set; }
    public int PacientesNuevos { get; set; }
}
