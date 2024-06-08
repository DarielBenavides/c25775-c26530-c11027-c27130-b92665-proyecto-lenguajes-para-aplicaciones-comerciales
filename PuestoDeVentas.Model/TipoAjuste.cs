using System.ComponentModel.DataAnnotations;

namespace PuestoDeVentas.Model
{
    public enum TipoAjuste
    {
        [Display(Name = "Aumento")]
        elTipoAumento = 1,

        [Display(Name = "Disminuye")]
        elTipoDisminuye = 2,
    }
}
