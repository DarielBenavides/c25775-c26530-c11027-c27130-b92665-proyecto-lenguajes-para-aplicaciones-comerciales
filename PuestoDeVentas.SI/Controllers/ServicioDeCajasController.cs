using Microsoft.AspNetCore.DataProtection.KeyManagement.Internal;
using Microsoft.AspNetCore.Mvc;

// For more information on enabling Web API for empty projects, visit https://go.microsoft.com/fwlink/?LinkID=397860

namespace PuestoDeVentas.SI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ServicioDeCajasController : ControllerBase
    {
        private readonly BL.IAdministradorDeCajas ElAdministrador;

        PuestoDeVentas.DA.DBContexto DBContexto;

        public ServicioDeCajasController(PuestoDeVentas.BL.IAdministradorDeCajas administrador, PuestoDeVentas.DA.DBContexto elContexto)
        {
            ElAdministrador = administrador;
            DBContexto = elContexto;
        }
        [HttpGet("ObtengaLaListaDeCajasAbiertas")]
        public List<Model.AperturasCaja> Index(string nombre)
        {
            return ElAdministrador.ObtengaLaListaDeCajasAbiertas(nombre);
        }
        [HttpGet("ElUsuarioTieneUnaCajaAbierta")]
        public bool ElUsuarioTieneUnaCajaAbierta(string usuarioId)
        {
            return ElAdministrador.ElUsuarioTieneUnaCajaAbierta(usuarioId);
        }
        [HttpPost("AbreLaCaja")]
        public IActionResult AbreLaCaja([FromBody]Model.AperturasCaja caja)
        {
            try
            {
                ElAdministrador.AbreLaCaja(caja);

                return Ok(new { Id = caja.Id });
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }
        [HttpPut("CerrarCaja")]
        public IActionResult CerrarCaja([FromBody]Model.AperturasCaja caja)
        {
            try
            {
                ElAdministrador.CerrarCaja(caja);
                return Ok(caja);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            };
        }
    }
}
