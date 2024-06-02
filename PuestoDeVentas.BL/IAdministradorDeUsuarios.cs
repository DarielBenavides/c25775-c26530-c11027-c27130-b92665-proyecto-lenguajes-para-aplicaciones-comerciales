using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PuestoDeVentas.BL
{
    public interface IAdministradorDeUsuarios
    {

        //ACA VAN LA DECLARACION DE TODOS LOS METODOS DE "AdmnistadorDeUsuarios"
        public Model.Usuario ObtenElUsuario(string correo, string clave);
        public void AgregaElUsuario(Model.Usuario usuario);

    }
}
