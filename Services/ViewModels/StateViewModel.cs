using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Services.ViewModels
{
    public class StateViewModel
    {
        public int Id { get; set; }
        [MaxLength(350)]
        [Required(ErrorMessage = "El nombre es obligatorio.")]
        public string Name { get; set; }
        [MaxLength(350)]
        [Required(ErrorMessage = "La abreviación es obligatoria.")]
        public string Abbreviation { get; set; }
        public bool IsActive { get; set; }

        public List<MunicipalitieViewModel> Municipalities { get; set; }
    }
}