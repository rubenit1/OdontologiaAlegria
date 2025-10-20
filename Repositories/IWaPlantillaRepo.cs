using DTOs.WaPlantilla;

public interface IWaPlantillaRepo
    {
    Task<WaPlantilla?> GetByClaveAsync(string clave);
    }
