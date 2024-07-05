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
        [Required(ErrorMessage = "El campo \"Cantidad\"  no puede quedar vacío ")]

        public int Cantidad { get; set; }
        [Column(TypeName = "money")]
        public decimal Precio { get; set; }
        [Column(TypeName = "money")]
        [Display(Name = "Total")]


        public decimal Monto { get; set; }
        [Column(TypeName = "money")]
        [Required(ErrorMessage = "El campo \"Monto de descuento\"  no puede quedar vacío ")]
        [RegularExpression(@"^\d+$", ErrorMessage = "El campo \"Monto de descuento\" debe ser un número entero válido.")]
        [Display(Name = "Monto de descuento")]
        public decimal MontoDesCuento { get; set; }
        [NotMapped]
        public string NombreCliente { get; set; }
        public string? Nombre { get; set; }

    }
}
