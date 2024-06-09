using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PuestoDeVentas.BL
{
    public class AdministradorDeCajas: IAdministradorDeCajas
    {
        private PuestoDeVentas.DA.DBContexto ElContextoBD;

        public AdministradorDeCajas(PuestoDeVentas.DA.DBContexto contexto)
        {
            ElContextoBD = contexto;
        }



    }
}
