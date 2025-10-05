using Microsoft.AspNetCore.Mvc;

namespace tl2_tp4_2025_GastonValla.Controllers
{
   // [ApiController]
   // [Route("api/{controller}")]
    public class EjemploController : ControllerBase
    {
        public EjemploController()
        { }
        [HttpGet]
        public IActionResult HolaMundo()
        { return  BadRequest("todo ok jaja holaa mundo"); }
    }
}