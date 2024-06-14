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

        public void AbreLaCaja(Model.AperturasCaja caja)
        {
            bool cajaAbierta = ElContextoBD.AperturasDeCaja.Any(a => a.UserId == caja.UserId && a.elEstadoDeLaCaja == Model.EstadoDeAperturaCaja.elEstadoAbierto);
            if (cajaAbierta)
            {
                throw new Exception("Ya tiene una caja abierta");
            }
            else
            {
                caja.laFechaDeInicio = DateTime.Now;
                caja.elEstadoDeLaCaja = Model.EstadoDeAperturaCaja.elEstadoAbierto;
                ElContextoBD.AperturasDeCaja.Add(caja);
                ElContextoBD.SaveChanges();
            }
        }
        public List<Model.AperturasCaja> ObtengaLaListaDeCajas()
        {
            var resultado = from c in ElContextoBD.AperturasDeCaja select c;
            return resultado.ToList();
        }
        public Model.AperturasCaja ObtenerCajaPorId(int id)
        {

            Model.AperturasCaja resultado;
            resultado = ElContextoBD.AperturasDeCaja.Find(id);
            return resultado;
            
        }
        public void CerrarCaja(Model.AperturasCaja caja)
        {
            Model.AperturasCaja cajaAcerrar = ObtenerCajaPorId(caja.Id);
            cajaAcerrar.laFechaDeCierre = DateTime.Now;
            cajaAcerrar.elEstadoDeLaCaja = Model.EstadoDeAperturaCaja.elEstadoCerrado;
            ElContextoBD.AperturasDeCaja.Update(cajaAcerrar);
            ElContextoBD.SaveChanges();

        }
        public List<Model.AperturasCaja> ObtengaLaListaDeCajasAbiertas(string username)
        {
            var lista = from item in ObtengaLaListaDeCajas()
                        where item.elEstadoDeLaCaja == Model.EstadoDeAperturaCaja.elEstadoAbierto
                        && item.UserId == username 
                        select item;
            return (List<Model.AperturasCaja>)lista.ToList();
        }
        public bool ElUsuarioTieneUnaCajaAbierta(string userId)
        {
            return ElContextoBD.AperturasDeCaja.Any(a => a.UserId == userId && a.elEstadoDeLaCaja == Model.EstadoDeAperturaCaja.elEstadoAbierto);
        }

    }

}

