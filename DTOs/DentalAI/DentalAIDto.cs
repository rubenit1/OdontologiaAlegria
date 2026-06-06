namespace DTOs.DentalAI;

public class HallazgoDto
{
    public string Clase { get; set; } = "";
    public double Confianza { get; set; }
    public string Nivel { get; set; } = "";           // "alto" | "moderado"
    public BboxDto? Bbox { get; set; }
    public List<List<double>>? MascaraPoligono { get; set; }
}

public class BboxDto
{
    public int X1 { get; set; }
    public int Y1 { get; set; }
    public int X2 { get; set; }
    public int Y2 { get; set; }
}

public class SegmentacionUNetDto
{
    public string? Modelo { get; set; }
    public int DientesDetectados { get; set; }
    public string? Error { get; set; }
}

public class DentalAIResultDto
{
    public string Modelo { get; set; } = "";
    public int ClasesTotales { get; set; }
    public string TipoImagen { get; set; } = "";       // periapical | panoramica | no_radiografia | desconocido
    public bool Apto { get; set; }                      // si el modelo es adecuado para este tipo de imagen
    public List<HallazgoDto> Hallazgos { get; set; } = new();
    public int Total { get; set; }
    public double Umbral { get; set; }
    public string? Advertencia { get; set; }
    public SegmentacionUNetDto? Segmentacion { get; set; }
}
