using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PuestoDeVentas.Model
{
    public class CambioDeClave
    {
        [Required(ErrorMessage = "El nombre de usuario es obligatorio, no debe quedar vacío.")]
        [Display(Name = "Nombre de usuario")]
        public string elNombreDelUsuario { get; set; }

        [Required(ErrorMessage = "La clave es requerida.")]
        [DataType(DataType.Password)]
        [Display(Name = "Clave nueva")]
        public string laClaveNueva { get; set; }

        [Required(ErrorMessage = "La confirmación de clave es requerida.")]
        [DataType(DataType.Password)]
        [Display(Name = "Confirmar clave nueva")]
        [Compare("laClaveNueva", ErrorMessage = "Las contraseñas no coinciden.")]
        public string ConfirmarLaClave { get; set; }
    }
}
