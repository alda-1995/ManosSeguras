using Services.ViewModels;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Services.Interface
{
    public interface ISocial
    {
        Task<List<SocialViewModel>> GetSocialsProfile(int idProfile);
        Task<(bool result, string message)> UpdateOrCreateListSocials(List<SocialViewModel> socialListView, int idProfile);
    }
}
