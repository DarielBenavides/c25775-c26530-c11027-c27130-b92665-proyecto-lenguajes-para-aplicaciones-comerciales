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

        public DateTime FechaDeInicio { get; set; }
        [Column("FechaDeCierre")]
        public DateTime? FechaDeCierre { get; set; }
        [Column("Observaciones")]
        public string? Observaciones { get; set; }
        [Column("Estado")]
        public EstadoDeAperturaCaja EstadoDeLaCaja { get; set; }
        [Display(Name = "SINPEMóvil")]
        public decimal? Sinpe { get;  set; }
        public decimal? Tarjeta { get; set; }
        public decimal? Efectivo { get; set; }

    }
}
