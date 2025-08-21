using API_Proyecto_PrograV.Models;
using API_Proyecto_PrograV.Services;
using Microsoft.AspNetCore.Mvc;

namespace API_Proyecto_PrograV.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    
    public class PeticionController : ControllerBase
    {
        private readonly PeticionService _svc;
        public PeticionController(PeticionService svc) { _svc = svc; }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<PeticionModel>>> Get(
            [FromQuery] int? idEmpleado,
            [FromQuery] string? tipo,
            [FromQuery] byte? estado)
        {
            var data = await _svc.ObtenerPeticionesAsync(idEmpleado, tipo, estado);
            return Ok(data);
        }

        [HttpPost]
        public async Task<ActionResult> Create([FromBody] PeticionModel model)
        {
            var id = await _svc.InsertarPeticionAsync(model);
            return Created($"api/peticion/{id}", new { id });
        }

        [HttpPut("{id:int}/estado")]
        public async Task<ActionResult> CambiarEstado(int id, [FromQuery] byte estado)
        {
            var ok = await _svc.ActualizarEstadoPeticionAsync(id, estado);
            if (!ok) return NotFound("Petición no encontrada");
            return Ok("Estado actualizado");
        }
    }
}