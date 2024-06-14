using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PuestoDeVentas.Model
{
    public class AperturasCaja
    {
        [Key]
        [Column("Id")]
        public int Id { get; set; }
        [Column("UserId")]
        public string UserId { get; set; }
        [Column("FechaDeInicio")]
        [Display(Name ="Fecha de inicio")]

        public DateTime laFechaDeInicio { get; set; }
        [Column("FechaDeCierre")]
        public DateTime? laFechaDeCierre { get; set; }
        [Column("Observaciones")]
        public string? lasObservaciones { get; set; }
        [Column("Estado")]
        public EstadoDeAperturaCaja elEstadoDeLaCaja { get; set; }

    }
}
