using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Reflection.Metadata;
using System.Text;
using System.Threading.Tasks;

namespace DB.Models
{
    public class UserProfile
    {
        [Key]
        public int Id { get; set; }
        [MaxLength(4000)]
        public string? Description { get; set; }
        [MaxLength(15)]
        public string? PhoneNumber { get; set; }
        [MaxLength (255)]
        public string? Address { get; set; }
        public bool ShowPhoneNumberPublicly { get; set; }
        public bool ShowAddressPublicly { get; set; }
        public DateTime CreatedAt { get; set; } = DateTime.Now;
        [Column(TypeName = "decimal(18, 2)")]
        public decimal? MinPrice { get; set; }
        [Column(TypeName = "decimal(18, 2)")]
        public decimal? MaxPrice { get; set; }
        public bool IsActive { get; set; } = true;

        [ForeignKey(nameof(User))]
        public string UserId { get; set; }
        [ForeignKey(nameof(Category))]
        public int CategoryId { get; set; }
        [ForeignKey(nameof(Municipalitie))]
        public int MunicipalitieId {  get; set; }
        public byte[]? ProfileImageUrl { get; set; }
        public virtual ApplicationUser User { get; set; }
        public Category Category { get; set; }
        public Municipalitie Municipalitie { get; set; }
        public ICollection<SocialProfile> SocialProfiles { get; set; } = new List<SocialProfile>();
    }
}