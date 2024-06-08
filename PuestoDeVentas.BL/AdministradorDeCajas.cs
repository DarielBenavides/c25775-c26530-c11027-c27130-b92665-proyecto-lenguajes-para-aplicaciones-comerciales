namespace PuestoDeVentas.BL
{
    public class AdministradorDeCajas : IAdministradorDeCajas
    {
        private PuestoDeVentas.DA.DBContexto ElContextoBD;

        public AdministradorDeCajas(PuestoDeVentas.DA.DBContexto contexto)
        {
            ElContextoBD = contexto;
        }



    }
}
