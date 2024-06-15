using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PuestoDeVentas.Model
{
    public class Inventario
    {
        [Key]
        [Column("Id")]
        public int Id { get; set; }

        [Column("Nombre")]
        [Display(Name = "Nombre")]
        [Required(ErrorMessage = "El campo \"Nombre\" no puede quedar vacío ")]
        public string elNombreDelItem { get; set; }

        [Column("Categoria")]
        [Display(Name = "Categoria")]
        public CategoriaItem laCategoriaDelItem { get; set; }

        [Column("Cantidad")]
        [Display(Name = "La cantidad de Item")]
        public int laCantidadDelItem { get; set; }

        [RegularExpression(@"^\d+$", ErrorMessage = "El campo \"Precio\" debe ser un número entero válido.")]
        [Column("Precio", TypeName = "money")]
        [Display(Name = "Precio")]
        [Required(ErrorMessage = "El campo \"Precio\" no puede quedar vacío ")]
        [DisplayFormat(DataFormatString = "{0:C}", ApplyFormatInEditMode = true)]
        public decimal Precio { get; set; }
        [NotMapped]
        public string ModificadoPor { get; set; }
        public Inventario()
        {

        }
    }

   
}
