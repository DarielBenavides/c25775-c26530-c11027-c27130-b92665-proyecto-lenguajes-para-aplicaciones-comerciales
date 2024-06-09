using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PuestoDeVentas.Model
{
    public class HistoricoVentas
    {
        public int Id_HistoricoVentas {  get; set; }

        [ForeignKey("Id_Ventas")]
        public Ventas elIdDeLaVenta { get; set; }

        [ForeignKey("Id_Inventario")]
        public Ventas elIdDeInventario { get; set; }
        public int laCantidad { get; set; }
        public double elPrecio {  get; set; }
        public double elMonto { get; set; }
        public double elMontoDeDescuento { get; set; }
         
    }
}
