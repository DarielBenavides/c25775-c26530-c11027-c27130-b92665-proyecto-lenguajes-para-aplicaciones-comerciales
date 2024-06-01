using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PuestoDeVentas.Model
{
    public class Inventario
    {
        public int Id_Inventario { get; set; }
        public string elNombreDelItem { get; set; }
        public CategoriaItem laCategoriaDelItem { get; set; }
        public int laCantidadDelItem { get; set; }
        public double elPrecioDelItem { get; set; }

        public Inventario()
        {

        }
    }

   
}
