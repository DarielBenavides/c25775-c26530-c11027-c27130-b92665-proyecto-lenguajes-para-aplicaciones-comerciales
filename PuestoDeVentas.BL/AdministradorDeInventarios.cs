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

            historicoInventario.elNombreDelUsuario = item.CreaPor;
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

            Model.Inventario ItemAModificar = ObtenerItemPorId(item.Id);
            ItemAModificar.elNombreDelItem = item.elNombreDelItem;
            ItemAModificar.laCategoriaDelItem = item.laCategoriaDelItem;
            ItemAModificar.elPrecioDelItem = item.elPrecioDelItem;

            ElContextoBD.Inventarios.Update(ItemAModificar);
            ElContextoBD.SaveChanges();
        }
        public Model.Inventario ObtenerItemPorId(int Id)
        {
            Model.Inventario resultado;
            resultado = ElContextoBD.Inventarios.Find(Id);
            return resultado;
        }
        public string ObtenerElNombreDeUsaurioLogueado()
        {
            var httpContext = new HttpContextAccessor();
            var user = httpContext.HttpContext?.User;
            if (user?.Identity?.IsAuthenticated == true)
            {
                string elNombreDelUsaurio = user?.Identity?.Name;
                return elNombreDelUsaurio;
            }
            else
            {
                
                throw new Exception("No hay un usuario logueado.");
            }
        }
    }
        
}
   
    
