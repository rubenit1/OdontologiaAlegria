using DTOs.PlantillasWatsapp;

public interface ICitaWhatsappRepo
{
    Task<CitaWhatsAppDto?> GetDtoAsync(int citaId);
}
