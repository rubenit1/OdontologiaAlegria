// Helpers/ControllerExtensions.cs
using Microsoft.AspNetCore.Mvc;

namespace API.Helpers
{
    public static class ControllerExtensions
    {
        public static int ObtenerUsuarioId(this ControllerBase controller)
        {
            var userIdClaim = controller.User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier);

            if (userIdClaim == null || !int.TryParse(userIdClaim.Value, out var userId))
                throw new UnauthorizedAccessException("Usuario no autenticado");

            return userId;
        }

        public static string ObtenerUsuarioNombre(this ControllerBase controller)
        {
            return controller.User.FindFirst(System.Security.Claims.ClaimTypes.Name)?.Value
                ?? throw new UnauthorizedAccessException("Usuario no autenticado");
        }

        public static string ObtenerRol(this ControllerBase controller)
        {
            return controller.User.FindFirst(System.Security.Claims.ClaimTypes.Role)?.Value
                ?? throw new UnauthorizedAccessException("Usuario no autenticado");
        }
    }
}