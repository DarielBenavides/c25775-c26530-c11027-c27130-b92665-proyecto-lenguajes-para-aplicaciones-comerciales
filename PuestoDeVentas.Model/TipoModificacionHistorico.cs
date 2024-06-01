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
        elTipoCreacion = 1,

        [Display(Name = "Edición")]
        elTipoEdicion = 2,

       
    }
}
