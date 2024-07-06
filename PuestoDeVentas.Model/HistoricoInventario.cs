using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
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
        public string NombreDelUsuario { get; set; }
        [Column("FechaDeCreacion")]
        [DataType(DataType.Date)]

        public DateTime FechaYHoraDelHistorico { get; set; }
        [Column("Indicador")]

        public TipoModificacionHistorico TipoDeModificacion { get; set; }
        
        public int Id_Inventario {  get; set; } 

    }
}
