using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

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
