using DB;
using DB.Helpers;
using DB.Models;
using Microsoft.EntityFrameworkCore;
using Services.Interface;
using Services.ViewModels;

namespace Services.Servicio
{

    public class AccountService : IAccount
    {
        private readonly BdContext _bdContext;
        public AccountService(BdContext bdContext)
        {
            _bdContext = bdContext;
        }

        public async Task<(bool result, string message)> AddProfileMember(ProfileViewModel profileView, string idUser)
        {
            try
            {
                var profileNew = new UserProfile()
                {
                    Address = profileView.Address,
                    Description = profileView.Description,
                    CategoryId = profileView.CategoryId,
                    MunicipalitieId = profileView.MunicipalitieId,
                    PhoneNumber = profileView.PhoneNumber,
                    ShowAddressPublicly = profileView.ShowAddressPublicly,
                    ShowPhoneNumberPublicly = profileView.ShowPhoneNumberPublicly,
                    MaxPrice = decimal.TryParse(profileView.MaxPrice, System.Globalization.NumberStyles.AllowDecimalPoint, System.Globalization.CultureInfo.InvariantCulture, out var maxPrice) ? (decimal?)Math.Round(maxPrice, 2) : null,
                    MinPrice = decimal.TryParse(profileView.MinPrice, System.Globalization.NumberStyles.AllowDecimalPoint, System.Globalization.CultureInfo.InvariantCulture, out var minPrice) ? (decimal?)Math.Round(minPrice, 2) : null,
                    UserId = idUser
                };
                await _bdContext.UserProfiles.AddAsync(profileNew);
                await _bdContext.SaveChangesAsync();

                return (true, ConstMessage.Saved);
            }
            catch (Exception ex)
            {
                return (false, ConstMessage.NoSaved);
            }
        }

        public async Task<PaginateProfileUsersViewModel> FilterProfilesPaginate(FilterProfilesViewModel filterProfiles, int pageSize)
        {
            try
            {
                var query = _bdContext.UserProfiles
                    .Where(u => u.Category.Slug == filterProfiles.Category && u.Municipalitie.Slug == filterProfiles.Municipalitie).AsQueryable();

                if (!string.IsNullOrEmpty(filterProfiles.SearchName))
                {
                    var searchNameLower = filterProfiles.SearchName.ToLower();
                    query = query.Where(u => u.User.FullName.ToLower().Contains(searchNameLower));
                }

                int totalItems = await query.CountAsync();
                int totalPages = (int)Math.Ceiling((double)totalItems / pageSize);
                int pageNumber = (filterProfiles.CurrentPage - 1) * pageSize;

                var paginatedItems = await query
                .OrderBy(u => u.User.FullName)
                .Skip(pageNumber)
                .Take(pageSize)
                .Select(u => new DetailsProfileUserViewModel
                {
                    IdProfile = u.Id,
                    ProfileName = u.User.FullName,
                    ImageUrl = u.ProfileImageUrl,
                    CategoryName = u.Category.Name,
                    Description = u.Description,
                    UserName = u.User.UserName
                })
                .ToListAsync();

                return new PaginateProfileUsersViewModel
                {
                    ListProfileUsers = paginatedItems,
                    TotalItems = totalItems,
                    TotalPages = totalPages
                };
            }
            catch (Exception ex)
            {
                return new PaginateProfileUsersViewModel();
            }
        }

        public async Task<List<DetailsProfileUserViewModel>> FilterProfilesRandom(int total, string? municipalitieSlug)
        {
            try
            {
                var query = _bdContext.UserProfiles.AsQueryable();

                if (!string.IsNullOrEmpty(municipalitieSlug))
                {
                    query = query.Where(u => u.Municipalitie.Slug == municipalitieSlug);
                }

                var randomProfiles = await query
                    .Select(u => new DetailsProfileUserViewModel
                    {
                        IdProfile = u.Id,
                        ProfileName = u.User.FullName,
                        ImageUrl = u.ProfileImageUrl,
                        CategoryName = u.Category.Name,
                        Description = u.Description,
                        UserName = u.User.UserName
                    })
                    .OrderBy(x => Guid.NewGuid())
                    .Take(total)
                    .ToListAsync();
                return randomProfiles;
            }
            catch (Exception ex)
            {
                return new List<DetailsProfileUserViewModel>();
            }
        }

        public async Task<DetailsProfileUserViewModel?> GetProfileByUserId(string userId)
        {
            try
            {
                var getProfileAccount = await _bdContext.UserProfiles.Where(p => p.UserId == userId)
                    .Select(p => new DetailsProfileUserViewModel
                    {
                        IdProfile = p.Id,
                        Address = p.Address,
                        CategoryId = p.CategoryId,
                        PhoneNumber = p.PhoneNumber,
                        ShowAddressPublicly = p.ShowAddressPublicly,
                        ShowPhoneNumberPublicly = p.ShowPhoneNumberPublicly,
                        Description = p.Description,
                        ImageUrl = p.ProfileImageUrl,
                        MaxPrice = (p.MaxPrice.HasValue) ? p.MaxPrice.Value.ToString("0.00", System.Globalization.CultureInfo.InvariantCulture) : "",
                        MinPrice = (p.MinPrice.HasValue) ? p.MinPrice.Value.ToString("0.00", System.Globalization.CultureInfo.InvariantCulture) : "",
                        ProfileName = p.User.FullName,
                        CategoryName = p.Category.Name,
                        CreatedAt = p.CreatedAt,
                        IdUser = p.User.Id,
                        MunicipalitieId = p.MunicipalitieId,
                        MunicipalitieName = p.Municipalitie.Name
                    }).FirstOrDefaultAsync();
                return getProfileAccount;
            }
            catch (Exception ex)
            {
                return null;
            }
        }

        public async Task<DetailsProfileUserViewModel?> GetProfileByUserName(string username)
        {
            try
            {
                var getProfileAccount = await _bdContext.UserProfiles.Where(p => p.User.UserName == username)
                    .Select(p => new DetailsProfileUserViewModel
                    {
                        IdProfile = p.Id,
                        Address = p.Address,
                        CategoryId = p.CategoryId,
                        PhoneNumber = p.PhoneNumber,
                        ShowAddressPublicly = p.ShowAddressPublicly,
                        ShowPhoneNumberPublicly = p.ShowPhoneNumberPublicly,
                        Description = p.Description,
                        ImageUrl = p.ProfileImageUrl,
                        MaxPrice = (p.MaxPrice.HasValue) ? p.MaxPrice.Value.ToString("0.00", System.Globalization.CultureInfo.InvariantCulture) : "",
                        MinPrice = (p.MinPrice.HasValue) ? p.MinPrice.Value.ToString("0.00", System.Globalization.CultureInfo.InvariantCulture) : "",
                        ProfileName = p.User.FullName,
                        CategoryName = p.Category.Name,
                        CreatedAt = p.CreatedAt,
                        MunicipalitieId = p.MunicipalitieId,
                        IdUser = p.User.Id,
                        Socials = p.SocialProfiles.Select(s => new SocialViewModel
                        {
                            Id = s.Id,
                            Platform = s.Platform,
                            Url = s.Url
                        }).ToList()
                    }).FirstOrDefaultAsync();
                return getProfileAccount;
            }
            catch (Exception ex)
            {
                return null;
            }
        }

        public async Task<List<DetailsProfileUserViewModel>> GetUsersNewWeekend()
        {
            try
            {
                var startOfWeek = DateTime.Today.AddDays(-(int)DateTime.Today.DayOfWeek);
                var endOfWeek = startOfWeek.AddDays(7).AddTicks(-1);

                var listProfilesNew = await _bdContext.UserProfiles
                    .Where(p => p.CreatedAt >= startOfWeek && p.CreatedAt <= endOfWeek)
                    .Select(p => new DetailsProfileUserViewModel
                    {
                        IdProfile = p.Id,
                        IdUser = p.User.Id,
                        Address = p.Address,
                        CategoryId = p.CategoryId,
                        PhoneNumber = p.PhoneNumber,
                        ShowAddressPublicly = p.ShowAddressPublicly,
                        ShowPhoneNumberPublicly = p.ShowPhoneNumberPublicly,
                        Description = p.Description,
                        ImageUrl = p.ProfileImageUrl,
                        MaxPrice = (p.MaxPrice.HasValue) ? p.MaxPrice.Value.ToString("0.00", System.Globalization.CultureInfo.InvariantCulture) : "",
                        MinPrice = (p.MinPrice.HasValue) ? p.MinPrice.Value.ToString("0.00", System.Globalization.CultureInfo.InvariantCulture) : "",
                        ProfileName = p.User.FullName,
                        CategoryName = p.Category.Name,
                        CreatedAt = p.CreatedAt
                    }).ToListAsync();
                return listProfilesNew;
            }
            catch (Exception ex)
            {
                return new List<DetailsProfileUserViewModel>();
            }
        }

        public async Task<bool> ProfileExists(string idUser)
        {
            try
            {
                return await _bdContext.UserProfiles.AnyAsync(u => u.UserId == idUser);
            }
            catch (Exception ex)
            {
                return false;
            }
        }

        public async Task<(bool result, string message)> UpdateImage(byte[]? imgByte, string idUser)
        {
            try
            {
                var profileFind = await _bdContext.UserProfiles.Where(u => u.UserId == idUser).FirstOrDefaultAsync();
                if (profileFind == null)
                {
                    return (false, ConstMessage.NotFound);
                }
                profileFind.ProfileImageUrl = imgByte;
                _bdContext.UserProfiles.Update(profileFind);
                await _bdContext.SaveChangesAsync();

                return (true, ConstMessage.Saved);
            }
            catch (Exception ex)
            {
                return (false, ConstMessage.NoSaved);
            }
        }

        public async Task<(bool result, string message)> UpdateProfileMember(ProfileViewModel profileView, string username)
        {
            try
            {
                var userUpdate = await _bdContext.UserProfiles.Where(u => u.User.UserName == username).FirstOrDefaultAsync();
                if (userUpdate == null)
                {
                    return (false, ConstMessage.NotFound);
                }
                userUpdate.Address = profileView.Address;
                userUpdate.PhoneNumber = profileView.PhoneNumber;
                userUpdate.Description = profileView.Description;
                userUpdate.PhoneNumber = profileView.PhoneNumber;
                userUpdate.ShowPhoneNumberPublicly = profileView.ShowPhoneNumberPublicly;
                userUpdate.ShowAddressPublicly = profileView.ShowAddressPublicly;
                userUpdate.CategoryId = profileView.CategoryId;
                userUpdate.MunicipalitieId = profileView.MunicipalitieId;
                userUpdate.MaxPrice = decimal.TryParse(profileView.MaxPrice, System.Globalization.NumberStyles.AllowDecimalPoint, System.Globalization.CultureInfo.InvariantCulture, out var maxPrice) ? (decimal?)Math.Round(maxPrice, 2) : null;
                userUpdate.MinPrice = decimal.TryParse(profileView.MinPrice, System.Globalization.NumberStyles.AllowDecimalPoint, System.Globalization.CultureInfo.InvariantCulture, out var minPrice) ? (decimal?)Math.Round(minPrice, 2) : null;

                _bdContext.UserProfiles.Update(userUpdate);
                await _bdContext.SaveChangesAsync();

                return (true, ConstMessage.NoUpdated);
            }
            catch (Exception ex)
            {
                return (false, ConstMessage.NoSaved);
            }
        }
    }
}
