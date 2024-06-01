using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PuestoDeVentas.BL
{
    public class AdministradorDeVentas:IAdministradorDeVentas
    {

        private PuestoDeVentas.DA.DBContexto ElContextoBD;

        public AdministradorDeVentas(PuestoDeVentas.DA.DBContexto contexto)
        {
            ElContextoBD = contexto;
        }
    }
}
