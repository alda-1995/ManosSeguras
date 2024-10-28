using DB;
using DB.Helpers;
using DB.Models;
using Microsoft.EntityFrameworkCore;
using Services.Interface;
using Services.ViewModels;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Services.Servicio
{
    public class SocialService : ISocial
    {
        private readonly BdContext _bdContext;
        public SocialService(BdContext bdContext)
        {
            _bdContext = bdContext;
        }

        public async Task<List<SocialViewModel>> GetSocialsProfile(int idProfile)
        {
            try
            {
                return await _bdContext.SocialProfiles.Where(s => s.ProfileId == idProfile).Select(s => new SocialViewModel
                {
                    Id = s.Id,
                    Platform = s.Platform,
                    Url = s.Url
                }).ToListAsync();
            }
            catch (Exception ex)
            {
                return new List<SocialViewModel>();
            }
        }

        public async Task<(bool result, string message)> UpdateOrCreateListSocials(List<SocialViewModel> socialListView, int idProfile)
        {
            try
            {
                var anySocialsProfile = await _bdContext.SocialProfiles.Where(s => s.ProfileId == idProfile).AnyAsync();
                if (anySocialsProfile) {
                    var socialsProfile = socialListView.Select(social => new SocialProfile
                    {
                        Id = social.Id,
                        Platform = social.Platform,
                        Url = social.Url,
                        ProfileId = idProfile
                    });
                    _bdContext.SocialProfiles.UpdateRange(socialsProfile);
                } else {
                    var socialsProfile = socialListView.Select(social => new SocialProfile
                    {
                        Platform = social.Platform,
                        Url = social.Url,
                        ProfileId = idProfile
                    });
                    await _bdContext.SocialProfiles.AddRangeAsync(socialsProfile);
                }

                await _bdContext.SaveChangesAsync();
                return (true, ConstMessage.Updated);
            }
            catch (Exception ex)
            {
                return (false, ConstMessage.NoSaved);
            }
        }
    }
}
