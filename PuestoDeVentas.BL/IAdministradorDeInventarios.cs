using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PuestoDeVentas.BL
{
    public interface IAdministradorDeInventarios
    {
        //Declaracion de los metodos de AdministradorDeInventarios
        List<Model.Inventario> ObtengaElInventario();
        void Agregue(Model.Inventario item);
        void EditeElItem(Model.Inventario item);
        Model.Inventario ObtenerItemPorId(int Id);
        List<Model.HistoricoInventario> ObtengaElHistorialDeUnLibro(int id_Inventario);
    }
}
