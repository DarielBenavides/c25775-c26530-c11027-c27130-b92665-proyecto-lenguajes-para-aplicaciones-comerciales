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
        public int IdVentas { get; set; }
        [Column("NombreCliente")]
        [Display(Name = "Nombre del cliente")]
        public string NombreCliente { get; set; }
        [Column("Fecha")]

        public DateTime FechaDeLaVenta { get; set; }
        [Column("TipoDePago")]

        public TipoPago TipoDePago { get; set; }

        [Column("Total", TypeName = "money")]

        public decimal TotalDeLaVenta { get; set; }
        [Column("SubTotal", TypeName ="money")]
        [Display(Name = "Sub total")]
        public decimal SubTotal { get; set; }
        [Column("PorcentajeDesCuento")]
        [Display(Name = "Porcentaje de descuento")]

        public int PorcentajeDeDescuento { get; set; }
        [Column("MontoDescuento", TypeName = "money")]
        [Display(Name = "Monto de descuento")]

        public decimal MontoDeDescuento { get; set; }
        [Column("Estado")]
        public EstadoDeVenta EstadoDeVenta { get; set; }
        public int IdAperturaDeCaja { get; set; }
       

    }
}
