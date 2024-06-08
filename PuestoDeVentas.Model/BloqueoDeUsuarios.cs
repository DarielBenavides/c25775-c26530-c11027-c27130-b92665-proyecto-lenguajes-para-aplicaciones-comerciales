using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace PuestoDeVentas.Model
{
    public class BloqueoDeUsuarios
    {
        [Key]
        public int Id_Bloqueo { get; set; }

        public DateTime FechaDeDesbloqueo { get; set; }
        [ForeignKey("Id_Usuario")]
        public int Id_Usuario { get; set; }
    }
}
