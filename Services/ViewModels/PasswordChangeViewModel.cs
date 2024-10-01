using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Services.ViewModels
{
    public class PasswordChangeViewModel
    {
        [Required(ErrorMessage = "La contraseña actual es obligatoria.")]
        [RegularExpression(@"^(?=.*\d)[a-zA-Z0-9]{6,}$", ErrorMessage = "La contraseña debe tener al menos 6 caracteres y contener al menos un dígito.")]
        public string CurrentPassword { get; set; }

        [Required(ErrorMessage = "La contraseña es obligatoria.")]
        [RegularExpression(@"^(?=.*\d)[a-zA-Z0-9]{6,}$", ErrorMessage = "La contraseña debe tener al menos 6 caracteres y contener al menos un dígito.")]
        public string Password { get; set; }

        [Required(ErrorMessage = "Confirmar la contraseña es obligatorio.")]
        [Compare("Password", ErrorMessage = "Las contraseñas no coinciden.")]
        public string ConfirmPassword { get; set; }
    }
}
