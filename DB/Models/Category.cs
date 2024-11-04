using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DB.Models
{
    public class Category
    {
        [Key]
        public int Id { get; set; }
        [MaxLength(350)]
        public string Name { get; set; }
        [MaxLength(350)]
        public string Slug { get; set; }
        public bool IsActive { get; set; }
        public virtual ICollection<UserProfile> UserProfiles { get; set; } = new List<UserProfile>();
    }
}
