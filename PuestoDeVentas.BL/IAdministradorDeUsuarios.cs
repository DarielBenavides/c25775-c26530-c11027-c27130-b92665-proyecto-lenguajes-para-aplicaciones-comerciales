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

        public Model.Usuario ObtenElUsuario(string correo, string clave);
        public Model.Usuario ObtenElUsuarioPorNombreDeUsuario(string nombreDeUsuario);
        public void AgregaElUsuario(Model.Usuario usuario);
        public void NotifiqueElIngresoAlUsuario(Model.Usuario usuario);
        public void NotifiqueElBloqueoAlUsuario(Model.Usuario usuario);
        public void NotifiqueLaCreacionDelNuevoUsuario(Model.Usuario usuario);
        public List<Model.Usuario> ObtengaLaListaDeUsuariosDesautorizados();
        public void Autorizar(int id);
        public Model.Usuario ObtenUsuarioPorCorreoElectronico(string correo, string nombre);
        public void AgregarUsuarioExterno(Usuario usuario);


        public void NotifiqueElCambioDeClave(Model.Usuario usuario);

        public bool ExisteElUsuario(string nombreDeUsuario);
        public void BloqueaElUsuario(string nombreDeUsuario);
        public bool CompruebeSiEstaBloqueado(string nombreDeUsuario);
        public void NotifiqueElIntentoDeIngresoAlUsuarioBloqueado(string usuario);
        public SmtpClient NotifiqueAlUsuario();
        
        public void ElimineElBloqueoDelUsuario(Usuario usuario);
        public void CambieLaClaveDelUsuario(Usuario usuario, string laClaveDelUsuario);
    }
}
