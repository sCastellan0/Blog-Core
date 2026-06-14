using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace BlogCoreSolution.Models
{
    public class Categoria
    {
        [Key]
        public int Id { get; set; }

        [Required(ErrorMessage = "El nombre de categoría es OBLIGATORIO")]
        [StringLength(60, ErrorMessage = "El nombre no puede tener más de 60 caracteres")]
        [Display(Name="Nombre de Categoría")]
        public string? Nombre { get; set; }
        [Required(ErrorMessage ="El orden de visualizacion es obligatorio")]
        [Display(Name = "Orden de Visualización")]
        [Range(1,10,ErrorMessage = "El valor debe estar entre 1 y 10")]
        public int Orden { get; set; }


        public DateTime FechaCreacion { get; set; } = DateTime.Now;
    }
}
