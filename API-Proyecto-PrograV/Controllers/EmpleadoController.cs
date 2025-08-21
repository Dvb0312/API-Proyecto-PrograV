using Microsoft.AspNetCore.Mvc;
using API_Proyecto_PrograV.Models;
using API_Proyecto_PrograV.Services;

namespace API_Proyecto_PrograV.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class EmpleadoController : ControllerBase
    {
        private readonly EmpleadoService _svc;
        public EmpleadoController(EmpleadoService svc) { _svc = svc; }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<EmpleadoModel>>> Get()
        {
            var data = await _svc.ObtenerEmpleadosAsync();
            return Ok(data);
        }

        [HttpGet("{id:int}")]
        public async Task<ActionResult<EmpleadoModel>> GetById(int id)
        {
            var emp = await _svc.ObtenerEmpleadoPorIdAsync(id);
            if (emp == null) return NotFound("Empleado no encontrado");
            return Ok(emp);
        }

        [HttpPost]
        public async Task<ActionResult> Create([FromBody] EmpleadoModel model)
        {
            var id = await _svc.CrearEmpleadoAsync(model);
            return CreatedAtAction(nameof(GetById), new { id }, new { id });
        }

        [HttpPut("{id:int}")]
        public async Task<ActionResult> Update(int id, [FromBody] EmpleadoModel model)
        {
            var ok = await _svc.ActualizarEmpleadoAsync(id, model);
            if (!ok) return NotFound("Empleado no encontrado");
            return Ok("Empleado actualizado");
        }

        [HttpDelete("{id:int}")]
        public async Task<ActionResult> Delete(int id)
        {
            var ok = await _svc.EliminarEmpleadoAsync(id);
            if (!ok) return NotFound("Empleado no encontrado");
            return Ok("Empleado eliminado");
        }
    }
}

