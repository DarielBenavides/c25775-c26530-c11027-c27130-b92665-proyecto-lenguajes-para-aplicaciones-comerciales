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
            public string NombreDelItem { get; set; }

            [Column("Categoria")]
            [Display(Name = "Categoria")]
            public CategoriaItem CategoriaDelItem { get; set; }

            [Column("Cantidad")]
            [Display(Name = "La cantidad de Item")]
            public int CantidadDelItem { get; set; }


        [RegularExpression(@"^\d+(\.\d{1,2})?$", ErrorMessage = "El campo \"Precio\" debe ser un número decimal válido.")]
        [Column("Precio")]
        [Display(Name = "Precio")]
        [Required(ErrorMessage = "El campo \"Precio\" no puede quedar vacío ")]
        [DisplayFormat(DataFormatString = "{0:F2}", ApplyFormatInEditMode = true)]
        public decimal Precio { get; set; }
            [NotMapped]
            public string ModificadoPor { get; set; }
            public Inventario()
            {

            }
        }

   
}
