using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PuestoDeVentas.Model
{
    public enum TipoAjuste
    {
        [Display(Name = "Aumento")]
        elTipoAumento = 1,

        [Display(Name = "Disminución")]
        elTipoDisminuye = 2,
    }
}
