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
        void AgregueElItem(Model.Inventario item);
        void EditeElItem(Model.Inventario item);
        Model.Inventario ObtenerItemPorId(int Id);
        List<Model.HistoricoInventario> ObtengaElHistorialDeUnItem(int id_Inventario);
        List<Model.AjusteDeInventarios> ObtengaElHistorialDeAjustes(int id_Inventario);
        public void AgregueUnAjuste(Model.AjusteDeInventarios elAjuste);
        public void ActualiceLaCantidadDelItem(Model.AjusteDeInventarios elAjuste);
        public bool SePuedeAjustar(Model.AjusteDeInventarios elAjuste);
        public Model.AjusteDeInventarios ObtenerAjustePorId(int Id);
        void ActualizarInventario(Model.Inventario inventario);
    }
}
