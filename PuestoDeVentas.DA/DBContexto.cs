using Microsoft.EntityFrameworkCore;

namespace PuestoDeVentas.DA
{
    public class DBContexto:DbContext
    {
        public DBContexto(DbContextOptions<DBContexto> opciones) : base(opciones)
        {

        }

    }
}
