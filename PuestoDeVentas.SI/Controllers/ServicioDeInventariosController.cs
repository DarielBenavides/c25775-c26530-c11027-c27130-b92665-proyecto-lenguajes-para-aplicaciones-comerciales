using Microsoft.AspNetCore.Mvc;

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
    }
}