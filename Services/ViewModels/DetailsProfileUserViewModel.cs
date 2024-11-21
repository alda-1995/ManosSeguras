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
        public int IdProfile { get; set; }
        public string IdUser { get; set; }
        public string ProfileName { get; set; }
        public string UserName { get; set; }
        public string? Description { get; set; }
        public string? Locality { get; set; }
        public byte[]? ImageUrl { get; set; }
        public string? PhoneNumber { get; set; }
        public string? Address { get; set; }
        public bool ShowPhoneNumberPublicly { get; set; }
        public bool ShowAddressPublicly { get; set; }
        public int CategoryId { get; set; }
        public string CategoryName { get; set; }
        public int MunicipalitieId { get; set; }
        public string MunicipalitieName { get; set; }
        public string? MinPrice { get; set; }
        public string? MaxPrice { get; set; }
        public DateTime CreatedAt { get; set; }
        public bool IsActive { get; set; }
        public List<SocialViewModel> Socials { get; set; }
    }
}
