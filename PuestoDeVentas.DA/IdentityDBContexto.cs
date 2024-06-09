using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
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
