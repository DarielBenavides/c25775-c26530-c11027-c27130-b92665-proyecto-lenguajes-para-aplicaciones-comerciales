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
        [Key]
        public int Id { get; set; }

        [ForeignKey("Venta")]
        public int VentaId { get; set; }
        public Ventas Venta { get; set; }

        [ForeignKey("Inventario")]
        public int InventarioId { get; set; }
        public Inventario Inventario { get; set; }

        public int Cantidad { get; set; }
        public double SubTotal { get; set; }
    }
}
