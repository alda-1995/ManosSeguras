using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Services.ViewModels
{
    public class PaginateProfileUsersViewModel
    {
        public List<DetailsProfileUserViewModel> ListProfileUsers { get; set; }
        public int TotalItems { get; set; }
        public int TotalPages { get; set; }
    }
}
