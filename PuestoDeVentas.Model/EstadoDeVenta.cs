using System.ComponentModel.DataAnnotations;

namespace PuestoDeVentas.Model
{
    public enum EstadoDeVenta
    {
        [Display(Name = "Proceso")]
        elEstadoDeVentaProceso = 1,

        [Display(Name = "Terminada")]
        elEstadoDeVentaTerminada = 2,
    }
}
