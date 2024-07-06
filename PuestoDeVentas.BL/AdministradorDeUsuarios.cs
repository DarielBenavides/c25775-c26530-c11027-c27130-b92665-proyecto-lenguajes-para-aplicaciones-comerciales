using Microsoft.EntityFrameworkCore;
using PuestoDeVentas.Model;
using System.Net.Mail;
using System.Net;
using Microsoft.EntityFrameworkCore.Diagnostics;
using static System.Runtime.InteropServices.JavaScript.JSType;
using System.Reflection.Metadata;

namespace PuestoDeVentas.BL
{
    public class AdministradorDeUsuarios : IAdministradorDeUsuarios
    {
        private PuestoDeVentas.DA.DBContexto ElContextoBD;

        public AdministradorDeUsuarios(PuestoDeVentas.DA.DBContexto contexto)
        {
            ElContextoBD = contexto;

        }

        public void NotifiqueLaCreacionDelNuevoUsuario(Usuario usuario)
        {
            SmtpClient notificacionDeCreacionDeUsuario = NotifiqueAlUsuario();
            DateTime fechaDeInicioDeSesion = DateTime.Now;

            MailMessage correoAEnviar = new MailMessage();
            correoAEnviar.From = new MailAddress("equipodelpuestodeventa@gmail.com", "Puesto de ventas");
            correoAEnviar.To.Add(new MailAddress(usuario.CorreoElectronicoDelUsuario));
            correoAEnviar.Subject = "Solicitud de creación de usuario.";
            correoAEnviar.Body = "Cuenta de usuario creada satisfactoriamente para el usuario " + usuario.NombreDelUsuario;

            notificacionDeCreacionDeUsuario.Send(correoAEnviar);
        }
        public void AgregaElUsuario(Usuario usuario)
        {
           if (usuario.ClaveDelUsuario == usuario.ConfirmarLaClave)
            {
                usuario.RolDelUsuaurio = "Usuario Normal";
                usuario.Estado=EstadoDeUsuario.Desautorizado;
                ElContextoBD.Usuarios.Add(usuario);
                ElContextoBD.SaveChanges();
                NotifiqueLaCreacionDelNuevoUsuario(usuario);

           }
           else
          {
               throw new Exception("Las contraseñas no coinciden.");
           }


        }
        public void AgregarUsuarioExterno(Usuario usuario)
        {
            try
            {
                usuario.RolDelUsuaurio = "Usuario Normal";
                usuario.Estado = EstadoDeUsuario.Desautorizado;
                ElContextoBD.Usuarios.Add(usuario);
                ElContextoBD.SaveChanges();
            }
            catch (Exception ex)
            {
                // Registrar el error
                throw new Exception("Error al agregar usuario externo: " + ex.Message, ex);
            }
        }

        public void CambieLaClaveDelUsuario(Usuario usuario, string laClaveDelUsuario)
        {
            usuario.ClaveDelUsuario = laClaveDelUsuario;
            ElContextoBD.Usuarios.Update(usuario);
            ElContextoBD.SaveChanges();
            NotifiqueElCambioDeClave(usuario);
        }

        public SmtpClient NotifiqueAlUsuario()
        {
            SmtpClient notificacionAUsuarios = new SmtpClient("smtp.gmail.com", 587);
            notificacionAUsuarios.Credentials = new NetworkCredential("equipodelpuestodeventa@gmail.com", "nbmt ihbs agve qhas");
            notificacionAUsuarios.DeliveryMethod = SmtpDeliveryMethod.Network;
            notificacionAUsuarios.EnableSsl = true;
            notificacionAUsuarios.UseDefaultCredentials = false;

            return notificacionAUsuarios;
        }
        public void NotifiqueElIngresoAlUsuario(Usuario usuario)
        {
            SmtpClient notificacionDeIngresoAUsuario = NotifiqueAlUsuario();
            DateTime fechaDeInicioDeSesion = DateTime.Now;
            MailMessage correoAEnviar = new MailMessage();
            correoAEnviar.From = new MailAddress("equipodelpuestodeventa@gmail.com", "Puesto de ventas");
            correoAEnviar.To.Add(new MailAddress(usuario.CorreoElectronicoDelUsuario));
            correoAEnviar.Subject = "Inicio de sesión del usuario " + usuario.NombreDelUsuario + ".";
            correoAEnviar.Body = "Usted inició sesión el día " + fechaDeInicioDeSesion.ToString("dd/MM/yyyy") + " a las " + fechaDeInicioDeSesion.ToString("HH:mm");

            notificacionDeIngresoAUsuario.Send(correoAEnviar);
        }

        public Model.Usuario ObtenElUsuario(string nombre, string clave)
        {
            Model.Usuario elUsuario;
            elUsuario = ElContextoBD.Usuarios
                .Where(u => u.NombreDelUsuario == nombre && u.ClaveDelUsuario == clave)
                .FirstOrDefault();
            
            return elUsuario;
        }
        public Model.Usuario ObtenerElUsuarioPorId(int id)
        {
            Model.Usuario usuario;
            usuario = ElContextoBD.Usuarios.Find(id);
            return usuario;
        }
        public void Autorizar(int id)
        {
            Model.Usuario usuario;
            usuario = ObtenerElUsuarioPorId(id);
            usuario.Estado = EstadoDeUsuario.Autorizado;
            ElContextoBD.Usuarios.Update(usuario);
            ElContextoBD.SaveChanges();
        }
        public List<Model.Usuario> ObtengaLaListaDeUsuariosDesautorizados()
        {
           var resultado= from c in ElContextoBD.Usuarios where c.Estado == Model.EstadoDeUsuario.Desautorizado select c;
            return (List<Model.Usuario>) resultado.ToList();

        }

        public Model.Usuario ObtenUsuarioPorCorreoElectronico(string correo,string nombre)
        {
            return ElContextoBD.Usuarios.FirstOrDefault(u => u.CorreoElectronicoDelUsuario == correo&&u.NombreDelUsuario==nombre);
        }

        public bool ExisteElUsuario(string nombreDeUsuario)
        {
            return ElContextoBD.Usuarios.Any(u => u.NombreDelUsuario == nombreDeUsuario);

        }

        public void BloqueaElUsuario(string nombreDeUsuario)
        {
            Model.BloqueoDeUsuarios nuevoBloqueo = new BloqueoDeUsuarios();
            Model.Usuario usuario = ElContextoBD.Usuarios.Where(item => item.NombreDelUsuario == nombreDeUsuario).FirstOrDefault();

            nuevoBloqueo.IdUsuario = usuario.Id_Usuario;
            nuevoBloqueo.FechaDeDesbloqueo = DateTime.Now.AddMinutes(10);
            ElContextoBD.BloqueoDeUsuarios.Add(nuevoBloqueo);
            ElContextoBD.SaveChanges();
            NotifiqueElBloqueoAlUsuario(usuario);

        }
        public void NotifiqueElIntentoDeIngresoAlUsuarioBloqueado(string nombreDeUsuario)
        {
            Model.Usuario usuario = ObtenElUsuarioPorNombreDeUsuario(nombreDeUsuario);
            Model.BloqueoDeUsuarios usuarioBloqueado = ElContextoBD.BloqueoDeUsuarios.Where(x => x.IdUsuario == usuario.Id_Usuario).FirstOrDefault();
            DateTime fechaDeDesbloqueo = usuarioBloqueado.FechaDeDesbloqueo;

            SmtpClient notificacionDeIntentoDeBloqueoAUsuario = NotifiqueAlUsuario();

            MailMessage correoAEnviar = new MailMessage();
            correoAEnviar.From = new MailAddress("equipodelpuestodeventa@gmail.com", "Puesto de ventas");
            correoAEnviar.To.Add(new MailAddress(usuario.CorreoElectronicoDelUsuario));
            correoAEnviar.Subject = "Intento de inicio de sesión del usuario " + usuario.NombreDelUsuario + " bloqueado";
            correoAEnviar.Body = "Le informamos que la cuenta del usuario " + usuario.NombreDelUsuario + " se encuentra bloqueada por 10 minutos." +
                "Por favor ingrese el día " + fechaDeDesbloqueo.ToString("dd/MM/yyyy") + " a las " + fechaDeDesbloqueo.ToString("HH:mm");

            notificacionDeIntentoDeBloqueoAUsuario.Send(correoAEnviar);
        }
        public void NotifiqueElBloqueoAlUsuario(Usuario usuario)
        {
            Model.BloqueoDeUsuarios usuarioBloqueado = ElContextoBD.BloqueoDeUsuarios.Where(item => item.IdUsuario == usuario.Id_Usuario).FirstOrDefault();


            SmtpClient notificacionDeIntentoDeBloqueoAUsuario = NotifiqueAlUsuario();

            MailMessage correoAEnviar = new MailMessage();
            correoAEnviar.From = new MailAddress("equipodelpuestodeventa@gmail.com", "Puesto de ventas");
            correoAEnviar.To.Add(new MailAddress(usuario.CorreoElectronicoDelUsuario));
            correoAEnviar.Subject = "Usuario bloqueado.";
            correoAEnviar.Body = "Le informamos que la cuenta del usuario " + usuario.NombreDelUsuario + " se encuentra bloqueada por 10 minutos. " +
                "Por favor ingrese el día " + usuarioBloqueado.FechaDeDesbloqueo.ToString("dd/MM/yyyy") + " a las " + usuarioBloqueado.FechaDeDesbloqueo.ToString("HH:mm");

            notificacionDeIntentoDeBloqueoAUsuario.Send(correoAEnviar);
        }
        public bool CompruebeSiEstaBloqueado(string nombreDeUsuario)
        {
            {

                var usuario = ElContextoBD.Usuarios.Where(y => y.NombreDelUsuario == nombreDeUsuario).FirstOrDefault();

                if (usuario == null)
                {
                    return false;
                }
                int usuarioId = usuario.Id_Usuario;
                return ElContextoBD.BloqueoDeUsuarios.Any(x => x.FechaDeDesbloqueo > DateTime.Now && x.IdUsuario == usuarioId);
            }
        }



        public Usuario ObtenElUsuarioPorNombreDeUsuario(string nombreDeUsuario)
        {
            Model.Usuario elUsuario;
            elUsuario = ElContextoBD.Usuarios
                .Where(usuario => usuario.NombreDelUsuario == nombreDeUsuario)
                .FirstOrDefault();
            return elUsuario;
        }

        public void ElimineElBloqueoDelUsuario(Usuario usuario)
        {
            var bloqueo = ElContextoBD.BloqueoDeUsuarios.FirstOrDefault(item => item.IdUsuario == usuario.Id_Usuario);

            if (bloqueo != null)
            {
                ElContextoBD.BloqueoDeUsuarios.Remove(bloqueo);
                ElContextoBD.SaveChanges();
            }
        }

        public void NotifiqueElCambioDeClave(Usuario usuario)
        {
            SmtpClient notificacionDeCambioDeClave = NotifiqueAlUsuario();
            DateTime fechaDeInicioDeSesion = DateTime.Now;

            MailMessage correoAEnviar = new MailMessage();
            correoAEnviar.From = new MailAddress("equipodelpuestodeventa@gmail.com", "Puesto de ventas");
            correoAEnviar.To.Add(new MailAddress(usuario.CorreoElectronicoDelUsuario));
            correoAEnviar.Subject = "Cambio de clave.";
            correoAEnviar.Body = "Le informamos que el cambio de clave de la cuenta del usuario " + usuario.NombreDelUsuario + " se ejecutó satisfactoriamente.";

            notificacionDeCambioDeClave.Send(correoAEnviar);

        }
    }

}
