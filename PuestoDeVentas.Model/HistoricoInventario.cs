using System.ComponentModel.DataAnnotations.Schema;

namespace PuestoDeVentas.Model
{
    public class HistoricoInventario
    {
        public TipoModificacionHistorico elTipoDeModificacion { get; set; }
        public DateTime laFechaYHoraDelHistorico { get; set; }

        [ForeignKey("elNombreDelUsuario")]
        public Usuario elNombreDelUsuario { get; set; }
        public int Id { get; set; }

        [ForeignKey("Id")]
        public Inventario inventario { get; set; }

        public HistoricoInventario()
        {

        }
    }
}
