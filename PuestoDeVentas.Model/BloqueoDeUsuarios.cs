using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PuestoDeVentas.Model
{
    public class BloqueoDeUsuarios
    {
        [Key]
        public int IdBloqueo { get; set; }

        public DateTime FechaDeDesbloqueo { get; set; }
        [ForeignKey("IdUsuario")]
        public int IdUsuario { get; set; }
    }
}
