using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PuestoDeVentas.BL
{
    public class AdministradorDeInventarios: IAdministradorDeInventarios
    {

        private PuestoDeVentas.DA.DBContexto ElContextoBD;

        public AdministradorDeInventarios(PuestoDeVentas.DA.DBContexto contexto)
        {
            ElContextoBD = contexto;
        }



    }
}
