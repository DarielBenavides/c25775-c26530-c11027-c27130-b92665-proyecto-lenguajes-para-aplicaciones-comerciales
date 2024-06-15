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
        TipoPagoEfectivo = 1,

        [Display(Name = "Tarjeta")]
        TipoPagoTarjeta = 2,

        [Display(Name = "SINPE Movil")]
        TipoPagoSINPE = 3,
    }
}
