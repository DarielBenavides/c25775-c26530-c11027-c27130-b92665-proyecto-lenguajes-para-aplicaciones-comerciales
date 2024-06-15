using Microsoft.AspNetCore.Http;
using PuestoDeVentas.Model;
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
        public void AgregueElItem(Model.Inventario item)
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
            ItemAModificar.Precio = item.Precio;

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

        public List<Model.HistoricoInventario> ObtengaElHistorialDeUnItem(int id_Inventario)
        {
            var lista = from item in ElContextoBD.HistoricoInventario
                        where item.Id_Inventario == id_Inventario
                        select item;
            return (List<Model.HistoricoInventario>)lista.ToList();
        }

        public List<AjusteDeInventarios> ObtengaElHistorialDeAjustes(int id_Inventario)
        {

            var lista = from item in ElContextoBD.AjusteDeInventarios
                        where item.Id_Inventario == id_Inventario
                        select item;
            return (List<Model.AjusteDeInventarios>)lista.ToList();

        }

        public void AgregueUnAjuste(Model.AjusteDeInventarios elAjuste)
        {
            
            elAjuste.laFechaDelAjusteDeInventarios = DateTime.Now;
            ElContextoBD.Add(elAjuste);
            ElContextoBD.SaveChanges();
            ActualiceLaCantidadDelItem(elAjuste);

        }
        public void ActualizarInventario(Model.Inventario inventario)
        {
            ElContextoBD.Inventarios.Update(inventario);
            ElContextoBD.SaveChanges();
        }

        public void ActualiceLaCantidadDelItem( Model.AjusteDeInventarios elAjuste)
        {
            Model.Inventario elInventario = ObtenerItemPorId(elAjuste.Id_Inventario);

            if(elAjuste.elTipoDeAjuste == TipoAjuste.elTipoAumento)
            {
                elInventario.laCantidadDelItem += elAjuste.elAjuste;
            }
            else
            {
                elInventario.laCantidadDelItem-= elAjuste.elAjuste;
            }
            ElContextoBD.Update(elAjuste);
            ElContextoBD.SaveChanges();

        }

        public bool SePuedeAjustar(Model.AjusteDeInventarios elAjuste)
        {
            Model.Inventario elItemDeInventario = ObtenerItemPorId(elAjuste.Id_Inventario);


  
            if (elAjuste.elTipoDeAjuste == TipoAjuste.elTipoDisminuye)
            
            {
                if (elItemDeInventario.laCantidadDelItem - elAjuste.elAjuste < 0)
                {

                    return false;
                }

            }
            
            return true;
           
        }

        public Model.AjusteDeInventarios ObtenerAjustePorId(int Id)
        {
            Model.AjusteDeInventarios ajuste = ElContextoBD.AjusteDeInventarios.Find(Id);
            return ajuste;
        }
    }
        
}
   
    
