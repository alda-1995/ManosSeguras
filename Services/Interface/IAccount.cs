using Services.ViewModels;

namespace Services.Interface
{
    public interface IAccount
    {
        Task<(bool result, string message)> AddProfileMember(ProfileViewModel profileView, string idUser);
        Task<(bool result, string message)> UpdateProfileMember(ProfileViewModel profileView, string username);
        Task<DetailsProfileUserViewModel?> GetProfileByUserName(string username);
        Task<(bool result, string message)> UpdateImage(byte[]? imgByte, string idUser);
        Task<bool> ProfileExists(string idUser);
        Task<List<DetailsProfileUserViewModel>> GetUsersNewWeekend();
        Task<PaginateProfileUsersViewModel> FilterProfilesPaginate(FilterProfilesViewModel filterProfiles, int pageSize);
        Task<List<DetailsProfileUserViewModel>> FilterProfilesRandom(int total, string? municipalitieSlug);
        Task<(bool result, string message)> UpdateStatusProfile(bool isActive, string username);
    }
} 