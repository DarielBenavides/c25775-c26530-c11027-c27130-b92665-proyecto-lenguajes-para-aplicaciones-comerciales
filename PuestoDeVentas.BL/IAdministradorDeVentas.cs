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
        void RegistrarVenta(string nombreCliente, int usuarioId, int aperturaCajaId, List<Tuple<int, int>> items);
        void EliminarItemDeVenta(int ventaId, int inventarioId);
        void AplicarDescuento(int ventaId, int porcentajeDescuento);
        void TerminarVenta(int ventaId, TipoPago tipoPago);
        int ObtenerUsuarioLogueado();
        int ObtenerAperturaCaja();
        void AgregarItemDeInventario(Model.Inventario item);

    }
}
