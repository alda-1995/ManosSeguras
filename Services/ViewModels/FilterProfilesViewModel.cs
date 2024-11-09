using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Services.ViewModels
{
    public class FilterProfilesViewModel
    {
        public string Municipalitie {  get; set; }
        public string Category { get; set; }
        public string SearchName { get; set; }
        public int CurrentPage { get; set; } = 1;
    }
}
