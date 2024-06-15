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
        public void AgregueElItem(Model.Inventario itemDelInventario)
        {
            Model.HistoricoInventario historicoInventario = new Model.HistoricoInventario();

            
            itemDelInventario.CantidadDelItem = 0;
            ElContextoBD.Inventarios.Add(itemDelInventario);
            ElContextoBD.SaveChanges();

            historicoInventario.NombreDelUsuario = itemDelInventario.ModificadoPor;
            historicoInventario.FechaYHoraDelHistorico = DateTime.Now;
            historicoInventario.TipoDeModificacion = Model.TipoModificacionHistorico.TipoCreacion;
            historicoInventario.Id_Inventario = itemDelInventario.Id;

            ElContextoBD.HistoricoInventario.Add(historicoInventario);
            ElContextoBD.SaveChanges();

        }
        public List<Model.Inventario> ObtengaElInventario()
        {
            var resultado = from inventario in ElContextoBD.Inventarios select inventario;
            return resultado.ToList();
        }
        public void EditeElItem(Model.Inventario itemInventario)
        {
            Model.HistoricoInventario historicoInventario = new Model.HistoricoInventario();
            Model.Inventario ItemAModificar = ObtenerItemPorId(itemInventario.Id);
            ItemAModificar.NombreDelItem = itemInventario.NombreDelItem;
            ItemAModificar.CategoriaDelItem = itemInventario.CategoriaDelItem;
            ItemAModificar.Precio = itemInventario.Precio;

            ElContextoBD.Inventarios.Update(ItemAModificar);
            ElContextoBD.SaveChanges();
            historicoInventario.NombreDelUsuario = itemInventario.ModificadoPor;
            historicoInventario.FechaYHoraDelHistorico = DateTime.Now;
            historicoInventario.TipoDeModificacion = Model.TipoModificacionHistorico.TipoEdicion;
            historicoInventario.Id_Inventario = itemInventario.Id;

            ElContextoBD.HistoricoInventario.Add(historicoInventario);
            ElContextoBD.SaveChanges();

        }
        public Model.Inventario ObtenerItemPorId(int idInventario)
        {
            Model.Inventario resultado;
            resultado = ElContextoBD.Inventarios.Find(idInventario);
            return resultado;
        }

        public List<Model.HistoricoInventario> ObtengaElHistorialDeUnItem(int idInventario)
        {
            var lista = from itemInventario in ElContextoBD.HistoricoInventario
                        where itemInventario.Id_Inventario == idInventario
                        select itemInventario;
            return (List<Model.HistoricoInventario>)lista.ToList();
        }

        public List<AjusteDeInventarios> ObtengaElHistorialDeAjustes(int idInventario)
        {

            var lista = from itemInventario in ElContextoBD.AjusteDeInventarios
                        where itemInventario.Id_Inventario == idInventario
                        select itemInventario;
            return (List<Model.AjusteDeInventarios>)lista.ToList();

        }

        public void AgregueUnAjuste(Model.AjusteDeInventarios ajusteDeInventarios)
        {

            ajusteDeInventarios.FechaDelAjusteDeInventarios = DateTime.Now;
            ElContextoBD.Add(ajusteDeInventarios);
            ElContextoBD.SaveChanges();
            ActualiceLaCantidadDelItem(ajusteDeInventarios);

        }
        public void ActualizarInventario(Model.Inventario inventario)
        {
            ElContextoBD.Inventarios.Update(inventario);
            ElContextoBD.SaveChanges();
        }

        public void ActualiceLaCantidadDelItem( Model.AjusteDeInventarios ajusteInventarios)
        {
            Model.Inventario inventario = ObtenerItemPorId(ajusteInventarios.Id_Inventario);

            if(ajusteInventarios.TipoDeAjuste == TipoAjuste.TipoAumento)
            {
                inventario.CantidadDelItem += ajusteInventarios.Ajuste;
            }
            else
            {
                inventario.CantidadDelItem-= ajusteInventarios.Ajuste;
            }
            ElContextoBD.Update(ajusteInventarios);
            ElContextoBD.SaveChanges();

        }

        public bool SePuedeAjustar(Model.AjusteDeInventarios elAjuste)
        {
            Model.Inventario elItemDeInventario = ObtenerItemPorId(elAjuste.Id_Inventario);


  
            if (elAjuste.TipoDeAjuste == TipoAjuste.TipoDisminuye)
            
            {
                if (elItemDeInventario.CantidadDelItem - elAjuste.Ajuste < 0)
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
   
    
