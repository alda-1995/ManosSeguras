using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Services.ViewModels
{
    public class DetailsProfileUserViewModel
    {
        public int Id { get; set; }
        [Required(ErrorMessage = "La descripción es obligatoria.")]
        [StringLength(500, ErrorMessage = "El maximo de caracteres permitidos son 500")]
        public string Description { get; set; }
        public byte[]? ImageUrl { get; set; }
        public string? PhoneNumber { get; set; }
        public string? Address { get; set; }
        public bool ShowPhoneNumberPublicly { get; set; }
        public bool ShowAddressPublicly { get; set; }
        public int CategoryId { get; set; }
    }
}
