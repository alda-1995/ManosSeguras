using Services.ViewModels;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Services.Interface
{
    public interface IAccount
    {
        Task<(bool result, string message)> AddProfileMember(ProfileViewModel profileView, string idUser);

        Task<(bool result, string message)> UpdateProfileMember(DetailsProfileUserViewModel detailsProfileUser);
        Task<DetailsProfileUserViewModel?> GetProfileByUserId(string userId);

        Task<(bool result, string message)> UpdateImage(byte[]? imgByte, string idUser);
    }
}
