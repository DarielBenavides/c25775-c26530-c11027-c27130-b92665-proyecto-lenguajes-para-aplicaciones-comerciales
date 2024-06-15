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
        [Column("Id_Bloqueo")]

        public int IdBloqueo { get; set; }

        public DateTime FechaDeDesbloqueo { get; set; }
        [ForeignKey("IdUsuario")]
        [Column("Id_Usuario")]

        public int IdUsuario { get; set; }
    }
}
