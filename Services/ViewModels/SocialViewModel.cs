using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Services.ViewModels
{
    public class SocialViewModel
    {
        public int Id { get; set; }
        [MaxLength(300)]
        public string Platform { get; set; }
        [MaxLength(200)]
        [Url(ErrorMessage = "El formato de la URL no es válido.")]
        public string? Url { get; set; }
    }
}