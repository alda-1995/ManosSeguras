using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Services.ViewModels
{
    public class DashboardProfileViewModel
    {
        public UserProfileViewModel UserProfile { get; set; }
        public DetailsProfileUserViewModel? DetailsProfileUser { get; set; }
        public List<DetailsProfileUserViewModel> ListUserProfile { get; set; }
    }
}
