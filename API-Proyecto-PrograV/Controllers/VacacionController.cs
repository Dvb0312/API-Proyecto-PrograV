using API_Proyecto_PrograV.Models;
using API_Proyecto_PrograV.Services;
using Microsoft.AspNetCore.Mvc;

namespace API_Proyecto_PrograV.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class VacacionController : ControllerBase
    {
        private readonly VacacionService _svc;
        public VacacionController(VacacionService svc) { _svc = svc; }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<VacacionModel>>> Get([FromQuery] int? idEmpleado)
        {
            var data = await _svc.ObtenerVacacionesAsync(idEmpleado);
            return Ok(data);
        }

        [HttpPost]
        public async Task<ActionResult> Create([FromBody] VacacionModel model)
        {
            var id = await _svc.InsertarVacacionAsync(model);
            return Created($"api/vacacion/{id}", new { id });
        }

        [HttpPut("{id:int}/estado")]
        public async Task<ActionResult> CambiarEstado(int id, [FromQuery] byte estado, [FromBody] string? observaciones)
        {
            var ok = await _svc.ActualizarEstadoVacacionAsync(id, estado, observaciones);
            if (!ok) return NotFound("Vacación no encontrada");
            return Ok("Estado actualizado");
        }
    }
}
