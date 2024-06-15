using Microsoft.EntityFrameworkCore;

namespace PuestoDeVentas.DA
{
    public class DBContexto:DbContext
    {
        public DBContexto(DbContextOptions<DBContexto> opciones) : base(opciones)
        {

        }
        public DbSet<PuestoDeVentas.Model.Usuario> Usuarios { get; set; }
        public DbSet<PuestoDeVentas.Model.BloqueoDeUsuarios> BloqueoDeUsuarios { get; set; }
        public DbSet<PuestoDeVentas.Model.Inventario> Inventarios { get; set; }
        public DbSet<PuestoDeVentas.Model.HistoricoInventario> HistoricoInventario { get; set; }
        public DbSet<PuestoDeVentas.Model.Ventas> Ventas { get; set; }
        public DbSet<PuestoDeVentas.Model.AperturasCaja> AperturasDeCaja { get; set; }
        public DbSet<PuestoDeVentas.Model.AjusteDeInventarios> AjusteDeInventarios { get; set; }
        public DbSet<PuestoDeVentas.Model.DetallesVenta> VentaDetalles { get; set; }

    }
}
