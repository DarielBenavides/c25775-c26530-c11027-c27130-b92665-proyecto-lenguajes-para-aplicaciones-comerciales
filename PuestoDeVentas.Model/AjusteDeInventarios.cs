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
        public int Id_AjusteInventarios { get; set; }


        [ForeignKey("Id_Inventario")]
        public int Id_Inventario { get; set;}


        [Display(Name = "Cantidad Actual")]
        [Column("CantidadActual")]
        public int laCantidadActual { get; set;}

        [Display(Name = "Nuevo Ajuste")]
        [Column("Ajuste")]
        [RegularExpression(@"^\d+$", ErrorMessage = "El campo \"Nuevo Ajuste\" debe ser un número entero válido.")]
        [Required(ErrorMessage = "El campo \"Nuevo Ajuste\" no puede quedar vacío ")]
        public int elAjuste {  get; set; }

        [Column("Tipo")]
        [Display(Name = "Tipo de Ajuste")]
        public TipoAjuste elTipoDeAjuste { get; set; }

        [Column("Observaciones")]
        [Display(Name = "Observaciones")]
        [Required(ErrorMessage = "El campo \"Observaciones\" no puede quedar vacío ")]
        public string lasObservaciones { get; set; }


        [Display(Name = "Nombre de usuario")]
        [ForeignKey("UserId")]
        public string UserId { get; set; }
        [Display(Name = "Fecha del ajuste")]
        [Column("Fecha")]
        public DateTime laFechaDelAjusteDeInventarios { get; set; }

        public AjusteDeInventarios() { 
        
        }
    }
}
