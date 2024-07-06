using Microsoft.AspNetCore.Mvc;
using PuestoDeVentas.Model;
using static Microsoft.EntityFrameworkCore.DbLoggerCategory.Database;

// For more information on enabling Web API for empty projects, visit https://go.microsoft.com/fwlink/?LinkID=397860

namespace PuestoDeVentas.SI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ServicioDeUsuariosController : ControllerBase
    {
        private readonly PuestoDeVentas.BL.IAdministradorDeUsuarios ElAdministrador;
        PuestoDeVentas.DA.DBContexto DBContexto;
        PuestoDeVentas.BL.AdministradorDeUsuarios ServiciosDelComercio;

        public ServicioDeUsuariosController(PuestoDeVentas.DA.DBContexto elContexto, PuestoDeVentas.BL.IAdministradorDeUsuarios administrador)
        {

            DBContexto = elContexto;
            ElAdministrador = administrador;

            ServiciosDelComercio = new PuestoDeVentas.BL.AdministradorDeUsuarios(elContexto);

        }


        [HttpGet("ObtenElUsuario")]
        public Model.Usuario ObtenElUsuario(string nombre, string clave)
        {
            return ElAdministrador.ObtenElUsuario(nombre, clave);

        }
        [HttpGet("ObtengaLaListaDeUsuariosDesautorizados")]
        public List<Model.Usuario> ObtengaLaListaDeUsuariosDesautorizados()
        {
            return ElAdministrador.ObtengaLaListaDeUsuariosDesautorizados();
        }
        [HttpPost("AgregaElUsuario")]
        public IActionResult AgregaElUsuario([FromBody] Model.Usuario usuario)
        {
            ElAdministrador.AgregaElUsuario(usuario);
            return Ok(usuario);
        }

        [HttpPut("Autorizar")]
        public IActionResult Autorizar(int id)
        {
            ElAdministrador.Autorizar(id);
            return Ok();
        }

        [HttpGet("ObtenUsuarioPorCorreoElectronico")]
        public Model.Usuario ObtenUsuarioPorCorreoElectronico(string correo, string nombre)
        {
            return ElAdministrador.ObtenUsuarioPorCorreoElectronico(correo, nombre);
        }

        [HttpPost("AgregaUsuarioExterno")]
        public IActionResult AgregaUsuarioExterno([FromBody]Model.Usuario usuario)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            try
            {
                ElAdministrador.AgregarUsuarioExterno(usuario);
                return Ok(usuario);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { error = "Ocurrió un error al agregar el usuario externo", detalles = ex.ToString() });
            }
        }

        [HttpGet("ObtenElUsuarioPorNombreDeUsuario")]
        public Model.Usuario ObtenElUsuarioPorNombreDeUsuario(string nombre)
        {
            return ElAdministrador.ObtenElUsuarioPorNombreDeUsuario(nombre);

        }

    }
}
