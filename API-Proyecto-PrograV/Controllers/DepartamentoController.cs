using API_Proyecto_PrograV.Models;
using API_Proyecto_PrograV.Services;
using Microsoft.AspNetCore.Mvc;

namespace API_Proyecto_PrograV.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class DepartamentoController : ControllerBase
    {
        private readonly DepartamentoService _svc;
        public DepartamentoController(DepartamentoService svc) { _svc = svc; }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<DepartamentoModel>>> Get()
        {
            var data = await _svc.ObtenerDepartamentosAsync();
            return Ok(data);
        }
    }
}