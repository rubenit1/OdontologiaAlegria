using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Text.Json;

namespace AppOdontologia.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public sealed class PagosController : ControllerBase
    {
        private readonly RecurrenteClient _recurrente;
        private readonly ILogger<PagosController> _logger;

        public PagosController(RecurrenteClient recurrente, ILogger<PagosController> logger)
        {
            _recurrente = recurrente;
            _logger = logger;
        }

        public sealed record CrearPagoReq(
            decimal Monto,
            string Descripcion,
            string? SuccessUrl,
            string? CancelUrl
        );

        // POST: /api/pagos/checkout
        [HttpPost("checkout")]
        [Authorize] // si quieres que solo usuarios logueados puedan pagar
        public async Task<IActionResult> CrearCheckout([FromBody] CrearPagoReq req)
        {
            if (req.Monto <= 0)
                return BadRequest("El monto debe ser mayor que 0.");

            var successUrl = req.SuccessUrl ?? "https://clinicasalegria.vercel.app/pago-exitoso";
            var cancelUrl  = req.CancelUrl  ?? "https://clinicasalegria.vercel.app/pago-cancelado";

            var doc = await _recurrente.CreateCheckoutAsync(
                name: string.IsNullOrWhiteSpace(req.Descripcion)
                    ? "Pago de servicio odontológico"
                    : req.Descripcion,
                amount: req.Monto,
                currency: "GTQ",
                successUrl: successUrl,
                cancelUrl: cancelUrl
            );

            string? checkoutUrl = null;
            string? checkoutId  = null;

            if (doc.RootElement.TryGetProperty("checkout_url", out var cu))
                checkoutUrl = cu.GetString();
            if (doc.RootElement.TryGetProperty("url", out var u) && checkoutUrl is null)
                checkoutUrl = u.GetString();
            if (doc.RootElement.TryGetProperty("id", out var idProp))
                checkoutId = idProp.GetString();

            if (string.IsNullOrWhiteSpace(checkoutUrl))
            {
                _logger.LogError("No se recibió checkoutUrl desde Recurrente. Respuesta: {Raw}", doc.RootElement.ToString());
                return StatusCode(502, "No se pudo generar el enlace de pago.");
            }

            _logger.LogInformation("Checkout creado. Id={Id}, Url={Url}", checkoutId, checkoutUrl);

            return Ok(new
            {
                checkoutId,
                checkoutUrl
            });
        }
    }
}