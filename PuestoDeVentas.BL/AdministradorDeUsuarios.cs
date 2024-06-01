namespace PuestoDeVentas.BL
{
    public class AdministradorDeUsuarios:IAdministradorDeUsuarios
    {
        private PuestoDeVentas.DA.DBContexto ElContextoBD;

        public AdministradorDeUsuarios(PuestoDeVentas.DA.DBContexto contexto)
        {
            ElContextoBD = contexto;
        }




    }
}
