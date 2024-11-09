using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Services.ViewModels
{
    public class MunicipalitieViewModel
    {
        public int Id { get; set; }
        [MaxLength(350)]
        [Required(ErrorMessage = "El nombre del municipio es obligatorio.")]
        public string Name { get; set; }
        [MaxLength(350)]
        [Required(ErrorMessage = "El slug del municipio es obligatorio.")]
        public string Slug { get; set; }
        public bool IsActive { get; set; }
    }
}
