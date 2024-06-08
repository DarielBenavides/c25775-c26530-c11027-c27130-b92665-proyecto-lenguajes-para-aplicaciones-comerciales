using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace PuestoDeVentas.DA
{
    public class IdentityDBContexto : IdentityDbContext
    {
        public IdentityDBContexto(DbContextOptions<IdentityDBContexto> options) : base(options)
        {

        }
    }
}
