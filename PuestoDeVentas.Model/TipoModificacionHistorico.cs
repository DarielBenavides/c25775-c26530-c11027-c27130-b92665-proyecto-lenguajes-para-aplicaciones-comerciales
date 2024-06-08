using System.ComponentModel.DataAnnotations;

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
