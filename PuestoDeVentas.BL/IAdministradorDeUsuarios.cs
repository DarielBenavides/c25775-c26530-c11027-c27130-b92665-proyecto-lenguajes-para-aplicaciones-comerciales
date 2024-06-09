using PuestoDeVentas.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Mail;
using System.Text;
using System.Threading.Tasks;

namespace PuestoDeVentas.BL
{
    public interface IAdministradorDeUsuarios
    {

        //ACA VAN LA DECLARACION DE TODOS LOS METODOS DE "AdmnistadorDeUsuarios"
        public Model.Usuario ObtenElUsuario(string correo, string clave);
        public Model.Usuario ObtenElUsuarioPorCorreo(string correo);
        public void AgregaElUsuario(Model.Usuario usuario);
        public void NotifiqueElIngresoAlUsuario(Model.Usuario usuario);
        public void NotifiqueElBloqueoAlUsuario(Model.Usuario usuario);
      
        public bool ExisteElCorreoDelUsuario(string correo);
        public void BloqueaElUsuario(string correo);
        public bool CompruebeSiEstaBloqueado(string correo);
        public void NotifiqueElIntentoDeIngresoAlUsuarioBloqueado(string correo);
        public SmtpClient NotificacionesAUsuarios();
        
        public void ElimineElBloqueoDelUsuario(Usuario usuario);
    }
}
