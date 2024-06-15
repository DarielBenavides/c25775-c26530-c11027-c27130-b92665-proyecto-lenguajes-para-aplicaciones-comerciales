using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PuestoDeVentas.Model
{
    public enum TipoModificacionHistorico
    {
        [Display(Name = "Creación")]
        TipoCreacion = 1,

        [Display(Name = "Edición")]
        TipoEdicion = 2,

       
    }
}
