using System;
using System.Collections.Generic;
using System.IO.Pipes;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PuestoDeVentas.Model
{
    public class DetalleDeInventario
    {
        public Inventario Item { get; set; }
        public List<Model.HistoricoInventario> Historico { get; set;}
    }
}
