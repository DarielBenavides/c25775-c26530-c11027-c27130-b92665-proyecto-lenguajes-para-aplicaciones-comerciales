    using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace PuestoDeVentas.Model
{
    public class Usuario
    {
        [Key]
        public int Id_Usuario { get; set; }

        [Column("NombreDelUsuario")]
        [Required(ErrorMessage = "El campo \"Nombre de usario\"  no puede quedar vacío ")]
        [Display(Name = "Nombre de usario")]
        public string elNombreDelUsuario { get; set; }

        [Column("ClaveDelUsuario")]
        [DataType(DataType.Password)]
        [Required(ErrorMessage = "El campo \"Clave de usario\"  no puede quedar vacío ")]
        [Display(Name = "Clave de usario")]
        public string laClaveDelUsuario { get; set; }


        [NotMapped]
        [DataType(DataType.Password)]
        [Required(ErrorMessage = "El campo \"Confirmar clave de usario\"  no puede quedar vacío ")]
        [Display(Name = "Confirmar clave de usario")]
        [Compare("laClaveDelUsuario", ErrorMessage = "Las claves no coinciden.")]
        public string ConfirmarLaClave { get; set; }

        [Column("CorreoElectronico")]
        [EmailAddress(ErrorMessage = "El correo electrónico no es válido.")]
        [Required(ErrorMessage = "El campo \"Correo electronico\"  no puede quedar vacío ")]
        [Display(Name = "Correo electronico")]
        public string elCorreoElectronicoDelUsuario { get; set; }

        [Column("Rol")]
        public string elRolDelUsuaurio { get; set; }
        
        public Usuario()
        {
            
        }
    }
}
