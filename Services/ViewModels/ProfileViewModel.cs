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
        [Required(ErrorMessage = "La descripción es obligatoria.")]
        [StringLength(500, ErrorMessage = "El maximo de caracteres permitidos son 500")]
        public string Description { get; set; }
        public string? PhoneNumber { get; set; }
        public string? Address { get; set; }
        public bool ShowPhoneNumberPublicly { get; set; }
        public bool ShowAddressPublicly { get; set; }
        [Required(ErrorMessage = "La categoría es obligatoria.")]
        public int CategoryId { get; set; }
        [RegularExpression(@"^\d+(\.\d{1,2})?$", ErrorMessage = "El precio mínimo debe ser un número decimal con hasta dos decimales.")]
        public string? MinPrice { get; set; }
        //[PriceRange("MinPrice", ErrorMessage = "El precio máximo no puede ser menor que el precio mínimo.")]
        public string? MaxPrice { get; set; }
    }
}