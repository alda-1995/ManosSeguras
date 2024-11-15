using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Services.ViewModels
{
    public class ReportProfileViewModel
    {
        [Required(ErrorMessage = "El correo es obligatorio.")]
        [EmailAddress(ErrorMessage = "El correo es inválido")]
        public string Email { get; set; }

        [MaxLength(1000)]
        [Required(ErrorMessage = "El motivo es obligatorio.")]
        public string Reason { get; set; }

        [Required(ErrorMessage = "El username es obligatorio.")]
        public string Username { get; set; }
    }
}