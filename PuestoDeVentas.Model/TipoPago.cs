using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PuestoDeVentas.Model
{
    public enum TipoPago
    {
        [Display(Name = "Efectivo")]
        elTipoPagoEfectivo = 1,

        [Display(Name = "Tarjeta")]
        elTipoPagoTarjeta = 2,

        [Display(Name = "SINPE Movil")]
        elTipoPagoSINPE = 3,
    }
}
