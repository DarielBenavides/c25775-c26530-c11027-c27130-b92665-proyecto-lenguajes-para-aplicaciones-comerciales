    using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace PuestoDeVentas.Model
{
    public class Usuario
    {
        [Key]
        [Column("Id_Usuario")]

        public int Id_Usuario { get; set; }

        [Column("NombreDelUsuario")]
        [Required(ErrorMessage = "El campo \"Nombre\"  no puede quedar vacío ")]
        [Display(Name = "Nombre")]
        public string NombreDelUsuario { get; set; }

        [Column("ClaveDelUsuario")]
        [DataType(DataType.Password)]
        [Required(ErrorMessage = "El campo \"Clave\"  no puede quedar vacío ")]
        [Display(Name = "Clave")]
        public string ClaveDelUsuario { get; set; }


        [NotMapped]
        [DataType(DataType.Password)]
        [Required(ErrorMessage = "El campo \"Confirmar clave\"  no puede quedar vacío ")]
        [Display(Name = "Confirmar clave")]
        [Compare("ClaveDelUsuario", ErrorMessage = "Las claves no coinciden.")]
        public string ConfirmarLaClave { get; set; }

        [Column("CorreoElectronico")]
        [EmailAddress(ErrorMessage = "El Correo Electrónico no es válido.")]
        [Required(ErrorMessage = "El campo \"Correo Electrónico\"  no puede quedar vacío ")]
        [Display(Name = "Correo Electrónico")]
        public string CorreoElectronicoDelUsuario { get; set; }

        [Display(Name = "Rol del Usuario")]
        [Column("Rol")]
        public string RolDelUsuaurio { get; set; } = "Usuario Normal";

        public EstadoDeUsuario Estado { get; set; }

        public Usuario()
        {
            
        }
    }
}
