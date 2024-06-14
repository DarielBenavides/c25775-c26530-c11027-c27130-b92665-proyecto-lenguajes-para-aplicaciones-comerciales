using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using PuestoDeVentas.DA;
using PuestoDeVentas.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PuestoDeVentas.BL
{
    public class AdministradorDeVentas:IAdministradorDeVentas
    {

        private readonly PuestoDeVentas.DA.DBContexto ElContextoBD;

        public AdministradorDeVentas(PuestoDeVentas.DA.DBContexto contexto)
        {
            ElContextoBD = contexto;
        }

        public void RegistrarVenta(string nombreCliente, int usuarioId, int aperturaCajaId, List<Tuple<int, int>> items)
        {
            var aperturaDeCaja = ElContextoBD.AperturasDeCaja.FirstOrDefault(a => a.Id == aperturaCajaId && a.Id == usuarioId && a.elEstadoDeLaCaja == EstadoDeAperturaCaja.elEstadoAbierto);
            if (aperturaDeCaja == null)
            {
                throw new InvalidOperationException("No hay una apertura de caja abierta para este usuario.");
            }

            var venta = new Ventas
            {
                elNombreDelCliente = nombreCliente,
                laFechaDeLaVenta = DateTime.Now,
                elTotalDeLaVenta = 0, 
                elSubTotal = 0,
                elPorcentajeDeDescuento = 0,
                elMontoDeDescuento = 0,
                elEstadoDeVenta = EstadoDeVenta.elEstadoDeVentaProceso 
            };

            ElContextoBD.Ventas.Add(venta);
            ElContextoBD.SaveChanges();

            double subtotal = 0;

            foreach (var item in items)
            {
                int inventarioId = item.Item1;
                int cantidad = item.Item2;

                var inventario = ElContextoBD.Inventarios.FirstOrDefault(i => i.Id == inventarioId);
                if (inventario == null || inventario.laCantidadDelItem < cantidad)
                {
                    throw new InvalidOperationException("Item de inventario no disponible o cantidad insuficiente.");
                }

                var detalleVenta = new DetallesVenta
                {
                    VentaId = venta.Id_Ventas,
                    InventarioId = inventarioId,
                    Cantidad = cantidad,
                    SubTotal = inventario.Precio * cantidad
                };

                ElContextoBD.DetallesVenta.Add(detalleVenta);
                subtotal += detalleVenta.SubTotal;
            }

            venta.elSubTotal = subtotal;
            venta.elTotalDeLaVenta = subtotal; 
            ElContextoBD.SaveChanges();
        }

        public void EliminarItemDeVenta(int ventaId, int inventarioId)
        {
            var venta = ElContextoBD.Ventas.FirstOrDefault(v => v.Id_Ventas == ventaId);
            if (venta == null)
            {
                throw new InvalidOperationException("Venta no encontrada.");
            }

            var detalleVenta = ElContextoBD.DetallesVenta.FirstOrDefault(d => d.VentaId == ventaId && d.InventarioId == inventarioId);
            if (detalleVenta == null)
            {
                throw new InvalidOperationException("Item de inventario no encontrado en la venta.");
            }

            venta.elSubTotal -= detalleVenta.SubTotal;
            venta.elTotalDeLaVenta = venta.elSubTotal - venta.elMontoDeDescuento;

            ElContextoBD.DetallesVenta.Remove(detalleVenta);
            ElContextoBD.SaveChanges();
        }

        public void AplicarDescuento(int ventaId, int porcentajeDescuento)
        {
            var venta = ElContextoBD.Ventas.FirstOrDefault(v => v.Id_Ventas == ventaId);
            if (venta == null)
            {
                throw new InvalidOperationException("Venta no encontrada.");
            }

            venta.elPorcentajeDeDescuento = porcentajeDescuento;
            venta.elMontoDeDescuento = venta.elSubTotal * (porcentajeDescuento / 100.0);
            venta.elTotalDeLaVenta = venta.elSubTotal - venta.elMontoDeDescuento;

            ElContextoBD.SaveChanges();
        }

        public void TerminarVenta(int ventaId, TipoPago tipoDePago)
        {
            var venta = ElContextoBD.Ventas.FirstOrDefault(v => v.Id_Ventas == ventaId);
            if (venta == null)
            {
                throw new InvalidOperationException("Venta no encontrada.");
            }

            if (venta.elEstadoDeVenta != EstadoDeVenta.elEstadoDeVentaProceso)
            {
                throw new InvalidOperationException("La venta ya está terminada o en un estado no válido para terminar.");
            }

            // Actualizar el inventario
            var detallesVenta = ElContextoBD.DetallesVenta.Where(d => d.VentaId == ventaId).ToList();
            foreach (var detalle in detallesVenta)
            {
                var inventario = ElContextoBD.Inventarios.FirstOrDefault(i => i.Id == detalle.InventarioId);
                if (inventario != null)
                {
                    inventario.laCantidadDelItem -= detalle.Cantidad;
                }
            }

            venta.elEstadoDeVenta = EstadoDeVenta.elEstadoDeVentaTerminada;
            venta.elTipoDePago = tipoDePago;

            ElContextoBD.SaveChanges();
        }

        public int ObtenerUsuarioLogueado()
        {
            var userName = "UsuarioId"; 

            var usuario = ElContextoBD.Usuarios.FirstOrDefault(u => u.elNombreDelUsuario == userName);
            if (usuario == null)
            {
                throw new InvalidOperationException("El usuario logueado no existe en la base de datos.");
            }

            return usuario.Id_Usuario;
        }

        public int ObtenerAperturaCaja()
        {
            int userId = ObtenerUsuarioLogueado();
            var aperturaDeCaja = ElContextoBD.AperturasDeCaja.FirstOrDefault(a => a.Id == userId && a.elEstadoDeLaCaja == EstadoDeAperturaCaja.elEstadoAbierto);
            if (aperturaDeCaja != null)
            {
                return aperturaDeCaja.Id;
            }
            throw new InvalidOperationException("No hay una apertura de caja abierta para este usuario.");
        }

        public void AgregarItemDeInventario(Model.Inventario item)
        {
            ElContextoBD.Inventarios.Add(item);
            ElContextoBD.SaveChanges();
        }

    }
}

