using MiApi.Data;
using Microsoft.AspNetCore.Mvc;

namespace tl2_tp4_2025_GastonValla.Controllers
{
    [ApiController]
    [Route("api/Cadeteria")]
    public class CadeteriaController : ControllerBase
    {
        private readonly DataAccess<Cadeteria> dataAccess;
        public CadeteriaController()
        {
            dataAccess = new DataAccess<Cadeteria>("data/Cadeterias.json");
        }
        [HttpGet("Cadeterias")]
        public IActionResult GetCadeterias()
        {
            var Cadeterias = dataAccess.GetAll();
            return Ok(Cadeterias);
        }
        [HttpGet("Cadetes")]
        public IActionResult GetCadetes([FromQuery]string nombre)
        {
            var Cadeterias = dataAccess.GetAll().FirstOrDefault(c => c.nombreCadeteria == nombre);
            var Cadetes = Cadeterias.listaCadetesCadeteria;
            return Ok(Cadetes);
        }
        [HttpGet("Pedidos")]
        public IActionResult GetCadeterias([FromQuery]string nombre)
        {
            var Cadeterias = dataAccess.GetAll().FirstOrDefault(c => c.nombreCadeteria == nombre);
            var Pedidos = Cadeterias.totalPedidos;
            return Ok(Pedidos);
        }

        [HttpGet("PorNombre")]
        public IActionResult GetCadeteriaPorNombre([FromQuery] string nombre)
        {
            var Cadeterias = dataAccess.GetAll().FirstOrDefault(c => c.nombreCadeteria == nombre);
            if (Cadeterias == null) { return NotFound(); }
            return Ok(Cadeterias);
        }

        [HttpPost("Crear")]
        public IActionResult Crear([FromBody] string nombre, string contra, int tele)
        {
            Cadeteria nueva = new Cadeteria(nombre, contra, tele);
            dataAccess.Add(nueva);
            return Ok();
        }
         
        [HttpPost("PedidoNuevo")]
        public IActionResult PedidoNuevo([FromBody]string nombreCadeteria, string ObservacionPedido, string ContrasenaCliente, string NombreCliente, string DireccionCliente, int TelefonoCliente, string ReferenciaCliente)
        {
            Cadeteria miCadeteria = BuscarCadeteriaPorNombre(nombreCadeteria);
            if (miCadeteria == null) return NotFound("Cadeteria no encontrada");
            miCadeteria.crearPedido(ObservacionPedido, ContrasenaCliente, NombreCliente, DireccionCliente, TelefonoCliente, ReferenciaCliente);
            return Ok();
        }
        
        [HttpPut("AsignarPedido")]
        public IActionResult AsignarCadete([FromQuery]string nombreCadeteria,int IdCadete, int IdPedido)
        {
            Cadeteria miCadeteria = BuscarCadeteriaPorNombre(nombreCadeteria);
            if (miCadeteria == null) return NotFound("Cadeteria no encontrada");
            miCadeteria.AsignarNuevoCadete(IdCadete, IdPedido);
            return Ok();
        }

        [HttpPut ("CambiarEstadoPedido")]
        public IActionResult CambiarEstadoPedido([FromQuery]string nombreCadeteria, int idPedido,int NuevoEstado)
        {
            Cadeteria miCadeteria = BuscarCadeteriaPorNombre(nombreCadeteria);
            if (miCadeteria == null) return NotFound("Cadeteria no encontrada");
            miCadeteria.CambiarEstadoPedido(idPedido, NuevoEstado);
            return Ok();
        }
        [HttpPut("CambiarCadete")]
        public IActionResult CambiarCadetePedido([FromQuery]string nombreCadeteria, int idPedido,int idNuevoCadete)
        {
            Cadeteria miCadeteria = BuscarCadeteriaPorNombre(nombreCadeteria);
            if (miCadeteria == null) return NotFound("Cadeteria no encontrada");
            miCadeteria.AsignarNuevoCadete(idNuevoCadete, idPedido);
            return Ok();
        }

        private Cadeteria BuscarCadeteriaPorNombre(string nombre)
        {
            return dataAccess.GetAll().FirstOrDefault(c => c.nombreCadeteria == nombre);
        }
    }
}