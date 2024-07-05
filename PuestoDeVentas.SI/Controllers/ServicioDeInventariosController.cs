using Microsoft.AspNetCore.Mvc;
using PuestoDeVentas.Model;

// For more information on enabling Web API for empty projects, visit https://go.microsoft.com/fwlink/?LinkID=397860

namespace PuestoDeVentas.SI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ServicioDeInventariosController : ControllerBase
    {
        
        private readonly BL.IAdministradorDeInventarios ElAdministrador;

        public ServicioDeInventariosController(PuestoDeVentas.BL.IAdministradorDeInventarios administrador)
        {
            ElAdministrador = administrador;

        }
        [HttpGet("ObtenerItemPorId")]
        public Model.Inventario ObtenerItemPorId(int id)
        {
          return  ElAdministrador.ObtenerItemPorId(id);
        }
        [HttpGet("ObtengaElInventario")]
        public List<Model.Inventario> ObtengaElInventario()
        {
            return ElAdministrador.ObtengaElInventario();
        }

        [HttpPost("AgregueElItem")]
        public IActionResult AgregueElItem([FromBody] PuestoDeVentas.Model.Inventario item)
        {
            ElAdministrador.AgregueElItem(item);
            return Ok(item);
        }

        [HttpPut("EditeElItem")]
        public IActionResult EditeElItem(PuestoDeVentas.Model.Inventario item)
        {
            if (ModelState.IsValid)
            {
                ElAdministrador.EditeElItem(item);
                return Ok(item);
            }
            else
            {
                return BadRequest(ModelState);
            }
        }

        [HttpGet("ObtengaElHistorialDeUnItem")]
        public List<Model.HistoricoInventario> ObtengaElHistorialDeUnItem(int idInventario)
        {
            return ElAdministrador.ObtengaElHistorialDeUnItem(idInventario);
        }


        [HttpPut("ActualizarInventario")]
        public IActionResult ActualizarInventario(PuestoDeVentas.Model.Inventario item)
        {

            ElAdministrador.ActualizarInventario(item);
            return Ok(item);
        }




    }
}