using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Services.ViewModels
{
    public class FilterProfilesViewModel
    {
        public string Category { get; set; }
        public string SearchName { get; set; }
        public int CurrentPage { get; set; } = 1;
    }
}
