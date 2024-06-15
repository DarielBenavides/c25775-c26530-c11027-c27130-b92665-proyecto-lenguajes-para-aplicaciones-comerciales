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
        void RegistraVenta(Model.Ventas venta, string user);
        Model.AperturasCaja ObtenLaCajaDelUsuario(string user);
        void ApregarElItemAVenta(Model.DetallesVenta detalleVentas);
        Model.Ventas ObtenerLaVenta(int id);
        List<Model.DetallesVenta> ObtenerListaDeItemDeUnaVenta(int idVenta);
        List<Model.DetallesVenta> ObtengaLaListaDeVentas();
        List<Model.Ventas> ObtengaLaListaTotalDeVentas();
        void TerminarVenta(Model.Ventas venta, int id);
        Model.Ventas ObtenerVentaPorId(int Id);
        Model.DetallesVenta ObtenerDetalleVentaPorId(int Id);
        void EliminarItemDeVenta(int id);



    }
}
