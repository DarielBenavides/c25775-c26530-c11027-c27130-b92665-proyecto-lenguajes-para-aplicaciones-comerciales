using Microsoft.AspNetCore.Mvc;

// For more information on enabling Web API for empty projects, visit https://go.microsoft.com/fwlink/?LinkID=397860

namespace PuestoDeVentas.SI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ServicioDeInventariosController : ControllerBase
    {
        PuestoDeVentas.DA.DBContexto DBContexto;
        PuestoDeVentas.BL.AdministradorDeInventarios ServiciosDelComercio;

        public ServicioDeInventariosController(PuestoDeVentas.DA.DBContexto elContexto)
        {

            DBContexto = elContexto;

            ServiciosDelComercio = new PuestoDeVentas.BL.AdministradorDeInventarios(elContexto);

        }
        [HttpGet("ObtengaElInventario")]
        public Model.Inventario ObtengaElInventario(int id)
        {
          return  ServiciosDelComercio.ObtenerItemPorId(id);
        }
    }
}
