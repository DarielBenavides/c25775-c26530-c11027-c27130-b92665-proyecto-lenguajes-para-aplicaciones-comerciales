using System.ComponentModel.DataAnnotations;

namespace PuestoDeVentas.Model
{
    public enum EstadoDeAperturaCaja
    {
        [Display(Name = "Abierta")]
        elEstadoAbierto = 1,

        [Display(Name = "Cerrada")]
        elEstadoCerrado = 2,
    }
}
