using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Services.ViewModels
{
    public class HomeDataViewModel
    {
        public List<MunicipalitieViewModel> ListMunicipalitie { get; set; }
        public List<CategoryViewModel> ListCategory { get; set; }
        public List<DetailsProfileUserViewModel> ListProfilesRandom { get; set; }
    }
}
