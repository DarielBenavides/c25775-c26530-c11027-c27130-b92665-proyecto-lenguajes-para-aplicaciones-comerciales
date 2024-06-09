using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PuestoDeVentas.Model
{
    public class AjusteDeInventarios
    {
        public int Id_AjusteInventarios { get; set; }
        public int Id_Inventario { get; set;}
        public int laCantidadActual { get; set;}
        public string elAjuste {  get; set; }
        public TipoAjuste elTipoDeAjuste { get; set; }
        public string lasObservaciones { get; set; }

        [ForeignKey("Id")]
        public Usuario elIdDelUsuario { get; set; }
        public DateTime laFechaDelAjusteDeInventarios { get; set; }

        public AjusteDeInventarios() { 
        
        }
    }
}
