using DB.Models;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Services.ViewModels
{
    public class ProfileViewModel
    {
        public string Description { get; set; }
        public string? PhoneNumber { get; set; }
        public string? Address { get; set; }
        public bool ShowPhoneNumberPublicly { get; set; }
        public bool ShowAddressPublicly { get; set; }
        public int CategoryId { get; set; }
    }
}
