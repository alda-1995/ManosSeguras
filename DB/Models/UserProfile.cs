using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DB.Models
{
    [NotMapped]
    public class UserProfile
    {
        [Key]
        public string UserId { get; set; }
        [MaxLength(500)]
        public string Description { get; set; }
        [MaxLength(15)]
        public string PhoneNumber { get; set; }
        [MaxLength (255)]
        public string Address { get; set; }
        public bool ShowPhoneNumberPublicly { get; set; }
        public bool ShowAddressPublicly { get; set; }

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public virtual ApplicationUser User { get; set; }
    }
}
