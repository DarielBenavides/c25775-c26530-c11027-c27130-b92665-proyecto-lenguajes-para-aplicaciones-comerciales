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
            var resultado = from c in ElContextoBD.AperturasDeCaja select c;
            return resultado.ToList();
        }

        public List<Model.Ventas> ObtengaLaListaTotalDeVentas()
        {
            var resultado = from c in ElContextoBD.Ventas select c;
            return resultado.ToList();
        }
        public List<Model.AperturasCaja> ObtengaLaListaDeCajasAbiertas(string username)
        {
            var lista = from item in ObtengaLaListaDeCajas()
                        where item.elEstadoDeLaCaja == Model.EstadoDeAperturaCaja.elEstadoAbierto
                        && item.UserId == username
                        select item;
            return (List<Model.AperturasCaja>)lista.ToList();
        }
        public bool PuedeRealizarVentas(string user)
        {
            if (ObtengaLaListaDeCajasAbiertas(user) != null)
            {
                return true;
            }
            return false;
        }
        public Model.AperturasCaja ObtenLaCajaDelUsuario(string user)
        {
            Model.AperturasCaja caja;
            caja = ElContextoBD.AperturasDeCaja
                .Where(u => u.elEstadoDeLaCaja == Model.EstadoDeAperturaCaja.elEstadoAbierto && u.UserId == user)
                .FirstOrDefault();
            return caja;
        }
        public Model.Inventario ObtenerItemPorId(int Id)
        {
            Model.Inventario resultado;
            resultado = ElContextoBD.Inventarios.Find(Id);
            return resultado;
        }
        public Model.Ventas ObtenerLaVenta(int id)
        {
            Model.Ventas ventas;
            ventas = ElContextoBD.Ventas.Where(u => u.Id_Ventas == id && u.elEstadoDeVenta == EstadoDeVenta.elEstadoDeVentaProceso).FirstOrDefault();
            return ventas;
        }
        public void ApregarElItemAVenta(Model.DetallesVenta detalleVentas)
        {

            ElContextoBD.VentaDetalles.Add(detalleVentas);
            ElContextoBD.SaveChanges();

            Model.Ventas ventaAactualizar = ObtenerVentaPorId(detalleVentas.Id_Venta);
            ventaAactualizar.elSubTotal += detalleVentas.Precio * detalleVentas.Cantidad;
            ventaAactualizar.elMontoDeDescuento += detalleVentas.MontoDesCuento;
            ElContextoBD.Ventas.Update(ventaAactualizar);
            ElContextoBD.SaveChanges();


        }
        public void RegistraVenta(Model.Ventas venta, string user)
        {
            Model.AperturasCaja caja = ObtenLaCajaDelUsuario(user);
            if (caja != null)
            {
                venta.laFechaDeLaVenta = DateTime.Now;
                venta.IdAperturaDeCaja = caja.Id;
                venta.elEstadoDeVenta = Model.EstadoDeVenta.elEstadoDeVentaProceso;
                venta.elMontoDeDescuento = 0;
                venta.elTotalDeLaVenta = 0;
                venta.elSubTotal = 0;
                venta.elTipoDePago = 0;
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
            var resultado = from c in ElContextoBD.VentaDetalles select c;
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

            Model.Ventas ventaAterminar = ObtenerVentaPorId(id);

            ventaAterminar.elEstadoDeVenta = Model.EstadoDeVenta.elEstadoDeVentaTerminada;
            ventaAterminar.elTipoDePago= venta.elTipoDePago;
            ventaAterminar.elTotalDeLaVenta = ventaAterminar.elSubTotal;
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

