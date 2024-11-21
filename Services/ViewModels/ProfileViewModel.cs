using DB.Models;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Services.Attributes;

namespace Services.ViewModels
{
    public class ProfileViewModel
    {
        [Required(ErrorMessage = "El nombre completo es obligatorio.")]
        [StringLength(300, ErrorMessage = "El maximo de caracteres permitidos son 300")]
        public string ProfileName { get; set; }

        [StringLength(2000, ErrorMessage = "El maximo de caracteres permitidos son 2000")]
        public string? Description { get; set; }

        [StringLength(350, ErrorMessage = "El maximo de caracteres permitidos son 350")]
        public string? Locality { get; set; }
        [StringLength(50, ErrorMessage = "El maximo de caracteres permitidos son 50")]
        public string? PhoneNumber { get; set; }
        [StringLength(250, ErrorMessage = "El maximo de caracteres permitidos son 250")]
        public string? Address { get; set; }
        public bool ShowPhoneNumberPublicly { get; set; }
        public bool ShowAddressPublicly { get; set; }
        [Required(ErrorMessage = "La categoría es obligatoria.")]
        public int CategoryId { get; set; }
        [Required(ErrorMessage = "El municipio es obligatorio.")]
        public int MunicipalitieId { get; set; }
        [RegularExpression(@"^\d+(\.\d{1,2})?$", ErrorMessage = "El precio mínimo debe ser un número decimal con hasta dos decimales.")]
        public string? MinPrice { get; set; }
        [RegularExpression(@"^\d+(\.\d{1,2})?$", ErrorMessage = "El precio máximo debe ser un número decimal con hasta dos decimales.")]
        public string? MaxPrice { get; set; }
    }
}