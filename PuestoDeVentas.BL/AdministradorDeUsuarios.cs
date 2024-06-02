using Microsoft.EntityFrameworkCore;
using PuestoDeVentas.Model;
namespace PuestoDeVentas.BL
{
    public class AdministradorDeUsuarios:IAdministradorDeUsuarios
    {
        private PuestoDeVentas.DA.DBContexto ElContextoBD;

        public AdministradorDeUsuarios(PuestoDeVentas.DA.DBContexto contexto)
        {
            ElContextoBD = contexto;
        }

        public void AgregaElUsuario(Usuario usuario)
        {
            if (usuario.laClaveDelUsuario==usuario.ConfirmarLaClave)
            {
                usuario.elRolDelUsuaurio = "Usuario Normal";
                ElContextoBD.Usuarios.Add(usuario);
                ElContextoBD.SaveChanges();
            }
            else
            {
                throw new Exception("Las contraseñas no coinciden.");
            }
             
        
        }

        public Model.Usuario ObtenElUsuario(string correo, string clave)
        {
            Model.Usuario elUsuario;
            elUsuario = ElContextoBD.Usuarios
                .Where(u => u.elCorreoElectronicoDelUsuario == correo && u.laClaveDelUsuario == clave)
                .FirstOrDefault();
            return elUsuario;
        }
    }
}
