using Microsoft.AspNetCore.Mvc;
using PuestoDeVentas.Model;
// For more information on enabling Web API for empty projects, visit https://go.microsoft.com/fwlink/?LinkID=397860

namespace PuestoDeVentas.SI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ServicioDeAjusteDeInventariosController : ControllerBase
    {
        private readonly BL.IAdministradorDeInventarios ElAdministrador;

        public ServicioDeAjusteDeInventariosController(PuestoDeVentas.BL.IAdministradorDeInventarios administrador)
        {
            ElAdministrador = administrador;
        }


        [HttpPost("AgregueUnAjuste")]
        public IActionResult AgregueUnAjuste([FromBody] Model.AjusteDeInventarios ajusteDeInventario)
        {
            ElAdministrador.AgregueUnAjuste(ajusteDeInventario);
            return Ok(ajusteDeInventario);
        }

        [HttpGet("HistorialDeAjustes")]
        public List<Model.AjusteDeInventarios> HistorialDeAjustes(int id)
        {

            return ElAdministrador.ObtengaElHistorialDeAjustes(id);
        }

        [HttpGet("ObtenerAjustePorId")]
        public Model.AjusteDeInventarios ObtenerAjustePorId(int id)
        {
            return ElAdministrador.ObtenerAjustePorId(id);
        }






    }
}
