using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Timers;

namespace PuestoDeVentas.BL
{
    public class AdministradorDeCajas: IAdministradorDeCajas
    {
        private PuestoDeVentas.DA.DBContexto ElContextoBD;

        public AdministradorDeCajas(PuestoDeVentas.DA.DBContexto contexto)
        {
            ElContextoBD = contexto;
        }

        public void AbreLaCaja(Model.AperturasCaja cajaApertura)
        {
            bool cajaAbierta = ElContextoBD.AperturasDeCaja.Any(a => a.UserId == cajaApertura.UserId && a.EstadoDeLaCaja == Model.EstadoDeAperturaCaja.EstadoAbierto);
            if (cajaAbierta)
            {
                throw new Exception("Ya tiene una caja abierta");
            }
            else
            {
                cajaApertura.FechaDeInicio = DateTime.Now;
                cajaApertura.EstadoDeLaCaja = Model.EstadoDeAperturaCaja.EstadoAbierto;
                cajaApertura.Tarjeta = 0;
                cajaApertura.Sinpe = 0;
                cajaApertura.Efectivo=0;
                ElContextoBD.AperturasDeCaja.Add(cajaApertura);
                ElContextoBD.SaveChanges();
            }
        }
        public List<Model.AperturasCaja> ObtengaLaListaDeCajas()
        {
            var resultado = from apertura in ElContextoBD.AperturasDeCaja select apertura;
            return resultado.ToList();
        }
        public Model.AperturasCaja ObtenerCajaPorId(int idAperturaCaja)
        {

            Model.AperturasCaja resultado;
            resultado = ElContextoBD.AperturasDeCaja.Find(idAperturaCaja);
            return resultado;
            
        }
        public void CerrarCaja(Model.AperturasCaja aperturaCaja)
        {
            Model.AperturasCaja cajaAcerrar = ObtenerCajaPorId(aperturaCaja.Id);
            cajaAcerrar.FechaDeCierre = DateTime.Now;
            cajaAcerrar.EstadoDeLaCaja = Model.EstadoDeAperturaCaja.EstadoCerrado;
            ElContextoBD.AperturasDeCaja.Update(cajaAcerrar);
            ElContextoBD.SaveChanges();

        }
        public List<Model.AperturasCaja> ObtengaLaListaDeCajasAbiertas(string nombreUsuario)
        {
            var lista = from itemListaCajas in ObtengaLaListaDeCajas()
                        where itemListaCajas.EstadoDeLaCaja == Model.EstadoDeAperturaCaja.EstadoAbierto
                        && itemListaCajas.UserId == nombreUsuario 
                        select itemListaCajas;
            return (List<Model.AperturasCaja>)lista.ToList();
        }
        public bool ElUsuarioTieneUnaCajaAbierta(string usuarioId)
        {
            return ElContextoBD.AperturasDeCaja.Any(a => a.UserId == usuarioId && a.EstadoDeLaCaja == Model.EstadoDeAperturaCaja.EstadoAbierto);
        }

    }

}

