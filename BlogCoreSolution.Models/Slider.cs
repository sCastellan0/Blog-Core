using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Security.Principal;
using System.Text;

namespace BlogCoreSolution.Models
{
    public class Slider
    {
        [Key]
        public int Id { get; set; }
        
        [Required (ErrorMessage ="El nombre del slider es obligatorio")]
        [Display(Name = "Nombre del slider")]
        public string Nombre { get; set; }

        [Required(ErrorMessage = "El estado del slider es obligatorio")]
        [Display(Name = "Estado del slider")]
        public bool Estado { get; set; }


        [DataType(DataType.ImageUrl)]
        [Display(Name = "Imagen del articulo")]
        public string UrlImagen { get; set; }

    }
}
