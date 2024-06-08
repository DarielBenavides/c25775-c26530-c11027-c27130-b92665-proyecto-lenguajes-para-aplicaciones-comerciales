using Microsoft.AspNetCore.Http;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PuestoDeVentas.BL
{
    public class AdministradorDeInventarios : IAdministradorDeInventarios
    {

        private PuestoDeVentas.DA.DBContexto ElContextoBD;

        public AdministradorDeInventarios(PuestoDeVentas.DA.DBContexto contexto)
        {
            ElContextoBD = contexto;
        }
        public void Agregue(Model.Inventario item)
        {
            Model.HistoricoInventario historicoInventario = new Model.HistoricoInventario();

            
            item.laCantidadDelItem = 0;
            ElContextoBD.Inventarios.Add(item);
            ElContextoBD.SaveChanges();

            historicoInventario.elNombreDelUsuario = item.ModificadoPor;
            historicoInventario.laFechaYHoraDelHistorico = DateTime.Now;
            historicoInventario.elTipoDeModificacion = Model.TipoModificacionHistorico.elTipoCreacion;
            historicoInventario.Id_Inventario = item.Id;

            ElContextoBD.HistoricoInventario.Add(historicoInventario);
            ElContextoBD.SaveChanges();

        }
        public List<Model.Inventario> ObtengaElInventario()
        {
            var resultado = from c in ElContextoBD.Inventarios select c;
            return resultado.ToList();
        }
        public void EditeElItem(Model.Inventario item)
        {
            Model.HistoricoInventario historicoInventario = new Model.HistoricoInventario();
            Model.Inventario ItemAModificar = ObtenerItemPorId(item.Id);
            ItemAModificar.elNombreDelItem = item.elNombreDelItem;
            ItemAModificar.laCategoriaDelItem = item.laCategoriaDelItem;
            ItemAModificar.elPrecioDelItem = item.elPrecioDelItem;

            ElContextoBD.Inventarios.Update(ItemAModificar);
            ElContextoBD.SaveChanges();
            historicoInventario.elNombreDelUsuario = item.ModificadoPor;
            historicoInventario.laFechaYHoraDelHistorico = DateTime.Now;
            historicoInventario.elTipoDeModificacion = Model.TipoModificacionHistorico.elTipoEdicion;
            historicoInventario.Id_Inventario = item.Id;

            ElContextoBD.HistoricoInventario.Add(historicoInventario);
            ElContextoBD.SaveChanges();

        }
        public Model.Inventario ObtenerItemPorId(int Id)
        {
            Model.Inventario resultado;
            resultado = ElContextoBD.Inventarios.Find(Id);
            return resultado;
        }
        public List<Model.HistoricoInventario> ObtengaElHistorialDeUnLibro(int id_Inventario)
        {
            var lista = from item in ElContextoBD.HistoricoInventario
                        where item.Id_Inventario == id_Inventario
                        select item;
            return (List<Model.HistoricoInventario>)lista.ToList();
        }

    }
        
}
   
    
