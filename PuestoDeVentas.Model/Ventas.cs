using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;
using System.Data.SqlTypes;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PuestoDeVentas.Model
{
    public class Ventas
    {
        [Key]
        [Column("Id")]
        public int Id_Ventas { get; set; }
        [Column("NombreCliente")]
        public string NombreCliente { get; set; }
        [Column("Fecha")]

        public DateTime laFechaDeLaVenta { get; set; }
        [Column("TipoDePago")]

        public TipoPago elTipoDePago { get; set; }

        [Column("Total", TypeName = "money")]

        public decimal elTotalDeLaVenta { get; set; }
        [Column("SubTotal", TypeName ="money")]

        public decimal elSubTotal { get; set; }
        [Column("PorcentajeDesCuento")]

        public int elPorcentajeDeDescuento { get; set; }
        [Column("MontoDescuento", TypeName = "money")]

        public decimal elMontoDeDescuento { get; set; }
        [Column("Estado")]

        public EstadoDeVenta elEstadoDeVenta { get; set; }
        public int IdAperturaDeCaja { get; set; }
       

    }
}
