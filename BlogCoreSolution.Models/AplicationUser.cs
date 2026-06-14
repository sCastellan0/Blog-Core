using Microsoft.AspNetCore.Identity;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;
using System.Timers;

namespace BlogCoreSolution.Models
{
    public class AplicationUser : IdentityUser
    {
        [Required(ErrorMessage="El nombre es obligatorio")]
        public string Nombre { get; set; }
        [Required(ErrorMessage = "La dirección es obligatoria")]
        public string Direccion { get; set; }
        [Required(ErrorMessage = "La ciudad es obligatoria")]
        public string Ciudad { get; set; }
        [Required(ErrorMessage = "El pais es obligatorio")]
        public string Pais { get; set; }

    }
}
