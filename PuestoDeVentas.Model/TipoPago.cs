using System.ComponentModel.DataAnnotations;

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
