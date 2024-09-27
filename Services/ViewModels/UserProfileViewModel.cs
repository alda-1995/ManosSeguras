using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Services.ViewModels
{
    public class UserProfileViewModel
    {
        public string Id { get; set; }
        public string FullName { get; set; }
        public byte[]? ImageUrl { get; set; }
    }
}
