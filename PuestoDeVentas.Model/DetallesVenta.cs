using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PuestoDeVentas.Model
{
    public class DetallesVenta
    {
        public int Id { get; set; }
        public int Id_Venta { get; set; }
        public int Id_Inventario { get; set; }
        public int Cantidad { get; set; }
        [Column(TypeName = "money")]
        public decimal Precio { get; set; }
        [Column(TypeName = "money")]
        public decimal Monto { get; set; }
        [Column(TypeName = "money")]
        [Display(Name = "Monto de descuento")]
        public decimal MontoDesCuento { get; set; }
        [NotMapped]
        public string NombreCliente { get; set; }
    }
}
