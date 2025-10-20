using Dapper;
using DTOs.PlantillasWatsapp;
using System.Data;

public class CitaWhatsappRepo : ICitaWhatsappRepo
{
    private readonly IDbConnection _db;
    public CitaWhatsappRepo(IDbConnection db) { _db = db; }

    public Task<CitaWhatsAppDto?> GetDtoAsync(int citaId) =>
        _db.QueryFirstOrDefaultAsync<CitaWhatsAppDto>(
            "sp_cita_whatsapp_dto",
            new { cita_id = citaId },
            commandType: CommandType.StoredProcedure
        );
}
