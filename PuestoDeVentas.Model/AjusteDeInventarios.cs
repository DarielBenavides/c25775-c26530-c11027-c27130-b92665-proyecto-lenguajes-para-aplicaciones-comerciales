using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PuestoDeVentas.Model
{
    public class AjusteDeInventarios
    {
        [Key]
        [Column("Id")]
        public int IdAjusteInventarios { get; set; }


        [ForeignKey("IdInventario")]
        [Column("Id_Inventario")]

        public int Id_Inventario { get; set;}

        [Required(ErrorMessage = "El campo \"Cantidad\" no puede quedar vacío")]
        [Display(Name = "Cantidad Actual")]
        [Column("CantidadActual")]
        public int CantidadActual { get; set;}

        [Display(Name = "Nuevo Ajuste")]
        [Column("Ajuste")]
        [RegularExpression(@"^\d+$", ErrorMessage = "El campo \"Nuevo Ajuste\" debe ser un número entero válido.")]
        [Required(ErrorMessage = "El campo \"Nuevo Ajuste\" no puede quedar vacío ")]
        public int Ajuste {  get; set; }

        [Column("Tipo")]
        [Display(Name = "Tipo de Ajuste")]
        public TipoAjuste TipoDeAjuste { get; set; }

        [Column("Observaciones")]
        [Display(Name = "Observaciones")]
        [Required(ErrorMessage = "El campo \"Observaciones\" no puede quedar vacío ")]
        public string Observaciones { get; set; }


        [Display(Name = "Nombre de usuario")]
        [ForeignKey("UserId")]
        public string UserId { get; set; }
        [Display(Name = "Fecha del ajuste")]
        [Column("Fecha")]
        public DateTime FechaDelAjusteDeInventarios { get; set; }

        public AjusteDeInventarios() { 
        
        }
    }
}
