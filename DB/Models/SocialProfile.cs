using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace DB.Models
{
    public class SocialProfile
    {
        [Key]
        public int Id { get; set; }
        [MaxLength(300)]
        public string Platform { get; set; }
        [MaxLength(200)]
        public string? Url { get; set; }
        [ForeignKey(nameof(UserProfile))]
        public int ProfileId { get; set; }
        public virtual UserProfile UserProfile { get; set; }
    }
}