namespace PuestoDeVentas.BL
{
    public class AdministradorDeVentas : IAdministradorDeVentas
    {

        private PuestoDeVentas.DA.DBContexto ElContextoBD;

        public AdministradorDeVentas(PuestoDeVentas.DA.DBContexto contexto)
        {
            ElContextoBD = contexto;
        }
    }
}
