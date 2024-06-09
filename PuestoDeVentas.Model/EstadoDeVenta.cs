using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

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
