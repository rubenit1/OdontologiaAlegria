using System.Data;
using Dapper;
using DTOs.WaPlantilla;

public class WaPlantillaRepo : IWaPlantillaRepo
{
    private readonly IDbConnection _db;
    public WaPlantillaRepo(IDbConnection db) { _db = db; }

    public async Task<WaPlantilla?> GetByClaveAsync(string clave)
    {
        var p = new DynamicParameters();
        p.Add("@opcion", "G");
        p.Add("@clave", clave);
        var rows = await _db.QueryAsync<WaPlantilla>("sp_crud_whatsapp_plantilla", p, commandType: CommandType.StoredProcedure);
        return rows.FirstOrDefault();
    }
}
