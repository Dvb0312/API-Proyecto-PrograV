using API_Proyecto_PrograV.Models;
using API_Proyecto_PrograV.Services;
using Microsoft.AspNetCore.Mvc;

namespace API_Proyecto_PrograV.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class RolController : ControllerBase
    {
        private readonly RolService _svc;
        public RolController(RolService svc) { _svc = svc; }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<RolModel>>> Get()
        {
            var data = await _svc.ObtenerRolesAsync();
            return Ok(data);
        }
    }
}
