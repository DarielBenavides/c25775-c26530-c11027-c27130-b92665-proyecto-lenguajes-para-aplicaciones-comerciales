using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PuestoDeVentas.Model
{
    public class AperturasCaja
    {
        public int Id_Aperturascaja { get; set; }

        [ForeignKey("Id")]
        public Usuario elIdDelUsuario { get; set; }
        public DateTime laFechaDeInicio { get; set; }
        public DateTime laFechaDeCierre { get; set; }
        public string lasObservaciones { get; set; }
        public EstadoDeAperturaCaja elEstadoDeLaCaja { get; set; }

    }
}
