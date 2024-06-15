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
        [Required(ErrorMessage = "El campo \"Nombre del cliente\"  no puede quedar vacío ")]

        [Display(Name = "Nombre del cliente")]
        public string NombreCliente { get; set; }
        [Column("Fecha")]

        public DateTime FechaDeLaVenta { get; set; }
        [Column("TipoDePago")]
        [Display(Name = "Tipo de pago")]

        public TipoPago TipoDePago { get; set; }

        [Column("Total", TypeName = "money")]
        [Display(Name = "Total")]

        public decimal TotalDeLaVenta { get; set; }
        [Column("SubTotal", TypeName ="money")]
        [Display(Name = "Sub total")]
        public decimal SubTotal { get; set; }
        [Column("PorcentajeDesCuento")]
        [Display(Name = "Porcentaje de descuento")]
        [Required(ErrorMessage = "El campo \"Porcentaje de descuento\"  no puede quedar vacío ")]


        public int PorcentajeDeDescuento { get; set; }
        [Column("MontoDescuento", TypeName = "money")]
        [Display(Name = "Monto de descuento")]

        public decimal MontoDeDescuento { get; set; }
        [Column("Estado")]
        public EstadoDeVenta EstadoDeVenta { get; set; }
        public int IdAperturaDeCaja { get; set; }
       

    }
}
