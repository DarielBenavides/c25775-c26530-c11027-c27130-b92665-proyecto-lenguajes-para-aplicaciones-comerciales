using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PuestoDeVentas.Model
{
    public class HistoricoInventario
    {
        public int Id { get; set; }
        [Column("NombreDeUsuario")]
        public string elNombreDelUsuario { get; set; }
        [Column("FechaDeCreacion")]

        public DateTime laFechaYHoraDelHistorico { get; set; }
        [Column("Indicador")]

        public TipoModificacionHistorico elTipoDeModificacion { get; set; }
        
        public int Id_Inventario {  get; set; } 

    }
}
