using API_Proyecto_PrograV.Models;
using API_Proyecto_PrograV.Services;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace API_Proyecto_PrograV.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class AuthController : ControllerBase
    {
        private readonly UsuarioService _users;
        public AuthController(UsuarioService users) { _users = users; }

        [HttpPost("login")]
        public async Task<ActionResult<LoginResponse>> Login([FromBody] LoginRequest req)
        {
            var user = await _users.ObtenerPorCorreoAsync(req.Correo);
            if (user == null) return Unauthorized("Credenciales inválidas");

            var ok = req.Password == user.ClaveHash;

            // TODO: Generar JWT si lo deseas; por ahora devolvemos datos mínimos
            return Ok(new LoginResponse
            {
                Token = "pendiente_jwt",
                IdUsuario = user.IdUsuario,
                IdEmpleado = user.IdEmpleado,
                IdRol = user.IdRol,
                Correo = user.Correo
            });
        }
    }
}
