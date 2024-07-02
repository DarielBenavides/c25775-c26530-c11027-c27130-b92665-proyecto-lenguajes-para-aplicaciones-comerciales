using PuestoDeVentas.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PuestoDeVentas.BL
{
    public interface IAdministradorDeVentas
    {
        public void RegistraVenta(Model.Ventas venta, int idCaja);
        public void ActualizarCaja(Model.AperturasCaja caja, int id);

        void ApregarElItemAVenta(Model.DetallesVenta detalleVentas);
        Model.Ventas ObtenerLaVenta(int id);
        List<Model.DetallesVenta> ObtenerListaDeItemDeUnaVenta(int idVenta);
        List<Model.DetallesVenta> ObtengaLaListaDeVentas();
        List<Model.Ventas> ObtengaLaListaTotalDeVentas();
        void TerminarVenta(Model.Ventas venta, int id);
        Model.Ventas ObtenerVentaPorId(int Id);
        Model.DetallesVenta ObtenerDetalleVentaPorId(int Id);
        void EliminarItemDeVenta(int id);
        public Model.AperturasCaja ObtenLaCajaDelUsuarioPorIdCaja(int idCaja);

    }
}
