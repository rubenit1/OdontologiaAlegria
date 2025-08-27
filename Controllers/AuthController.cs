using AppOdontologia.Models;
using AppOdontologia.Services;
using Microsoft.AspNetCore.Mvc;

namespace AppOdontologia.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class AuthController : ControllerBase
    {
        private readonly JwtService _jwtService;
        public AuthController(JwtService jwtService)
        {
            _jwtService = jwtService;
        }

        // Simulacion de ususarios
        private List<Usuario> usuarios = new List<Usuario>
        {
            new Usuario { Id = 1, UsuarioNombre = "Usuario1", Password = "password1" },
            new Usuario { Id = 2, UsuarioNombre = "Usuario2", Password = "password2" }
        };

        [HttpPost("login")]
        public IActionResult Login(LoginRequest request)
        {
            var usuario = usuarios
                .SingleOrDefault(u => u.UsuarioNombre == request.UsuarioNombre && u.Password == request.Password);
            if (usuario == null)
            {
                return Unauthorized("Credenciales inválidas");
            }
            var token = _jwtService.GenerarToken(usuario);
            return Ok(new { Token = token });
        }
    }
}
