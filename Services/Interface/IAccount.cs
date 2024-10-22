using Services.ViewModels;

namespace Services.Interface
{
    public interface IAccount
    {
        Task<(bool result, string message)> AddProfileMember(ProfileViewModel profileView, string idUser);

        Task<(bool result, string message)> UpdateProfileMember(DetailsProfileUserViewModel detailsProfileUser);
        Task<DetailsProfileUserViewModel?> GetProfileByUserId(string userId);

        Task<(bool result, string message)> UpdateImage(byte[]? imgByte, string idUser);
        Task<bool> ProfileExists(string idUser);
    }
}
