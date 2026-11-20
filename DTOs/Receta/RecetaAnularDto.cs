namespace DTOs.Receta;

// POST /api/receta/{id}/anular. Sin Data Annotations: la validación va en el
// controller para responder { mensaje } y no el 400 estándar de [ApiController].
public class RecetaAnularDto
{
    public string? Motivo { get; set; }
}
