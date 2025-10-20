namespace DTOs.WaPlantilla;

public class WaPlantilla

{
    public int id { get; set; }
    public string clave { get; set; } = "";
    public string nombre { get; set; } = "";
    public string contenido { get; set; } = "";
    public string? variables { get; set; }
    public string? categoria { get; set; }
    public bool estado { get; set; }
}
