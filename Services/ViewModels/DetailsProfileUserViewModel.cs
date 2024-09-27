using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Services.ViewModels
{
    public class DetailsProfileUserViewModel
    {
        public int Id { get; set; }
        public string Description { get; set; }
        public byte[]? ImageUrl { get; set; }
    }
}
