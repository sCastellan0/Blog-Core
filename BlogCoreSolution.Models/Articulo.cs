using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Security.Principal;
using System.Text;

namespace BlogCoreSolution.Models
{
    public class Articulo
    {
        [Key]
        public int Id { get; set; }
        
        [Required (ErrorMessage ="El nombre del articulo es obligatorio")]
        [Display(Name = "Nombre del articulo")]
        public string Nombre { get; set; }

        [Required(ErrorMessage = "La descripción del articulo es obligatorio")]
        [Display(Name = "Descripción del articulo")]
        public string Descripcion { get; set; }


        [Display(Name = "Fecha de creación del articulo")]
        public DateTime FechaCreacion { get; set; } = DateTime.Now;

        [DataType(DataType.ImageUrl)]
        [Display(Name = "Imagen del articulo")]
        public string UrlImagen { get; set; }
        [Required(ErrorMessage = "La categoria es obligatorio")]
        public int CategoriaId { get; set; }
        
        [ForeignKey("CategoriaId")]
        public Categoria Categoria { get; set; }

    }
}
