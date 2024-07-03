using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Infrastructure;
using PuestoDeVentas.DA;
using PuestoDeVentas.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PuestoDeVentas.BL
{
    public class AdministradorDeVentas : IAdministradorDeVentas
    {

        private PuestoDeVentas.DA.DBContexto ElContextoBD;

        public AdministradorDeVentas(PuestoDeVentas.DA.DBContexto contexto)
        {
            ElContextoBD = contexto;
        }
        public List<Model.AperturasCaja> ObtengaLaListaDeCajas()
        {
            var resultado = from apertura in ElContextoBD.AperturasDeCaja select apertura;
            return resultado.ToList();
        }

        public List<Model.Ventas> ObtengaLaListaTotalDeVentas()
        {
            var resultado = from venta in ElContextoBD.Ventas select venta;
            return resultado.ToList();
        }
        public List<Model.AperturasCaja> ObtengaLaListaDeCajasAbiertas(string nombreUsuario)
        {
            var lista = from item in ObtengaLaListaDeCajas()
                        where item.EstadoDeLaCaja == Model.EstadoDeAperturaCaja.EstadoAbierto
                        && item.UserId == nombreUsuario
                        select item;
            return (List<Model.AperturasCaja>)lista.ToList();
        }
        public bool PuedeRealizarVentas(string usuario)
        {
            if (ObtengaLaListaDeCajasAbiertas(usuario) != null)
            {
                return true;
            }
            return false;
        }
     
        public Model.AperturasCaja ObtenLaCajaDelUsuarioPorIdCaja(int idCaja)
        {
            return ElContextoBD.AperturasDeCaja
     .FirstOrDefault(c => c.EstadoDeLaCaja == Model.EstadoDeAperturaCaja.EstadoAbierto && c.Id == idCaja);

        }
        public Model.Inventario ObtenerItemPorId(int idInventario)
        {
            Model.Inventario resultado;
            resultado = ElContextoBD.Inventarios.Find(idInventario);
            return resultado;
        }
        public Model.Ventas ObtenerLaVenta(int idVentas)
        {
            Model.Ventas ventas;
            ventas = ElContextoBD.Ventas.Where(u => u.IdVentas == idVentas && u.EstadoDeVenta == EstadoDeVenta.EstadoDeVentaProceso).FirstOrDefault();
            return ventas;
        }

        public void AgregarElItemAVenta(Model.DetallesVenta detalleVentas)
        {
            Model.Inventario itemAgregado = ObtenerItemPorId(detalleVentas.Id_Inventario);
            detalleVentas.Nombre = itemAgregado.NombreDelItem;
            ElContextoBD.VentaDetalles.Add(detalleVentas);
            ElContextoBD.SaveChanges();

            Model.Ventas ventaAactualizar = ObtenerVentaPorId(detalleVentas.Id_Venta);
            ventaAactualizar.SubTotal += detalleVentas.Precio * detalleVentas.Cantidad;
            ventaAactualizar.MontoDeDescuento += detalleVentas.MontoDesCuento;
            ventaAactualizar.TotalDeLaVenta += detalleVentas.Monto- detalleVentas.MontoDesCuento;
            ElContextoBD.Ventas.Update(ventaAactualizar);
            ElContextoBD.SaveChanges();


        }
        public void ActualizarCaja(Model.AperturasCaja caja, int idVenta)
        {
            Model.Ventas venta = ObtenerVentaPorId(idVenta);
            
            if (venta.TipoDePago == TipoPago.TipoPagoTarjeta)
            {
                caja.Tarjeta += venta.TotalDeLaVenta;
            }
            else if (venta.TipoDePago == TipoPago.TipoPagoSINPE)
            {
                caja.Sinpe += venta.TotalDeLaVenta;
            }
            else if (venta.TipoDePago == TipoPago.TipoPagoEfectivo)
            {
                caja.Efectivo += venta.TotalDeLaVenta;
            }

            ElContextoBD.AperturasDeCaja.Update(caja);
            ElContextoBD.SaveChanges();
        }
      

        public void RegistraVenta(Model.Ventas venta, int idCaja)
        {
            Model.AperturasCaja caja = ObtenLaCajaDelUsuarioPorIdCaja(idCaja);
            if (caja != null)
            {
                venta.FechaDeLaVenta = DateTime.Now;
                venta.IdAperturaDeCaja = caja.Id;
                venta.EstadoDeVenta = Model.EstadoDeVenta.EstadoDeVentaProceso;
                venta.MontoDeDescuento = 0;
                venta.TotalDeLaVenta = 0;
                venta.SubTotal = 0;
                venta.TipoDePago = 0;
                venta.PorcentajeDeDescuento = 0;
                ElContextoBD.Ventas.Add(venta);
                ElContextoBD.SaveChanges();
            }
            else
            {
                throw new Exception("No puede inicar una venta porque no tiene una caja abierta.");
            }
        }
        public List<Model.DetallesVenta> ObtengaLaListaDeVentas()
        {
            var resultado = from venta in ElContextoBD.VentaDetalles select venta;
            return resultado.ToList();
        }
        public List<Model.DetallesVenta> ObtenerListaDeItemDeUnaVenta(int idVenta)
        {
            var lista = from item in ObtengaLaListaDeVentas()
                        where item.Id_Venta == idVenta
                        select item;
            return (List<Model.DetallesVenta>)lista.ToList();
        }
        public Model.Ventas ObtenerVentaPorId(int Id)
        {
            Model.Ventas resultado;
            resultado = ElContextoBD.Ventas.Find(Id);
            return resultado;
        }
        public Model.DetallesVenta ObtenerDetalleVentaPorId(int Id)
        {
            Model.DetallesVenta resultado;
            resultado = ElContextoBD.VentaDetalles.Find(Id);
            return resultado;
        }
        public void TerminarVenta(Model.Ventas venta, int id)
        {
            decimal subtotal = venta.SubTotal;
            decimal porcentajeDeDescuento = venta.PorcentajeDeDescuento;
            decimal montoDelDescuento = subtotal * (porcentajeDeDescuento / 100);
            Model.Ventas ventaAterminar = ObtenerVentaPorId(id);

            ventaAterminar.EstadoDeVenta = Model.EstadoDeVenta.EstadoDeVentaTerminada;
            ventaAterminar.TipoDePago= venta.TipoDePago;

            ventaAterminar.PorcentajeDeDescuento = venta.PorcentajeDeDescuento;
            ventaAterminar.MontoDeDescuento = montoDelDescuento;  
            ventaAterminar.TotalDeLaVenta = venta.SubTotal - montoDelDescuento;

            // Obtener los detalles de la venta
            List<Model.DetallesVenta> detallesVenta = ObtenerListaDeItemDeUnaVenta(id);

            // Actualizar las cantidades en el inventario
            foreach (var detalle in detallesVenta)
            {
                Model.Inventario item = ObtenerItemPorId(detalle.Id_Inventario);
                if (item != null)
                {
                    item.CantidadDelItem -= detalle.Cantidad;
                    ElContextoBD.Inventarios.Update(item);
                }
            }

            ElContextoBD.Ventas.Update(ventaAterminar);
            ElContextoBD.SaveChanges();

        }
        public void EliminarItemDeVenta(int id)
        {
            
            var detalleVenta = ElContextoBD.VentaDetalles.SingleOrDefault(dv => dv.Id == id);
            if (detalleVenta == null)
            {
                throw new Exception("No se pudo encontrar el ítem de venta.");
            }

            ElContextoBD.VentaDetalles.Remove(detalleVenta);

            ElContextoBD.SaveChanges();
            
        }


    }
}

