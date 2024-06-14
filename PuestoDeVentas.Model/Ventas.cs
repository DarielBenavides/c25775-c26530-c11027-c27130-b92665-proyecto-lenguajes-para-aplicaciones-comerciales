using System;
using System.Collections.Generic;
using System.Data.SqlTypes;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PuestoDeVentas.Model
{
    public class Ventas
    {
        public int Id_Ventas {  get; set; }
        public string elNombreDelCliente { get; set; }
        public DateTime laFechaDeLaVenta { get; set; }
        public TipoPago elTipoDePago { get; set; }
        
        public double elTotalDeLaVenta { get; set; }
        public double elSubTotal { get; set; }
        public int elPorcentajeDeDescuento { get; set; }
        public double elMontoDeDescuento { get; set; }
        public EstadoDeVenta elEstadoDeVenta { get; set; }


    }
}
