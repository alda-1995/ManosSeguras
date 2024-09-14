using Microsoft.AspNetCore.Identity;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DB.Models
{
    public class ApplicationUser : IdentityUser
    {
        [MaxLength(300)]
        public string FullName { get; set; }

        public virtual UserProfile Profile { get; set; }
    }
}
